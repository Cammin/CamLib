using JetBrains.Annotations;
using UnityEngine;

namespace CamLib
{
    [PublicAPI]
    public static class BoundsExtensions
    {
        /// <summary>
        /// Random point inside a bounds
        /// </summary>
        public static Vector3 RandomPoint(this Bounds bounds) 
        {
            return new Vector3(
                Random.Range(bounds.min.x, bounds.max.x),
                Random.Range(bounds.min.y, bounds.max.y),
                Random.Range(bounds.min.z, bounds.max.z)
            );
        }
        
        public static Rect ToRect(this Bounds bounds)
        {
            return new Rect(bounds.center, bounds.size);
        }
        
        public static bool Intersects2D(this Bounds a, Bounds b)
        {
            return a.min.x <= b.max.x && a.max.x >= b.min.x && a.min.y <= b.max.y && a.max.y >= b.min.y;
        }
    }
}
