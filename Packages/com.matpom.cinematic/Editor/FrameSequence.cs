using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using UnityEngine;

namespace MatPom.Cinematic.Editor
{
    public static class FrameSequence
    {
        [Serializable]
        class Frame
        {
            public string name, sha256;
            public long bytes;
        }

        [Serializable]
        class Receipt
        {
            public int schema = 1, frames, width, height, fps;
            public string fingerprint;
            public Frame[] files;
        }

        const string ReceiptName = "receipt.json";

        static string Hash(string path)
        {
            using var stream = File.OpenRead(path);
            using var sha = SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
        }

        static int ReadInt(byte[] b, int offset)
            => (b[offset] << 24) | (b[offset + 1] << 16) | (b[offset + 2] << 8) | b[offset + 3];

        static Frame[] Inspect(string directory, int frames, int width, int height)
        {
            var numbered = new SortedDictionary<int, Frame>();
            foreach (var path in Directory.GetFiles(directory, "*.png"))
            {
                var name = Path.GetFileName(path);
                var match = Regex.Match(name, @"^frame_([0-9]+)\.png$");
                if (!match.Success || !int.TryParse(match.Groups[1].Value, out var index) || name != $"frame_{index:0000}.png")
                    throw new InvalidDataException("Unexpected PNG name: " + name);
                // Decode with Unity, not just a header: reject unreadable images.
                var texture = new Texture2D(2, 2);
                try
                {
                    var bytes = File.ReadAllBytes(path);
                    if (bytes.Length < 33 || bytes[0] != 137 || bytes[1] != 80 || bytes[2] != 78 ||
                        bytes[3] != 71 || ReadInt(bytes, 16) != width || ReadInt(bytes, 20) != height ||
                        !texture.LoadImage(bytes, true) || texture.width != width || texture.height != height)
                        throw new InvalidDataException("Invalid PNG or resolution: " + name);
                    numbered.Add(index, new Frame { name = name, sha256 = Hash(path), bytes = bytes.LongLength });
                }
                finally { UnityEngine.Object.DestroyImmediate(texture); }
            }
            if (numbered.Count != frames || !numbered.Keys.SequenceEqual(Enumerable.Range(0, frames)))
                throw new InvalidDataException("Expected a complete contiguous sequence starting at frame zero.");
            return numbered.Values.ToArray();
        }

        public static void Seal(string directory, string fingerprint, int frames, int width, int height, int fps)
        {
            if (!ValidParameters(fingerprint, frames, width, height, fps))
                throw new ArgumentException("Invalid sequence parameters.");
            var receipt = new Receipt
            {
                fingerprint = fingerprint, frames = frames, width = width, height = height, fps = fps,
                files = Inspect(directory, frames, width, height)
            };
            var path = Path.Combine(directory, ReceiptName);
            var temp = path + ".tmp";
            File.WriteAllText(temp, JsonUtility.ToJson(receipt, true));
            // No overwrite: completed attempts remain immutable.
            File.Move(temp, path);
        }

        public static (string fingerprint, int frames, int width, int height, int fps, string[] hashes) ReadVerified(string directory)
        {
            var stored = JsonUtility.FromJson<Receipt>(File.ReadAllText(Path.Combine(directory, ReceiptName)));
            if (stored == null || !VerifyReceipt(directory, stored, stored.fingerprint, stored.frames, stored.width, stored.height, stored.fps))
                throw new InvalidDataException("Source sequence failed verification.");
            return (stored.fingerprint, stored.frames, stored.width, stored.height, stored.fps, stored.files.Select(frame => frame.sha256).ToArray());
        }

        public static bool Verify(string directory, string fingerprint, int frames, int width, int height, int fps)
        {
            try
            {
                if (!ValidParameters(fingerprint, frames, width, height, fps)) return false;
                var stored = JsonUtility.FromJson<Receipt>(File.ReadAllText(Path.Combine(directory, ReceiptName)));
                return VerifyReceipt(directory, stored, fingerprint, frames, width, height, fps);
            }
            catch (Exception ex) when (IsVerificationFailure(ex)) { return false; }
        }

        // Verify exactly the receipt snapshot supplied by the caller.
        static bool VerifyReceipt(string directory, Receipt stored, string fingerprint, int frames, int width, int height, int fps)
        {
            try
            {
                if (!ValidParameters(fingerprint, frames, width, height, fps)) return false;
                if (stored == null || stored.schema != 1 || stored.fingerprint != fingerprint ||
                    stored.frames != frames || stored.width != width || stored.height != height || stored.fps != fps ||
                    stored.files == null) return false;
                var actual = Inspect(directory, frames, width, height);
                return actual.Length == stored.files.Length && actual.Zip(stored.files,
                    (a, b) => b != null && a.name == b.name && a.sha256 == b.sha256 && a.bytes == b.bytes).All(x => x);
            }
            catch (Exception ex) when (IsVerificationFailure(ex)) { return false; }
        }

        static bool ValidParameters(string fingerprint, int frames, int width, int height, int fps)
            => frames >= 1 && width >= 1 && height >= 1 && fps >= 1 && fps <= 120 && !string.IsNullOrEmpty(fingerprint);

        static bool IsVerificationFailure(Exception ex)
            => ex is IOException || ex is InvalidDataException || ex is ArgumentException || ex is InvalidOperationException ||
               ex is UnauthorizedAccessException || ex is UnityException;
    }
}
