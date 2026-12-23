using UnityEngine;

namespace MatPom.Cinematic
{
    // Author-provided alternate renderers; never clone or move scene objects.
    public sealed class ProxySet : MonoBehaviour
    {
        public Renderer[] draft = System.Array.Empty<Renderer>();
        public Renderer[] detail = System.Array.Empty<Renderer>();
    }
}
