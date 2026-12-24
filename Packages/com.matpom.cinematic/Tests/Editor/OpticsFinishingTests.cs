using System;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MatPom.Cinematic.Editor.Tests
{
    public sealed class OpticsFinishingTests
    {
        [TestCase(LensLook.Clean, 50f)]
        [TestCase(LensLook.Wide, 24f)]
        [TestCase(LensLook.Film, 35f)]
        public void LensChangesPhysicalCameraNotTransform(LensLook look, float focal)
        {
            var go = new GameObject("Camera test");
            try
            {
                var camera = go.AddComponent<Camera>();
                go.transform.position = new Vector3(1, 2, 3);
                camera.farClipPlane = 300f;
                CameraOptics.ApplyLens(camera, look);
                Assert.IsTrue(camera.usePhysicalProperties);
                Assert.AreEqual(focal, camera.focalLength, 0.001f);
                Assert.AreEqual(new Vector2(36, 24), camera.sensorSize);
                Assert.AreEqual(300f, camera.farClipPlane);
                Assert.AreEqual(new Vector3(1, 2, 3), camera.transform.position);
                camera.orthographic = true;
                Assert.Throws<ArgumentException>(() => CameraOptics.ApplyLens(camera, look));
            }
            finally { UnityEngine.Object.DestroyImmediate(go); }
        }

        [Test]
        public void ProfileCopyPreservesMasterAndOtherOverrides()
        {
            string sourcePath = "Assets/Optics-test-" + Guid.NewGuid().ToString("N") + ".asset";
            string targetPath = "Assets/Optics-test-" + Guid.NewGuid().ToString("N") + ".asset";
            var source = ScriptableObject.CreateInstance<VolumeProfile>();
            try
            {
                var bloom = source.Add<Bloom>(false);
                bloom.intensity.Override(0.7f);
                AssetDatabase.CreateAsset(source, sourcePath);
                AssetDatabase.AddObjectToAsset(bloom, source);
                AssetDatabase.SaveAssetIfDirty(source);
                var copy = CameraOptics.CreateProfileCopy(source, targetPath, LensLook.Film);
                Assert.IsTrue(copy.TryGet<Bloom>(out var copiedBloom));
                Assert.AreNotSame(bloom, copiedBloom);
                Assert.AreEqual(0.7f, copiedBloom.intensity.value, 0.001f);
                Assert.IsTrue(copy.TryGet<FilmGrain>(out var grain));
                Assert.IsTrue(grain.intensity.overrideState);
                Assert.Greater(grain.intensity.value, 0f);
                Assert.IsFalse(source.TryGet<FilmGrain>(out _));
                Assert.Throws<ArgumentException>(() => CameraOptics.CreateProfileCopy(source, targetPath, LensLook.Clean));
                Assert.AreEqual(5, copy.components.Count);
                Assert.AreEqual(6, AssetDatabase.LoadAllAssetsAtPath(targetPath).Length);
            }
            finally
            {
                AssetDatabase.DeleteAsset(targetPath);
                AssetDatabase.DeleteAsset(sourcePath);
            }
        }

        [Test]
        public void GradeCreatesVerifiedSeparateOutputAndRejectsBadSource()
        {
            string root = Path.Combine(Path.GetTempPath(), "finish-test-" + Guid.NewGuid().ToString("N"));
            string source = Path.Combine(root, "original");
            Directory.CreateDirectory(source);
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                var red = new Color32(255, 0, 0, 129);
                texture.SetPixels32(new[] { red, red, red, red });
                texture.Apply();
                string frame = Path.Combine(source, "frame_0000.png");
                File.WriteAllBytes(frame, texture.EncodeToPNG());
                FrameSequence.Seal(source, "original", 1, 2, 2, 24);
                byte[] original = File.ReadAllBytes(frame);
                string target = FrameFinishing.ExportGrade(source, 0f, 1f);
                Assert.AreNotEqual(source, target);
                Assert.IsTrue(FrameFinishing.VerifyGrade(target));
                Assert.IsTrue(File.Exists(Path.Combine(target, "finish.json")));
                Assert.IsTrue(FrameSequence.Verify(source, "original", 1, 2, 2, 24));
                CollectionAssert.AreEqual(original, File.ReadAllBytes(frame));
                Assert.IsTrue(texture.LoadImage(File.ReadAllBytes(Path.Combine(target, "frame_0000.png"))));
                var gray = texture.GetPixels32()[0];
                Assert.AreEqual(gray.r, gray.g);
                Assert.AreEqual(gray.g, gray.b);
                Assert.AreEqual(129, gray.a);
                File.AppendAllText(Path.Combine(target, "finish.json"), "tamper");
                Assert.IsFalse(FrameFinishing.VerifyGrade(target));
                Assert.Throws<ArgumentException>(() => FrameFinishing.ExportGrade(source, float.NaN, 1f));
                Assert.Throws<OperationCanceledException>(() => FrameFinishing.ExportGrade(source, 1f, 1f, (index, count) => true));
                Assert.AreEqual(2, Directory.GetFiles(root, "receipt.json", SearchOption.AllDirectories).Length);
                File.WriteAllText(frame, "damaged");
                Assert.Throws<InvalidDataException>(() => FrameFinishing.ExportGrade(source, 0f, 1f));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(texture);
                Directory.Delete(root, true);
            }
        }
    }
}
