using System;
using System.IO;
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
                texture.SetPixels(new Color[16]);
                texture.Apply();
                File.WriteAllBytes(Path.Combine(directory, $"frame_{index:0000}.png"), texture.EncodeToPNG());
            }
            finally { UnityEngine.Object.DestroyImmediate(texture); }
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
    }
}
