using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MatPom.Cinematic.Editor
{
    // Non-destructive intake for imported visual assets; no simulation or automatic rigging.
    public static class ModelIntake
    {
        public const string Inbox = "Assets/ModelInbox";
        public const string Output = "Assets/CinematicModels";

        [Serializable]
        public sealed class Report
        {
            public int schema = 1;
            public string sourcePath, sourceGuid, dependencyHash, suggestedCategory;
            public string prefabPath;
            public int renderers, meshes, clips, lodGroups, missingMaterials;
            public long triangleIndices;
            public float configuredScale;
            public bool usesFileScale;
            public Vector3 boundsCenter, boundsSize;
            public string[] clipNames, warnings;
        }

        [MenuItem("Tools/Cinematic/Models/Prepare Selection")]
        public static void PrepareSelection()
        {
            Run(Selection.objects.Select(AssetDatabase.GetAssetPath));
        }

        [MenuItem("Tools/Cinematic/Models/Prepare Inbox")]
        public static void PrepareInbox()
        {
            EnsureFolder(Inbox);
            Run(new[] { Inbox });
        }

        public static string[] FindModels(IEnumerable<string> paths)
        {
            var candidates = new HashSet<string>(StringComparer.Ordinal);
            foreach (var path in paths)
            {
                if (string.IsNullOrEmpty(path) || !path.StartsWith("Assets/", StringComparison.Ordinal)) continue;
                if (AssetDatabase.IsValidFolder(path))
                {
                    foreach (var guid in AssetDatabase.FindAssets("t:GameObject", new[] { path }))
                        candidates.Add(AssetDatabase.GUIDToAssetPath(guid));
                }
                else candidates.Add(path);
            }
            return candidates.Where(path => AssetImporter.GetAtPath(path) is ModelImporter)
                .OrderBy(path => path, StringComparer.Ordinal).ToArray();
        }

        static void Run(IEnumerable<string> paths)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Prepare models in Edit Mode.");
            int prepared = 0, skipped = 0, failed = 0;
            foreach (var path in FindModels(paths))
            {
                try { if (Prepare(path)) prepared++; else skipped++; }
                catch (Exception ex) { failed++; Debug.LogError("[Cinematic Models] " + path + ": " + ex.Message); }
            }
            Debug.Log($"[Cinematic Models] Prepared: {prepared}; existing: {skipped}; failed: {failed}.");
            if (Application.isBatchMode && failed != 0)
                throw new InvalidOperationException("Model intake failed for one or more files.");
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            if (string.IsNullOrEmpty(AssetDatabase.CreateFolder(parent, Path.GetFileName(path))))
                throw new IOException("Cannot create asset folder " + path);
        }

        public static string SuggestCategory(int renderers, int clips)
        {
            if (renderers == 0) return "REVIEW";
            return clips > 0 ? "ANIMATED" : "STATIC_CANDIDATE";
        }

        public static bool Prepare(string sourcePath)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode ||
                string.IsNullOrEmpty(sourcePath) || !sourcePath.StartsWith("Assets/", StringComparison.Ordinal) ||
                !(AssetImporter.GetAtPath(sourcePath) is ModelImporter importer))
                throw new ArgumentException("Select an imported 3D model under Assets in Edit Mode.");
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(sourcePath);
            if (!model) throw new InvalidDataException("Model asset has no GameObject.");
            string guid = AssetDatabase.AssetPathToGUID(sourcePath);
            string hash = AssetDatabase.GetAssetDependencyHash(sourcePath).ToString();
            if (string.IsNullOrEmpty(guid)) throw new InvalidDataException("Model has no asset GUID.");
            string folder = Output + "/" + guid + "/" + hash;
            string prefabPath = folder + "/Model.prefab";
            string reportPath = folder + "/intake.json";
            bool prefabExists = File.Exists(prefabPath), reportExists = File.Exists(reportPath);
            if (prefabExists || reportExists)
            {
                if (prefabExists && reportExists &&
                    AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null)
                {
                    var existing = JsonUtility.FromJson<Report>(File.ReadAllText(reportPath));
                    if (existing != null && existing.schema == 1 && existing.sourceGuid == guid &&
                        existing.dependencyHash == hash && existing.prefabPath == prefabPath)
                        return false;
                }
                throw new IOException("Partial or modified output; inspect without overwriting: " + folder);
            }

            var scene = EditorSceneManager.NewPreviewScene();
            GameObject root = null;
            try
            {
                root = new GameObject("CinematicModel");
                SceneManager.MoveGameObjectToScene(root, scene);
                var visual = (GameObject)PrefabUtility.InstantiatePrefab(model, scene);
                if (!visual) throw new InvalidDataException("Cannot instantiate imported model.");
                visual.transform.SetParent(root.transform, false);
                // Preserve the model's hierarchy, local transforms, clips, and materials.
                var report = Inspect(sourcePath, prefabPath, guid, hash, importer, root);
                if (report.renderers == 0)
                    throw new InvalidDataException("Model has no renderers; no prefab created.");
                EnsureFolder(folder);
                if (File.Exists(prefabPath) || File.Exists(reportPath))
                    throw new IOException("Output appeared while preparing the model.");
                if (!PrefabUtility.SaveAsPrefabAsset(root, prefabPath))
                    throw new IOException("Cannot save wrapper prefab.");
                using (var stream = new FileStream(reportPath, FileMode.CreateNew, FileAccess.Write))
                using (var writer = new StreamWriter(stream))
                    writer.WriteLine(JsonUtility.ToJson(report, true));
                AssetDatabase.ImportAsset(reportPath);
                return true;
            }
            finally
            {
                if (root) UnityEngine.Object.DestroyImmediate(root);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        static Report Inspect(string path, string prefab, string guid, string hash, ModelImporter importer, GameObject root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>(true);
            var meshAssets = root.GetComponentsInChildren<MeshFilter>(true).Select(x => x.sharedMesh)
                .Concat(root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Select(x => x.sharedMesh))
                .Where(x => x != null).Distinct().ToArray();
            var clips = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                .Where(x => !x.name.StartsWith("__preview__", StringComparison.Ordinal)).ToArray();
            var warnings = new List<string> { "Verify physical scale, forward axis, pivots, licensing and visual appearance." };
            var bounds = renderers.Length == 0 ? new Bounds() : renderers[0].bounds;
            foreach (var renderer in renderers.Skip(1)) bounds.Encapsulate(renderer.bounds);
            int missing = renderers.Sum(x => x.sharedMaterials.Count(m => m == null));
            if (missing > 0) warnings.Add("Missing material references.");
            int lods = root.GetComponentsInChildren<LODGroup>(true).Length;
            if (lods == 0) warnings.Add("No authored LODGroup; review distant-shot performance.");
            if (clips.Length == 0) warnings.Add("No authored clips; articulated parts and variants require review.");
            long indices = 0;
            foreach (var mesh in meshAssets)
                for (int i = 0; i < mesh.subMeshCount; i++)
                    if (mesh.GetTopology(i) == MeshTopology.Triangles) indices += (long)mesh.GetIndexCount(i);
            return new Report
            {
                sourcePath = path, sourceGuid = guid, dependencyHash = hash, prefabPath = prefab,
                suggestedCategory = SuggestCategory(renderers.Length, clips.Length),
                renderers = renderers.Length, meshes = meshAssets.Length, clips = clips.Length,
                lodGroups = lods, missingMaterials = missing, triangleIndices = indices,
                configuredScale = importer.globalScale, usesFileScale = importer.useFileScale,
                boundsCenter = bounds.center, boundsSize = bounds.size,
                clipNames = clips.Select(clip => clip.name).OrderBy(name => name, StringComparer.Ordinal).ToArray(),
                warnings = warnings.ToArray()
            };
        }
    }
}
