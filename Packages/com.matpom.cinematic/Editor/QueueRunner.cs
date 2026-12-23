using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Input;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Playables;

namespace MatPom.Cinematic.Editor
{
    // One fresh Play session per shot. On resume, skip only verified receipts.
    [InitializeOnLoad]
    public static class QueueRunner
    {
        const string Key = "MatPom.Cinematic.Queue.";
        static RecorderController controller;
        static RecorderControllerSettings controllerSettings;
        static ImageRecorderSettings imageSettings;
        static QualityScope quality;
        static string Get(string name) => SessionState.GetString(Key + name, "");
        static void Set(string name, string value) => SessionState.SetString(Key + name, value);
        static int Index { get => SessionState.GetInt(Key + "index", 0); set => SessionState.SetInt(Key + "index", value); }
        public static bool Running => Get("queue") != "";
        public static string Status => Get("status");
        public static string OutputRoot => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Recordings"));
        static RenderQueue Queue => AssetDatabase.LoadAssetAtPath<RenderQueue>(Get("queue"));

        [Serializable] class SavedScene { public string path; public bool isLoaded, isActive; }
        [Serializable] class SavedScenes { public SavedScene[] scenes; }

        static QueueRunner()
        {
            EditorApplication.playModeStateChanged += OnPlayMode;
            EditorApplication.update += Tick;
            // A recompile during capture must not silently restart a live recording.
            if (Running && Get("phase") == "capturing")
                EditorApplication.delayCall += () => Abort("Capture interrupted by script reload.");
        }

        public static void Start(RenderQueue queue)
        {
            if (Running || EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Exit Play mode before starting a queue.");
            if (!queue) throw new ArgumentException("Select a saved render queue.");
            var path = AssetDatabase.GetAssetPath(queue);
            if (string.IsNullOrEmpty(path) || !queue.profiles || queue.shots == null || queue.shots.Length == 0)
                throw new ArgumentException("Save a queue with profiles and at least one shot.");
            var names = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var shot in queue.shots)
            {
                if (shot == null || string.IsNullOrEmpty(shot.id) ||
                    !Regex.IsMatch(shot.id, @"^[A-Za-z0-9][A-Za-z0-9_-]{0,63}$") ||
                    !names.Add(shot.id) || !shot.scene || !queue.profiles.Get(shot.mode) ||
                    shot.frames < 1 || shot.fps < 1 || shot.fps > 120 ||
                    shot.width < 1 || shot.height < 1 || shot.width > 8192 || shot.height > 8192)
                    throw new ArgumentException("Invalid or duplicate shot configuration.");
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var setup = EditorSceneManager.GetSceneManagerSetup();
            if (setup.Any(scene => string.IsNullOrEmpty(scene.path)))
                throw new InvalidOperationException("Save all open scenes before rendering.");
            AssetDatabase.SaveAssets();
            Set("scenes", JsonUtility.ToJson(new SavedScenes { scenes = setup.Select(s => new SavedScene { path = s.path, isActive = s.isActive, isLoaded = s.isLoaded }).ToArray() }));
            Set("queue", path);
            Set("phase", "next");
            Index = 0;
            Next();
        }

        static string Fingerprint(RenderQueue queue, RenderShot shot)
        {
            // Changes to the scene and referenced assets, queue, profiles, or project settings invalidate resume.
            var settingsPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "ProjectSettings"));
            var settings = string.Join("|", Directory.GetFiles(settingsPath, "*.asset").OrderBy(x => x)
                .Select(x => Hash128.Compute(File.ReadAllText(x)).ToString()));
            var manifest = File.ReadAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Packages", "manifest.json")));
            var lockPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Packages", "packages-lock.json"));
            return Hash128.Compute(Application.unityVersion + "|" + settings + "|" + manifest + "|" +
                (File.Exists(lockPath) ? File.ReadAllText(lockPath) : "") + "|" +
                AssetDatabase.GetAssetDependencyHash(AssetDatabase.GetAssetPath(shot.scene)) + "|" +
                AssetDatabase.GetAssetDependencyHash(AssetDatabase.GetAssetPath(queue.profiles)) + "|" +
                JsonUtility.ToJson(shot) + "|recorder-5.1.8|v1").ToString();
        }

        static void Next()
        {
            if (!Running) return;
            try
            {
                var queue = Queue;
                if (!queue) throw new InvalidOperationException("Queue asset disappeared.");
                while (Index < queue.shots.Length)
                {
                    var shot = queue.shots[Index];
                    var fingerprint = Fingerprint(queue, shot);
                    var root = Path.Combine(OutputRoot, AssetDatabase.AssetPathToGUID(Get("queue")), shot.id, fingerprint);
                    Directory.CreateDirectory(root);
                    if (Directory.GetDirectories(root, "attempt-*").Any(dir =>
                        FrameSequence.Verify(dir, fingerprint, shot.frames, shot.width, shot.height)))
                    {
                        Index++;
                        continue;
                    }
                    var attempt = Path.Combine(root, "attempt-" + Guid.NewGuid().ToString("N"));
                    Directory.CreateDirectory(attempt);
                    Set("attempt", attempt);
                    Set("fingerprint", fingerprint);
                    Set("status", "Rendering " + shot.id);
                    Set("phase", "starting");
                    EditorSceneManager.OpenScene(AssetDatabase.GetAssetPath(shot.scene), OpenSceneMode.Single);
                    EditorApplication.EnterPlaymode();
                    return;
                }
                Finish("Queue complete.");
            }
            catch (Exception ex) { Abort(ex.Message); }
        }

