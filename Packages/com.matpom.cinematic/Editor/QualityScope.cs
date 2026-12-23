using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace MatPom.Cinematic.Editor
{
    public sealed class QualityScope : IDisposable
    {
        static QualityScope active;
        readonly RenderPipelineAsset previous;
        readonly int originalLevel;
        readonly Dictionary<Renderer, bool> previousVisibility = new();
        bool disposed;

        QualityScope() { previous = QualitySettings.renderPipeline; originalLevel = QualitySettings.GetQualityLevel(); }

        public static QualityScope Apply(CinematicProfiles profiles, CinematicMode mode)
        {
            if (active != null) throw new InvalidOperationException("Restore the active quality scope first.");
            if (!profiles || !profiles.Get(mode)) throw new ArgumentException("Assign a render pipeline asset.");
            var scope = new QualityScope();
            active = scope;
            try
            {
                QualitySettings.renderPipeline = profiles.Get(mode);
                foreach (var set in UnityEngine.Object.FindObjectsByType<ProxySet>(FindObjectsSortMode.None))
                {
                    if (!set.isActiveAndEnabled) continue;
                    scope.SetVisibility(set.draft, mode != CinematicMode.Draft);
                    scope.SetVisibility(set.detail, mode == CinematicMode.Draft);
                }
                AssemblyReloadEvents.beforeAssemblyReload += scope.Dispose;
                EditorApplication.quitting += scope.Dispose;
                return scope;
            }
            catch { scope.Dispose(); throw; }
        }

        void SetVisibility(Renderer[] renderers, bool hide)
        {
            if (renderers == null) return;
            foreach (var renderer in renderers)
            {
                if (!renderer) continue;
                if (previousVisibility.ContainsKey(renderer))
                    throw new InvalidOperationException("A proxy renderer belongs to more than one group.");
                previousVisibility.Add(renderer, renderer.forceRenderingOff);
                // Never unhide a renderer deliberately hidden by the author.
                renderer.forceRenderingOff = renderer.forceRenderingOff || hide;
            }
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            AssemblyReloadEvents.beforeAssemblyReload -= Dispose;
            EditorApplication.quitting -= Dispose;
            try
            {
                foreach (var item in previousVisibility)
                    if (item.Key) item.Key.forceRenderingOff = item.Value;
            }
            finally
            {
                var currentLevel = QualitySettings.GetQualityLevel();
                try
                {
                    if (currentLevel != originalLevel) QualitySettings.SetQualityLevel(originalLevel);
                    QualitySettings.renderPipeline = previous;
                }
                finally
                {
                    try { if (currentLevel != originalLevel) QualitySettings.SetQualityLevel(currentLevel); }
                    finally { active = null; }
                }
            }
        }
    }
}
