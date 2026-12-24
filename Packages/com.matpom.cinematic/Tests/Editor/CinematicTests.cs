using System;
using System.IO;
using System.Security.Cryptography;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace MatPom.Cinematic.Editor.Tests
{
    public sealed class CinematicTests
    {
        sealed class TestPipeline : RenderPipelineAsset
        {
            protected override RenderPipeline CreatePipeline() => null;
        }

        string directory;

        [SetUp]
        public void Setup()
        {
            directory = Path.Combine(Path.GetTempPath(), "cinematic-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
        }
        [TearDown] public void TearDown() => Directory.Delete(directory, true);

        void WriteFrame(int index)
        {
            var texture = new Texture2D(4, 4);
            try
            {
                var pixels = new Color[16];
                for (int i = 0; i < pixels.Length; i++) pixels[i] = index % 2 == 0 ? Color.red : Color.blue;
                texture.SetPixels(pixels);
                texture.Apply();
                File.WriteAllBytes(Path.Combine(directory, $"frame_{index:0000}.png"), texture.EncodeToPNG());
            }
            finally { UnityEngine.Object.DestroyImmediate(texture); }
        }

        [Test]
        public void RecorderTemplateKeepsWildcardOutsideFilesystemPathCombination()
        {
            string attempt = Path.Combine(directory, "attempt with spaces");
            string expected = Path.Combine(attempt, "frame_").Replace('\\', '/') + "<Frame>";
            Assert.That(QueueRunner.FrameOutputTemplate(attempt), Is.EqualTo(expected));
        }

        [Test]
        public void SequenceRequiresContiguousDecodableFramesAndMatchingReceipt()
        {
            WriteFrame(0);
            Assert.Throws<InvalidDataException>(() => FrameSequence.Seal(directory, "test", 2, 4, 4, 30));
            WriteFrame(2);
            Assert.Throws<InvalidDataException>(() => FrameSequence.Seal(directory, "test", 2, 4, 4, 30));
            File.Delete(Path.Combine(directory, "frame_0002.png"));
            WriteFrame(1);
            FrameSequence.Seal(directory, "test", 2, 4, 4, 30);
            Assert.IsTrue(FrameSequence.Verify(directory, "test", 2, 4, 4, 30));
            Assert.IsFalse(FrameSequence.Verify(directory, "test", 2, 4, 4, 24));
            Assert.IsFalse(FrameSequence.Verify(directory, "different", 2, 4, 4, 30));
            Assert.IsFalse(FrameSequence.Verify(directory, "test", 2, 8, 4, 30));
            File.WriteAllText(Path.Combine(directory, "frame_0001.png"), "damaged");
            Assert.IsFalse(FrameSequence.Verify(directory, "test", 2, 4, 4, 30));
        }

        [Test]
        public void ReadVerifiedReturnsOrderedHashesAndRejectsBadReceipt()
        {
            WriteFrame(1);
            WriteFrame(0);
            FrameSequence.Seal(directory, "source", 2, 4, 4, 24);

            string HashFrame(int index)
            {
                using var sha = SHA256.Create();
                byte[] bytes = File.ReadAllBytes(Path.Combine(directory, $"frame_{index:0000}.png"));
                return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
            }

            string first = HashFrame(0), second = HashFrame(1);
            Assert.AreNotEqual(first, second);
            var result = FrameSequence.ReadVerified(directory);
            Assert.AreEqual(("source", 2, 4, 4, 24), (result.fingerprint, result.frames, result.width, result.height, result.fps));
            CollectionAssert.AreEqual(new[] { first, second }, result.hashes);

            string receiptPath = Path.Combine(directory, "receipt.json");
            string receipt = File.ReadAllText(receiptPath);
            File.WriteAllText(receiptPath, receipt.Replace(first, second));
            Assert.IsFalse(FrameSequence.Verify(directory, "source", 2, 4, 4, 24));
            Assert.Throws<InvalidDataException>(() => FrameSequence.ReadVerified(directory));

            File.WriteAllText(receiptPath, "{}");
            Assert.IsFalse(FrameSequence.Verify(directory, "source", 2, 4, 4, 24));
            Assert.Throws<InvalidDataException>(() => FrameSequence.ReadVerified(directory));
        }

        [Test]
        public void MissingProfileDoesNotChangePipeline()
        {
            var before = QualitySettings.renderPipeline;
            var profiles = ScriptableObject.CreateInstance<CinematicProfiles>();
            try
            {
                Assert.Throws<ArgumentException>(() => QualityScope.Apply(profiles, CinematicMode.Draft));
                Assert.AreSame(before, QualitySettings.renderPipeline);
            }
            finally { UnityEngine.Object.DestroyImmediate(profiles); }
        }

        [Test]
        public void ScopeRestoresPipelineAndRendererVisibility()
        {
            var before = QualitySettings.renderPipeline;
            var profiles = ScriptableObject.CreateInstance<CinematicProfiles>();
            var pipeline = ScriptableObject.CreateInstance<TestPipeline>();
            profiles.draft = pipeline;
            var root = new GameObject("Test Proxy");
            var child = GameObject.CreatePrimitive(PrimitiveType.Cube);
            child.transform.SetParent(root.transform, false);
            var renderer = child.GetComponent<Renderer>();
            var proxy = root.AddComponent<ProxySet>();
            proxy.detail = new[] { renderer };
            try
            {
                using (QualityScope.Apply(profiles, CinematicMode.Draft))
                {
                    Assert.AreSame(pipeline, QualitySettings.renderPipeline);
                    Assert.IsTrue(renderer.forceRenderingOff);
                    Assert.Throws<InvalidOperationException>(() => QualityScope.Apply(profiles, CinematicMode.Draft));
                }
                Assert.AreSame(before, QualitySettings.renderPipeline);
                Assert.IsFalse(renderer.forceRenderingOff);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
                UnityEngine.Object.DestroyImmediate(profiles);
                UnityEngine.Object.DestroyImmediate(pipeline);
            }
        }

        [Test]
        public void ScenePreflightRejectsMissingDuplicateOrOffscreenCamera()
        {
            var scene = UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene();
            try
            {
                var shot = new RenderShot { id = "test-preflight" };
                Assert.IsFalse(QueueValidation.CheckScene(scene, shot).Valid);
                var camera = new GameObject("Camera") { tag = "MainCamera" };
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(camera, scene);
                var cam = camera.AddComponent<Camera>();
                Assert.IsTrue(QueueValidation.CheckScene(scene, shot).Valid);
                cam.targetDisplay = 1;
                Assert.IsFalse(QueueValidation.CheckScene(scene, shot).Valid);
                cam.targetDisplay = 0;
                var duplicate = new GameObject("Duplicate") { tag = "MainCamera" };
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(duplicate, scene);
                duplicate.AddComponent<Camera>();
                Assert.IsFalse(QueueValidation.CheckScene(scene, shot).Valid);
                UnityEngine.Object.DestroyImmediate(duplicate);

                var director = new GameObject("Director").AddComponent<UnityEngine.Playables.PlayableDirector>();
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(director.gameObject, scene);
                director.playOnAwake = false;
                Assert.IsFalse(QueueValidation.CheckScene(scene, shot).Valid);
                UnityEngine.Object.DestroyImmediate(director.gameObject);
                var particle = new GameObject("Particle").AddComponent<ParticleSystem>();
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(particle.gameObject, scene);
                var main = particle.main;
                main.playOnAwake = true;
                var report = QueueValidation.CheckScene(scene, shot);
                Assert.IsTrue(report.Valid);
                Assert.IsNotEmpty(report.warnings);
            }
            finally
            {
                UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        [Test]
        public void ConfigurationPreflightRejectsMissingQueue()
        {
            Assert.IsFalse(QueueValidation.CheckConfiguration(null).Valid);
        }
    }
}
