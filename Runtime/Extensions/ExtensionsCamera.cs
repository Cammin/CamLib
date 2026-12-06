using JetBrains.Annotations;
using UnityEngine;

namespace CamLib
{
    [PublicAPI]
    public static class CameraExtensions
    {
        public static Vector2 GetOrthographicSize(this Camera cam)
        {
            float height = 2f * cam.orthographicSize;
            float width = height * cam.aspect;
            return new Vector2(width, height);
        }
        
        public static Rect GetOrthographicRect(this Camera cam)
        {
            float height = 2f * cam.orthographicSize;
            float width = height * cam.aspect;
            return new Rect(0, 0, width, height)
            {
                center = cam.transform.position
            };
        }
        
        public static Bounds GetOrthographicBounds(this Camera cam)
        {
            float height = 2f * cam.orthographicSize;
            float width = height * cam.aspect;
            return new Bounds(cam.transform.position, new Vector3(width, height, 0));
        }
        
        /// <summary>
        /// Does a point exist inside the camera? Essentially if the camera is able to see this point.
        /// </summary>
        public static bool IsPointInside(this Camera cam, Vector2 pos)
        {
            Vector3 view = cam.WorldToViewportPoint(pos);
            return view.z > 0 &&
                   view.x >= 0 && view.x <= 1 &&
                   view.y >= 0 && view.y <= 1;
        }
        /// <summary>
        /// Does a point exist inside the camera? Essentially if the camera is able to see this point.
        /// </summary>
        public static bool IsPointInside(this Camera cam, Vector3 pos)
        {
            Vector3 view = cam.WorldToViewportPoint(pos);
            return view.z > 0 &&
                   view.x >= 0 && view.x <= 1 &&
                   view.y >= 0 && view.y <= 1;
        }
    }
}