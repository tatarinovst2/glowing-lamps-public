using UnityEngine;
using System.Collections;

namespace Kit.Mathk
{
    public static class Mathk
    {
        public static float AngleToHorizont(Vector2 vector2)
        {
            if (vector2.x > 0)
            {
                return Vector2.Angle(vector2, Vector2.right);
            }
            else
            {
                return Vector2.Angle(vector2, Vector2.left);
            }
        }

        public static float Angle(Vector2 vector2) // Default: right
        {
            if (vector2.y <= 0)
            {
                return Vector2.Angle(vector2, Vector2.right);
            }
            else
            {
                return Vector2.Angle(vector2, Vector2.left) + 180f;
            }
        }
    }
}