        static void OnPlayMode(PlayModeStateChange change)
        {
            if (!Running) return;
            if (change == PlayModeStateChange.EnteredPlayMode && Get("phase") == "starting")
            {
                try { BeginCapture(); } catch (Exception ex) { Abort(ex.Message); }
            }
            else if (change == PlayModeStateChange.ExitingPlayMode)
            {
                if (Get("phase") != "verify" && Get("phase") != "aborted")
                {
                    Set("phase", "aborted");
                    Set("status", "Capture stopped before completion.");
                }
                Cleanup();
            }
            else if (change == PlayModeStateChange.EnteredEditMode)
            {
                if (Get("phase") == "verify")
                {
                    try
                    {
                        var shot = Queue.shots[Index];
                        FrameSequence.Seal(Get("attempt"), Get("fingerprint"), shot.frames, shot.width, shot.height);
                        Index++;
                        Set("phase", "next");
                        EditorApplication.delayCall += Next;
                    }
                    catch (Exception ex) { Finish("Verification failed: " + ex.Message); }
                }
                else Finish(Get("status"));
            }
        }

        static void BeginCapture()
        {
            var queue = Queue;
            var shot = queue.shots[Index];
            quality = QualityScope.Apply(queue.profiles, shot.mode);
            var directors = UnityEngine.Object.FindObjectsByType<PlayableDirector>(FindObjectsSortMode.None);
            if (directors.Length > 1 || directors.Any(d => d.playOnAwake))
                throw new InvalidOperationException("Use zero or one PlayableDirector with Play On Awake disabled.");
            if (!Camera.main) throw new InvalidOperationException("Assign an active MainCamera.");
            if (directors.Length == 1)
            {
                directors[0].time = 0;
                directors[0].Evaluate();
                directors[0].timeUpdateMode = DirectorUpdateMode.GameTime;
            }
            imageSettings = ScriptableObject.CreateInstance<ImageRecorderSettings>();
            imageSettings.Enabled = true;
            imageSettings.OutputFormat = ImageRecorderSettings.ImageRecorderOutputFormat.PNG;
            imageSettings.CaptureAlpha = false;
            imageSettings.OutputFile = Path.Combine(Get("attempt"), "frame_" + DefaultWildcard.Frame);
            imageSettings.imageInputSettings = new GameViewInputSettings
            {
                OutputWidth = shot.width, OutputHeight = shot.height
            };
            controllerSettings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
            controllerSettings.FrameRate = shot.fps;
            controllerSettings.FrameRatePlayback = FrameRatePlayback.Constant;
            controllerSettings.CapFrameRate = false;
            controllerSettings.ExitPlayMode = false;
            if (shot.frames == 1) controllerSettings.SetRecordModeToSingleFrame(0);
            else controllerSettings.SetRecordModeToFrameInterval(0, shot.frames - 1);
            controllerSettings.AddRecorderSettings(imageSettings);
            controller = new RecorderController(controllerSettings);
            controller.PrepareRecording();
            if (!controller.StartRecording()) throw new InvalidOperationException("Recorder failed to start.");
            if (directors.Length == 1) directors[0].Play();
            Set("phase", "capturing");
        }

        static void Tick()
        {
            if (!Running || Get("phase") != "capturing" || controller == null) return;
            try
            {
                if (!controller.IsRecording())
                {
                    Set("phase", "verify");
                    EditorApplication.ExitPlaymode();
                }
            }
            catch (Exception ex) { Abort(ex.Message); }
        }

        public static void Stop()
        {
            if (Running) Abort("Queue stopped; completed shots are retained.");
        }

        static void Abort(string message)
        {
            Set("phase", "aborted");
            Set("status", message);
            if (EditorApplication.isPlayingOrWillChangePlaymode) EditorApplication.ExitPlaymode();
            else Finish(message);
        }

        static void Cleanup()
        {
            try { if (controller != null && controller.IsRecording()) controller.StopRecording(); }
            finally
            {
                controller = null;
                if (imageSettings) UnityEngine.Object.DestroyImmediate(imageSettings);
                if (controllerSettings) UnityEngine.Object.DestroyImmediate(controllerSettings);
                imageSettings = null; controllerSettings = null;
                quality?.Dispose(); quality = null;
            }
        }

        static void Finish(string message)
        {
            try { Cleanup(); }
            finally
            {
                var savedScenes = Get("scenes");
                Set("queue", ""); Set("phase", ""); Set("scenes", "");
                Set("status", message);
                if (savedScenes != "") EditorSceneManager.RestoreSceneManagerSetup(
                    JsonUtility.FromJson<SavedScenes>(savedScenes).scenes.Select(s => new SceneSetup
                        { path = s.path, isLoaded = s.isLoaded, isActive = s.isActive }).ToArray());
                Debug.Log("[Cinematic] " + message);
            }
        }
    }
}
