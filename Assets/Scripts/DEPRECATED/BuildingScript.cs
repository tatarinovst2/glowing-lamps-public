using System.Collections;
using System.Collections.Generic;
using Kit.Camera;
using UnityEngine;

namespace GlowingLamps.Deprecated
{
    [System.Serializable]
    public class Rectangle
    {
        public float maxY;
        public float maxX;
        public float minY;
        public float minX;

        public bool PositionIsInside(Vector2 vector2)
        {
            if (vector2.x < maxX && vector2.x > minX && vector2.y < maxY && vector2.y > minY)
            {
                return true;
            }

            return false;
        }
    }

    public class BuildingScript : MonoBehaviour
    {
        public Rectangle area;

        private float timeToChangeOpacity = 0.3f;

        [System.NonSerialized] public List<GameObject> objectsWithSprites = new List<GameObject>();

        [System.NonSerialized] public float opacity = 1f;

        private void Start()
        {
            // Set objects with sprites

            List<GameObject> allChildren = UsefulFunctions.ReturnAllChildren(gameObject);
            allChildren.Add(gameObject);

            objectsWithSprites = new List<GameObject>();

            for (int i = 0; i < allChildren.Count; i++)
            {
                if (allChildren[i].TryGetComponent<SpriteRenderer>(out _))
                {
                    objectsWithSprites.Add(allChildren[i]);
                }
            }

            //

            bool playerIsInside = area.PositionIsInside(PlayerScript.Instance.Position());

            if (playerIsInside)
            {
                opacity = 0f;
            }
            else
            {
                opacity = 1f;
            }

            SetRendererOpacity();
        }

        private void SetRendererOpacity()
        {
            for (int i = 0; i < objectsWithSprites.Count; i++)
            {
                if (opacity == 0f)
                {
                    objectsWithSprites[i].SetActive(false);
                }
                else
                {
                    objectsWithSprites[i].SetActive(true);
                }

                Color spriteColor = objectsWithSprites[i].GetComponent<SpriteRenderer>().color;

                objectsWithSprites[i].GetComponent<SpriteRenderer>().color =
                    new Color(spriteColor.r, spriteColor.g, spriteColor.b, opacity);
            }
        }

        private void Update()
        {
            bool playerIsInside = area.PositionIsInside(PlayerScript.Instance.Position());

            if (playerIsInside)
            {
                if (opacity <= 0f)
                {
                    opacity = 0f;
                }
                else
                {
                    opacity -= Time.deltaTime * (1f / timeToChangeOpacity);
                }
            }
            else
            {
                if (opacity >= 1f)
                {
                    opacity = 1f;
                }
                else
                {
                    opacity += Time.deltaTime * (1f / timeToChangeOpacity);
                }
            }

            SetRendererOpacity();
        }
    }
}
