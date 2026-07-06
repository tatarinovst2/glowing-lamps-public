using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Kit.Controls;

namespace Kit.UI
{
    public class UIBackgroundScript : MonoBehaviour
    {
        public bool isVertical = true;
        public float extraLength = 0f;
        public float borderWidth = 12;

        public float yOffset;
        public float length;

        public Color borderColor;
        public Color backgroundColor;

        public Image border;
        public Image background;

        protected void UpdateObjectsPosition()
        {
            if (isVertical == false)
            {
                if (border != null)
                {
                    border.rectTransform.sizeDelta = new Vector2(length + 2 * (extraLength + borderWidth),
                        border.rectTransform.sizeDelta.y);
                    border.rectTransform.localPosition = new Vector3(0f, yOffset, 0f);
                }

                if (background != null)
                {
                    background.rectTransform.sizeDelta = new Vector2(length + 2 * (extraLength + borderWidth),
                        background.rectTransform.sizeDelta.y);
                    background.rectTransform.localPosition = new Vector3(0f, yOffset, 0f);
                }
            }
            else
            {
                if (border != null)
                {
                    border.rectTransform.sizeDelta = new Vector2(border.rectTransform.sizeDelta.x,
                        length + 2 * (extraLength + borderWidth));
                    border.rectTransform.localPosition = new Vector3(0f, yOffset, 0f);
                }

                if (background != null)
                {
                    background.rectTransform.sizeDelta = new Vector2(background.rectTransform.sizeDelta.x,
                        length + 2 * (extraLength + borderWidth));
                    background.rectTransform.localPosition = new Vector3(0f, yOffset, 0f);
                }
            }
        }

        protected void Update()
        {
            UpdateObjectsPosition();
            border?.SetColor(borderColor);
            background?.SetColor(backgroundColor);
        }

        public bool IsMousePositionInside()
        {
            Vector2 mousePosition = ControlsScript.MousePosition();

            Image backgroundImage = background;

            if (background == null)
            {
                if (border != null)
                {
                    backgroundImage = border;
                }
                else
                {
                    return false;
                }
            }

            if ((mousePosition.x <
                 backgroundImage.transform.position.x + 10f + (backgroundImage.rectTransform.sizeDelta.x / 2f)) &&
                (mousePosition.x >
                 backgroundImage.transform.position.x - 10f - (backgroundImage.rectTransform.sizeDelta.x / 2f)) &&
                (mousePosition.y <
                 backgroundImage.transform.position.y + 10f + (backgroundImage.rectTransform.sizeDelta.y / 2f)) &&
                (mousePosition.y > backgroundImage.transform.position.y - 10f - (backgroundImage.rectTransform.sizeDelta.y / 2f)))
            {
                return true;
            }

            return false;
        }
    }
}