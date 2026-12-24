using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace MatPom.Cinematic.Editor
{
    // Art-only post-production of existing SDR images. No scene or camera state changes.
    public static class FrameFinishing
    {
        [Serializable]
        sealed class FinishInfo
        {
            public string operation = "display-rgb-grade-v1";
            public string sourceReceiptSha256;
            public float saturation, contrast;
        }

        static string Hash(byte[] bytes)
        {
            using var sha = SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
        }

        public static string ExportGrade(string sourceDirectory, float saturation, float contrast, Func<int, int, bool> cancel = null)
        {
            if (string.IsNullOrWhiteSpace(sourceDirectory) || float.IsNaN(saturation) || float.IsNaN(contrast) ||
                saturation < 0f || saturation > 2f || contrast < 0.5f || contrast > 1.5f)
                throw new ArgumentException("Saturation must be 0–2 and contrast 0.5–1.5.");
            string source = Path.GetFullPath(sourceDirectory);
            string receipt = Path.Combine(source, "receipt.json");
            string receiptHash = Hash(File.ReadAllBytes(receipt));
            var input = FrameSequence.ReadVerified(source);
            if (Hash(File.ReadAllBytes(receipt)) != receiptHash) throw new InvalidDataException("Receipt changed during verification.");
            var parent = new DirectoryInfo(source).Parent ?? throw new ArgumentException("Select a shot directory, not a filesystem root.");
            string destination = Path.Combine(parent.FullName, "finish-" + Guid.NewGuid().ToString("N"));
            if (Directory.Exists(destination)) throw new IOException("Output already exists.");
            var info = new FinishInfo { sourceReceiptSha256 = receiptHash, saturation = saturation, contrast = contrast };
            string metadata = JsonUtility.ToJson(info, true);
            string fingerprint = Hash(Encoding.UTF8.GetBytes(metadata));
            Directory.CreateDirectory(destination);
            try
            {
                for (int i = 0; i < input.frames; i++)
                {
                    if (cancel?.Invoke(i, input.frames) == true) throw new OperationCanceledException();
                    string name = "frame_" + i.ToString("0000", CultureInfo.InvariantCulture) + ".png";
                    var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    try
                    {
                        byte[] sourceBytes = File.ReadAllBytes(Path.Combine(source, name));
                        if (Hash(sourceBytes) != input.hashes[i] || !texture.LoadImage(sourceBytes) ||
                            texture.width != input.width || texture.height != input.height)
                            throw new InvalidDataException("Source frame changed: " + name);
                        var pixels = texture.GetPixels32();
                        for (int j = 0; j < pixels.Length; j++) pixels[j] = Grade(pixels[j], saturation, contrast);
                        texture.SetPixels32(pixels);
                        texture.Apply(false);
                        using var output = new FileStream(Path.Combine(destination, name), FileMode.CreateNew, FileAccess.Write);
                        byte[] bytes = texture.EncodeToPNG();
                        output.Write(bytes, 0, bytes.Length);
                    }
                    finally { UnityEngine.Object.DestroyImmediate(texture); }
                }
                if (Hash(File.ReadAllBytes(receipt)) != receiptHash ||
                    !FrameSequence.Verify(source, input.fingerprint, input.frames, input.width, input.height, input.fps))
                    throw new InvalidDataException("Source changed during finishing.");
                File.WriteAllText(Path.Combine(destination, "finish.json"), metadata);
                FrameSequence.Seal(destination, fingerprint, input.frames, input.width, input.height, input.fps);
                return destination;
            }
            // Deliberately retain failed attempts without a completion receipt.
            catch (OperationCanceledException) { throw; }
            catch (Exception ex) { throw new IOException("Finishing incomplete: " + destination, ex); }
        }

        public static bool VerifyGrade(string directory)
        {
            try
            {
                var output = FrameSequence.ReadVerified(directory);
                return output.fingerprint == Hash(File.ReadAllBytes(Path.Combine(directory, "finish.json")));
            }
            catch (Exception ex) when (ex is IOException || ex is ArgumentException || ex is InvalidDataException || ex is UnauthorizedAccessException) { return false; }
        }

        internal static Color32 Grade(Color32 px, float saturation, float contrast)
        {
            // Artistic luma approximation on display-coded RGB; not HDR or calibrated colorimetry.
            float luma = 0.2126f * px.r + 0.7152f * px.g + 0.0722f * px.b;
            byte Channel(byte value) => (byte)Mathf.Clamp(Mathf.RoundToInt((luma + (value - luma) * saturation - 127.5f) * contrast + 127.5f), 0, 255);
            return new Color32(Channel(px.r), Channel(px.g), Channel(px.b), px.a);
        }
    }
}
