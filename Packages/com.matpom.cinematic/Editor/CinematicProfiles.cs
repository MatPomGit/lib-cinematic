using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace MatPom.Cinematic.Editor
{
    public enum CinematicMode { Draft, LookDev, Film, Photo }

    [CreateAssetMenu(menuName = "Cinematic/Quality Profiles")]
    public sealed class CinematicProfiles : ScriptableObject
    {
        public RenderPipelineAsset draft, lookDev, film, photo;

        public RenderPipelineAsset Get(CinematicMode mode)
        {
            return mode switch
            {
                CinematicMode.Draft => draft,
                CinematicMode.LookDev => lookDev,
                CinematicMode.Film => film,
                CinematicMode.Photo => photo,
                _ => throw new ArgumentOutOfRangeException(nameof(mode))
            };
        }
    }
}
