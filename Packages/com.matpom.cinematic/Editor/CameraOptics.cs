using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MatPom.Cinematic.Editor
{
    public enum LensLook { Clean, Wide, Film }

    public static class CameraOptics
    {
        public static void ApplyLens(Camera camera, LensLook look)
        {
            if (!camera || camera.orthographic || !Enum.IsDefined(typeof(LensLook), look))
                throw new ArgumentException("Select a perspective camera and a valid lens look.");
            camera.usePhysicalProperties = true;
            camera.sensorSize = new Vector2(36f, 24f);
            camera.gateFit = Camera.GateFitMode.Vertical;
            camera.lensShift = Vector2.zero;
            camera.focalLength = look == LensLook.Wide ? 24f : look == LensLook.Film ? 35f : 50f;
        }

        // The caller owns the profile; shared project assets must not be passed here.
        public static void ApplyLook(VolumeProfile profile, LensLook look)
        {
            if (!profile || !Enum.IsDefined(typeof(LensLook), look))
                throw new ArgumentException("Select a valid volume profile and lens look.");
            var distortion = Get<LensDistortion>(profile);
            distortion.intensity.Override(look == LensLook.Wide ? -0.12f : 0f);
            distortion.scale.Override(1f);
            distortion.xMultiplier.Override(1f);
            distortion.yMultiplier.Override(1f);
            distortion.center.Override(new Vector2(0.5f, 0.5f));
            var grain = Get<FilmGrain>(profile);
            grain.intensity.Override(look == LensLook.Film ? 0.18f : 0f);
            grain.response.Override(0.8f);
            var chromatic = Get<ChromaticAberration>(profile);
            chromatic.intensity.Override(look == LensLook.Film ? 0.06f : 0f);
            var vignette = Get<Vignette>(profile);
            vignette.intensity.Override(look == LensLook.Film ? 0.14f : 0f);
            vignette.center.Override(new Vector2(0.5f, 0.5f));
            vignette.smoothness.Override(0.45f);
        }

        static T Get<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (!profile.TryGet<T>(out var component)) component = profile.Add<T>(false);
            component.active = true;
            return component;
        }

        public static VolumeProfile CreateProfileCopy(VolumeProfile source, string path, LensLook look)
        {
            if (string.IsNullOrEmpty(path) || !path.StartsWith("Assets/", StringComparison.Ordinal) ||
                !path.EndsWith(".asset", StringComparison.Ordinal) || path.Contains("\\") ||
                Array.Exists(path.Split('/'), part => part == ".." || part == "." || part == "") ||
                !AssetDatabase.IsValidFolder(System.IO.Path.GetDirectoryName(path)?.Replace('\\', '/')) ||
                AssetDatabase.LoadMainAssetAtPath(path) || System.IO.File.Exists(path))
                throw new ArgumentException("Choose a new asset path inside Assets.");
            if (!Enum.IsDefined(typeof(LensLook), look)) throw new ArgumentException("Invalid lens look.");
            string sourcePath = source ? AssetDatabase.GetAssetPath(source) : "";
            if (source && string.IsNullOrEmpty(sourcePath))
                throw new ArgumentException("Save the source volume profile first.");
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            // Copy components, not their references, to keep the original immutable.
            try
            {
                if (source)
                    foreach (var component in source.components)
                        if (component) profile.components.Add(UnityEngine.Object.Instantiate(component));
                ApplyLook(profile, look);
                AssetDatabase.CreateAsset(profile, path);
                foreach (var component in profile.components)
                {
                    component.name = component.GetType().Name;
                    component.hideFlags = HideFlags.HideInHierarchy | HideFlags.HideInInspector;
                    AssetDatabase.AddObjectToAsset(component, profile);
                }
                EditorUtility.SetDirty(profile);
                AssetDatabase.SaveAssetIfDirty(profile);
                return profile;
            }
            catch
            {
                if (AssetDatabase.GetAssetPath(profile) == path) AssetDatabase.DeleteAsset(path);
                else
                {
                    foreach (var component in profile.components) UnityEngine.Object.DestroyImmediate(component);
                    UnityEngine.Object.DestroyImmediate(profile);
                }
                throw;
            }
        }
    }
}
