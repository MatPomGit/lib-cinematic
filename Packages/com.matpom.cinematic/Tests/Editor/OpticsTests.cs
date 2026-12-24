using System;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MatPom.Cinematic.Editor.Tests
{
    public sealed class OpticsTests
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

    }
}
