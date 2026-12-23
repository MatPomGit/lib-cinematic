using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.SceneTemplate;
using UnityEngine;

namespace MatPom.Cinematic.Editor
{
    public sealed class StudioWindow : EditorWindow
    {
        [SerializeField] CinematicProfiles profiles;
        [SerializeField] SceneTemplateAsset template;
        [SerializeField] RenderQueue queue;
        [SerializeField] CinematicMode mode;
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
            EditorGUILayout.LabelField("Preview", EditorStyles.boldLabel);
            using (new EditorGUI.DisabledScope(QueueRunner.Running || EditorApplication.isPlayingOrWillChangePlaymode))
            {
                profiles = (CinematicProfiles)EditorGUILayout.ObjectField("Profiles", profiles, typeof(CinematicProfiles), false);
                mode = (CinematicMode)EditorGUILayout.EnumPopup("Quality", mode);
                if (GUILayout.Button("Apply preview")) Run(() => { Restore(); preview = QualityScope.Apply(profiles, mode); });
                if (GUILayout.Button("Restore")) Restore();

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

        static void Run(Action action)
        {
            try { action(); } catch (Exception ex) { Debug.LogException(ex); }
        }
    }
}
