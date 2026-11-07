using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace CamLib
{
    [PublicAPI]
    public static class ExtensionsImage
    {
        public static void SetA(this Image image, float a)
        {
            Color color = image.color;
            color.a = a;
            image.color = color;
        }
    }
}