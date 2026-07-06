using UnityEngine;

namespace Kit.UI
{
    [DefaultExecutionOrder(-100)]
    [RequireComponent(typeof(Canvas))]
    public class UICanvasScript : MonoBehaviour
    {
        private static Canvas _canvas;
        public static Canvas Canvas => _canvas;

        private void Awake()
        {
            _canvas = GetComponent<Canvas>();
        }

        private void OnDestroy()
        {
            _canvas = null;
        }

        public static GameObject CreateElement(GameObject prefab, Transform parentTransform, Vector2 localPosition = new(), float zPosition = 0f, bool resetScale = true)
        {
            GameObject menuObject = Instantiate(prefab, parentTransform, false);

            if (_canvas == null)
            {
                Debug.LogError("Error - no canvas found");
            }

            menuObject.transform.localPosition = new Vector3(localPosition.x, localPosition.y, zPosition);

            if (resetScale)
            {
                menuObject.transform.localScale = Vector3.one;
            }

            return menuObject;
        }

        public static GameObject CreateElement(GameObject prefab, Vector2 localPosition = new(), float zPosition = 0f, bool resetScale = true)
        {
            return CreateElement(prefab, _canvas.transform, localPosition, zPosition, resetScale);
        }

        public static GameObject CreateElement(string path, GameObject parent, Vector2 localPosition = new(), float zPosition = 0f, bool resetScale = true)
        {
            return CreateElement(Resources.Load<GameObject>(path), parent.transform, localPosition, zPosition, resetScale);
        }

        public static GameObject CreateElement(string path, Vector2 localPosition = new(), float zPosition = 0f, bool resetScale = true)
        {
            if (_canvas == null)
            {
                Debug.LogError("Error - no canvas found");
            }
            
            return CreateElement(Resources.Load<GameObject>(path), _canvas.transform, localPosition, zPosition, resetScale);
        }
    }
}