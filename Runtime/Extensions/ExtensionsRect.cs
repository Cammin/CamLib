using UnityEngine;

namespace CamLib
{
    public static class ExtensionsRect
    {
        public static Bounds ToBounds(this Rect rect)
        {
            return new Bounds(rect.center, new Vector3(rect.width, rect.height, 0f));
        }
    }
}