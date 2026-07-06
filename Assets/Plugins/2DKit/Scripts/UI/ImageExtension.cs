using UnityEngine;
using UnityEngine.UI;

namespace Kit.UI
{
    public static class ImageExtension
    {
        public static Image SetOpacity(this Image thisImage, float opacity)
        {
            thisImage.color = new Color(thisImage.color.r, thisImage.color.g, thisImage.color.b, opacity);

            return thisImage;
        }

        public static Image SetOpacityMultiplied(this Image thisImage, float opacity, Color color)
        {
            thisImage.color = new Color(thisImage.color.r, thisImage.color.g, thisImage.color.b, opacity * color.a);

            return thisImage;
        }

        public static Image SetColor(this Image thisImage, Color color)
        {
            thisImage.color = new Color(color.r, color.g, color.b, thisImage.color.a);

            return thisImage;
        }
    }
}