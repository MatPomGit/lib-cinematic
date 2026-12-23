using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

namespace MatPom.Cinematic.Editor
{
    // Inspect saved scenes, never save or modify them. Preview scenes require trusted project assets.
    public static class QueueValidation
    {
        public sealed class Report
        {
            public readonly List<string> errors = new();
            public readonly List<string> warnings = new();
            public bool Valid => errors.Count == 0;
            public void Log()
            {
                foreach (string warning in warnings) Debug.LogWarning("[Cinematic preflight] " + warning);
                foreach (string error in errors) Debug.LogError("[Cinematic preflight] " + error);
            }
            public void ThrowIfInvalid()
            {
                if (!Valid) throw new InvalidOperationException(string.Join("\n", errors));
            }
        }

        public static Report CheckConfiguration(RenderQueue queue)
        {
            var report = new Report();
            if (!queue || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(queue)) ||
                !queue.profiles || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(queue.profiles)) ||
                queue.shots == null || queue.shots.Length == 0)
            {
                report.errors.Add("Save a queue with a saved profiles asset and at least one shot.");
                return report;
            }

            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < queue.shots.Length; i++)
            {
                var shot = queue.shots[i];
                string label = "Shot #" + (i + 1) + ": ";
                if (shot == null)
                {
                    report.errors.Add(label + "Missing shot.");
                    continue;
                }
                if (string.IsNullOrEmpty(shot.id) ||
                    !Regex.IsMatch(shot.id, @"^[A-Za-z0-9][A-Za-z0-9_-]{0,63}$") ||
                    !names.Add(shot.id))
                    report.errors.Add(label + "Invalid or duplicate ID.");
                if (!shot.scene || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(shot.scene)))
                    report.errors.Add(label + "Select a saved scene.");
                if (!Enum.IsDefined(typeof(CinematicMode), shot.mode) || !queue.profiles.Get(shot.mode) ||
                    !AssetDatabase.Contains(queue.profiles.Get(shot.mode)))
                    report.errors.Add(label + "Assign a quality profile for this mode.");
                if (shot.frames < 1 || shot.fps < 1 || shot.fps > 120 ||
                    shot.warmupFrames < 0 || shot.warmupFrames > 120 ||
                    shot.width < 1 || shot.height < 1 || shot.width > 8192 || shot.height > 8192)
                    report.errors.Add(label + "Frame count, FPS, warm-up or resolution out of range.");
                if (shot.mode == CinematicMode.Photo && shot.frames != 1)
                    report.warnings.Add(label + "Photo normally uses one frame; the configured frame count will be kept.");
            }
            return report;
        }

        static T[] Components<T>(Scene scene) where T : Component => scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();

        static bool Active(Behaviour component) => component.enabled && component.gameObject.activeInHierarchy;

        public static Report CheckScene(Scene scene, RenderShot shot)
        {
            var report = new Report();
            string label = (shot?.id ?? "(unknown shot)") + ": ";
            if (!scene.IsValid() || !scene.isLoaded || shot == null)
            {
                report.errors.Add(label + "Scene or shot unavailable.");
                return report;
            }
            var cameras = Components<Camera>(scene).Where(Active).ToArray();
            var main = cameras.Where(camera => camera.CompareTag("MainCamera")).ToArray();
            if (main.Length != 1)
                report.errors.Add(label + "Expected exactly one enabled MainCamera.");
            else
            {
                if (main[0].targetTexture || main[0].targetDisplay != 0)
                    report.errors.Add(label + "MainCamera must render to Game View display 0, not a render texture.");
                if (main[0].rect != new Rect(0, 0, 1, 1))
                    report.warnings.Add(label + "MainCamera uses a partial viewport.");
            }
            if (cameras.Length > 1)
                report.warnings.Add(label + "Additional active cameras may affect the Game View; inspect composition.");

            var directors = Components<PlayableDirector>(scene).Where(Active).ToArray();
            if (directors.Length > 1)
                report.errors.Add(label + "At most one enabled PlayableDirector is supported.");
            else if (directors.Length == 1)
            {
                var director = directors[0];
                if (director.playOnAwake)
                    report.errors.Add(label + "Disable Play On Awake on the PlayableDirector.");
                if (!director.playableAsset)
                    report.errors.Add(label + "Assign an authored Playable Asset.");
                else if (shot.fps > 0 && !double.IsInfinity(director.playableAsset.duration) &&
                    director.playableAsset.duration < (shot.frames - 1) / (double)shot.fps)
                    report.warnings.Add(label + "Capture extends beyond the authored Timeline duration; inspect extrapolation.");
            }

            var seenRenderers = new HashSet<Renderer>();
            foreach (var proxy in Components<ProxySet>(scene).Where(Active))
            {
                foreach (var renderer in (proxy.draft ?? Array.Empty<Renderer>()).Concat(proxy.detail ?? Array.Empty<Renderer>()))
                {
                    if (!renderer) report.warnings.Add(label + "Proxy set has an empty renderer reference.");
                    else if (!seenRenderers.Add(renderer)) report.errors.Add(label + "A proxy renderer belongs to multiple slots.");
                }
            }

            if (shot.warmupFrames > 0 && Components<ParticleSystem>(scene)
                .Any(ps => ps.gameObject.activeInHierarchy && ps.main.playOnAwake))
                report.warnings.Add(label + "Autoplay particles can advance before recording. Use authored Timeline control for timed effects.");
            if (shot.warmupFrames > 0 && Components<Animator>(scene)
                .Any(animator => Active(animator) && animator.runtimeAnimatorController))
                report.warnings.Add(label + "An Animator controller can advance during warm-up; verify authored motion timing.");
            return report;
        }

        public static Report Preflight(RenderQueue queue)
        {
            var report = CheckConfiguration(queue);
            if (!report.Valid) return report;
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                report.errors.Add("Run scene preflight in Edit Mode.");
                return report;
            }
            foreach (var shot in queue.shots)
            {
                string path = AssetDatabase.GetAssetPath(shot.scene);
                var existing = SceneManager.GetSceneByPath(path);
                if (existing.IsValid() && existing.isDirty)
                {
                    report.errors.Add(shot.id + ": save the open scene before preflight.");
                    continue;
                }
                Scene preview = default;
                try
                {
                    if (!existing.IsValid() || !existing.isLoaded) preview = EditorSceneManager.OpenPreviewScene(path);
                    var sceneReport = CheckScene(preview.IsValid() ? preview : existing, shot);
                    report.errors.AddRange(sceneReport.errors);
                    report.warnings.AddRange(sceneReport.warnings);
                }
                catch (Exception ex) { report.errors.Add(shot.id + ": " + ex.Message); }
                finally
                {
                    if (preview.IsValid() && !EditorSceneManager.ClosePreviewScene(preview))
                        report.errors.Add(shot.id + ": preview scene could not be closed.");
                }
            }
            return report;
        }
    }
}
