using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using NUnit.Framework;

namespace MatPom.Cinematic.Editor.Tests
{
    public sealed class ModelIntakeTests
    {
        [TestCase(0, 0, "REVIEW")]
        [TestCase(3, 0, "STATIC_CANDIDATE")]
        [TestCase(3, 2, "ANIMATED")]
        public void CategoryIsConservative(int renderers, int clips, string category)
        {
            Assert.AreEqual(category, ModelIntake.SuggestCategory(renderers, clips));
        }

        [Test]
        public void ImportedNeutralTriangleProducesOneVersionWithoutChangingSource()
        {
            string folder = "Assets/ModelIntakeTest-" + Guid.NewGuid().ToString("N");
            string source = folder + "/triangle.obj";
            string guid = null;
            AssetDatabase.CreateFolder("Assets", Path.GetFileName(folder));
            try
            {
                const string geometry = "o Triangle\nv 0 0 0\nv 1 0 0\nv 0 1 0\nf 1 2 3\n";
                File.WriteAllText(source, geometry);
                AssetDatabase.ImportAsset(source, ImportAssetOptions.ForceSynchronousImport);
                guid = AssetDatabase.AssetPathToGUID(source);
                string hash = AssetDatabase.GetAssetDependencyHash(source).ToString();
                string output = ModelIntake.Output + "/" + guid + "/" + hash;
                Assert.IsTrue(ModelIntake.Prepare(source));
                Assert.IsFalse(ModelIntake.Prepare(source));
                Assert.AreEqual(geometry, File.ReadAllText(source));
                Assert.AreEqual(hash, AssetDatabase.GetAssetDependencyHash(source).ToString());
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(output + "/Model.prefab");
                Assert.IsNotNull(prefab);
                Assert.AreEqual(Vector3.one, prefab.transform.localScale);
                Assert.AreEqual(1, prefab.transform.childCount);
                var report = JsonUtility.FromJson<ModelIntake.Report>(File.ReadAllText(output + "/intake.json"));
                Assert.AreEqual(guid, report.sourceGuid);
                Assert.AreEqual("STATIC_CANDIDATE", report.suggestedCategory);
                Assert.Greater(report.renderers, 0);
                Assert.AreEqual(3L, report.triangleIndices);
            }
            finally
            {
                if (!string.IsNullOrEmpty(guid)) AssetDatabase.DeleteAsset(ModelIntake.Output + "/" + guid);
                AssetDatabase.DeleteAsset(folder);
            }
        }

        [Test]
        public void RejectsNonModelPaths()
        {
            Assert.Throws<ArgumentException>(() => ModelIntake.Prepare("Packages/non-model.prefab"));
            Assert.Throws<ArgumentException>(() => ModelIntake.Prepare("Assets/nonexistent.fbx"));
            Assert.IsEmpty(ModelIntake.FindModels(new[] { "Packages/non-model.fbx", "Assets/nonexistent.fbx" }));
        }
    }
}
