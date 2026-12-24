using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.SceneTemplate;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MatPom.Cinematic.Editor
{
    public sealed class StudioWindow : EditorWindow
    {
        [SerializeField] CinematicProfiles profiles;
        [SerializeField] SceneTemplateAsset template;
        [SerializeField] RenderQueue queue;
        [SerializeField] CinematicMode mode;
        [SerializeField] Camera lensCamera;
        [SerializeField] Volume lensVolume;
        [SerializeField] LensLook lensLook;
        [SerializeField] float saturation = 1f, contrast = 1f;
        Vector2 scroll;
        QualityScope preview;
        string preflightSummary = "";
        bool preflightValid;

        [MenuItem("Tools/Cinematic/Studio")]
        public static void Open() => GetWindow<StudioWindow>("Cinematic Studio");

        void OnEnable() => EditorApplication.playModeStateChanged += OnPlayMode;
        void OnDisable()
        {
            EditorApplication.playModeStateChanged -= OnPlayMode;
            Restore();
        }
        void OnPlayMode(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.ExitingEditMode) Restore();
            Repaint();
        }
        void Restore() { preview?.Dispose(); preview = null; }
        void OnInspectorUpdate() => Repaint();

        void OnGUI()
        {
            using var scrolling = new EditorGUILayout.ScrollViewScope(scroll);
            scroll = scrolling.scrollPosition;
            EditorGUILayout.LabelField("Preview", EditorStyles.boldLabel);
            using (new EditorGUI.DisabledScope(QueueRunner.Running || EditorApplication.isPlayingOrWillChangePlaymode))
            {
                profiles = (CinematicProfiles)EditorGUILayout.ObjectField("Profiles", profiles, typeof(CinematicProfiles), false);
                mode = (CinematicMode)EditorGUILayout.EnumPopup("Quality", mode);
                if (GUILayout.Button("Apply preview")) Run(() => { Restore(); preview = QualityScope.Apply(profiles, mode); });
                if (GUILayout.Button("Restore")) Restore();

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Camera optics", EditorStyles.boldLabel);
                lensCamera = (Camera)EditorGUILayout.ObjectField("Camera", lensCamera, typeof(Camera), true);
                lensVolume = (Volume)EditorGUILayout.ObjectField("Volume", lensVolume, typeof(Volume), true);
                lensLook = (LensLook)EditorGUILayout.EnumPopup("Look", lensLook);
                if (GUILayout.Button("Apply lens and create volume copy")) Run(ApplyOptics);
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Scene templates", EditorStyles.boldLabel);
                template = (SceneTemplateAsset)EditorGUILayout.ObjectField("Template", template, typeof(SceneTemplateAsset), false);
                if (GUILayout.Button("Create scene from template")) Run(() =>
                {
                    if (!template) throw new ArgumentException("Select a scene template.");
                    Restore();
                    if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                    var path = EditorUtility.SaveFilePanelInProject("New cinematic scene", "Scene", "unity", "Choose a new scene path.");
                    if (path == "") return;
                    if (System.IO.File.Exists(path)) throw new InvalidOperationException("Choose a new file, not an existing scene.");
                    SceneTemplateService.Instantiate(template, false, path);
                });

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Render queue", EditorStyles.boldLabel);
                queue = (RenderQueue)EditorGUILayout.ObjectField("Queue", queue, typeof(RenderQueue), false);
                if (GUILayout.Button("Check queue")) Run(() =>
                {
                    Restore();
                    var report = QueueValidation.Preflight(queue);
                    report.Log();
                    preflightValid = report.Valid;
                    preflightSummary = $"{report.errors.Count} errors, {report.warnings.Count} warnings. See Console.";
                });
                if (preflightSummary != "") EditorGUILayout.HelpBox(preflightSummary, preflightValid ? MessageType.Info : MessageType.Error);
                if (GUILayout.Button("Render / resume")) Run(() => { Restore(); QueueRunner.Start(queue); });
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Finish recorded PNGs (SDR)", EditorStyles.boldLabel);
                saturation = EditorGUILayout.Slider("Saturation", saturation, 0f, 2f);
                contrast = EditorGUILayout.Slider("Contrast", contrast, 0.5f, 1.5f);
                if (GUILayout.Button("Export grade to new folder")) Run(() =>
                {
                    var source = EditorUtility.OpenFolderPanel("Select a verified shot", QueueRunner.OutputRoot, "");
                    if (string.IsNullOrEmpty(source)) return;
                    try
                    {
                        var output = FrameFinishing.ExportGrade(source, saturation, contrast, (index, count) =>
                            EditorUtility.DisplayCancelableProgressBar("Finish PNG sequence", $"Frame {index + 1} of {count}", (float)index / count));
                        Debug.Log("Finished image sequence: " + output);
                        EditorUtility.RevealInFinder(output);
                    }
                    catch (OperationCanceledException) { Debug.Log("Finishing cancelled; source sequence unchanged."); }
                    finally { EditorUtility.ClearProgressBar(); }
                });
            }
            using (new EditorGUI.DisabledScope(!QueueRunner.Running))
                if (GUILayout.Button("Stop")) QueueRunner.Stop();
            if (GUILayout.Button("Open recordings"))
            {
                System.IO.Directory.CreateDirectory(QueueRunner.OutputRoot);
                EditorUtility.RevealInFinder(QueueRunner.OutputRoot);
            }
            EditorGUILayout.HelpBox(QueueRunner.Status, MessageType.Info);
        }

        void ApplyOptics()
        {
            if (!lensCamera || lensCamera.orthographic || !lensVolume ||
                EditorUtility.IsPersistent(lensCamera) || EditorUtility.IsPersistent(lensVolume) ||
                lensCamera.gameObject.scene != lensVolume.gameObject.scene || lensVolume.HasInstantiatedProfile())
                throw new InvalidOperationException("Select a perspective camera and a volume in the same scene using a shared profile.");
            if (!lensCamera.TryGetComponent<UniversalAdditionalCameraData>(out var data))
                throw new InvalidOperationException("Select a URP camera with Additional Camera Data.");
            if (!lensVolume.isGlobal || !lensVolume.isActiveAndEnabled || lensVolume.weight <= 0f ||
                (data.volumeLayerMask.value & (1 << lensVolume.gameObject.layer)) == 0)
                throw new InvalidOperationException("Select an enabled global volume visible to this camera.");
            var path = EditorUtility.SaveFilePanelInProject("Save independent lens profile", "Lens-" + lensLook, "asset", "Choose a new asset.");
            if (string.IsNullOrEmpty(path)) return;
            Restore();
            var copy = CameraOptics.CreateProfileCopy(lensVolume.sharedProfile, path, lensLook);
            Undo.RecordObjects(new UnityEngine.Object[] { lensCamera, lensVolume, data }, "Apply camera optics");
            CameraOptics.ApplyLens(lensCamera, lensLook);
            lensVolume.sharedProfile = copy;
            data.renderPostProcessing = true;
            EditorSceneManager.MarkSceneDirty(lensCamera.gameObject.scene);
        }

        static void Run(Action action)
        {
            try { action(); } catch (Exception ex) { Debug.LogException(ex); }
        }
    }
}
