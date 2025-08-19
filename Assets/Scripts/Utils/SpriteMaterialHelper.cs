using UnityEngine;

namespace TcgEngine.Utils
{
    public static class SpriteMaterialHelper
    {
        public static Material SpriteToMaterial(Sprite sprite)
        {
            if (sprite == null) return null;

            Material mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            mat.mainTexture = sprite.texture;

            mat.SetFloat("_Surface", 1); // Transparent
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;

            return mat;
        }
    }

}
