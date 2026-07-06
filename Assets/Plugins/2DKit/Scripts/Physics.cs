using System.Collections.Generic;
using UnityEngine;

namespace Kit.Physics
{
    public static class PhysicsFunctions
    {
        public static bool IsVisibilityBlocked(Vector2 position1, Vector2 position2, LayerMask collisionLayerMask,
            List<GameObject> ignoreGameObjects = null)
        {
            if (ignoreGameObjects == null)
            {
                RaycastHit2D hit = Physics2D.Raycast(position1, position2 - position1,
                    Vector2.Distance(position1, position2), collisionLayerMask);

                if (hit.collider == null)
                {
                    return false;
                }

                return true;
            }

            List<GameObject> ignoreGameObjectsAndChildren = new List<GameObject>();

            foreach (GameObject ignoreGameObject in ignoreGameObjects)
            {
                ignoreGameObjectsAndChildren.Add(ignoreGameObject);
                ignoreGameObjectsAndChildren.AddRange(GetChildren(ignoreGameObject));
            }

            RaycastHit2D[] hits = Physics2D.RaycastAll(position1, position2 - position1,
                Vector2.Distance(position1, position2), collisionLayerMask);

            foreach (RaycastHit2D hit in hits)
            {
                if (ignoreGameObjectsAndChildren.Contains(hit.collider.gameObject) == false)
                {
                    return true;
                }
            }

            return false;

            List<GameObject> GetChildren(GameObject parent)
            {
                List<GameObject> children = new List<GameObject>();

                foreach (Transform child in parent.transform)
                {
                    children.Add(child.gameObject);
                    children.AddRange(GetChildren(child.gameObject));
                }

                return children;
            }
        }
    }
}
