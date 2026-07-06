using UnityEngine;
using UnityEngine.EventSystems;

namespace Backgammon
{
    public class UIChipScript : MonoBehaviour//, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private RectTransform _rectTransform;
        public RectTransform RectTransform => _rectTransform;

        private Canvas _canvas;
        private CanvasGroup _canvasGroup;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _canvas = FindObjectOfType<Canvas>();
            _canvasGroup = GetComponent<CanvasGroup>();

            if (_canvasGroup == null)
            {
                _canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }

        // public void OnBeginDrag(PointerEventData eventData)
        // {
        //     _canvasGroup.blocksRaycasts = false;
        // }
        //
        // public void OnDrag(PointerEventData eventData)
        // {
        //     _rectTransform.anchoredPosition += eventData.delta / _canvas.scaleFactor;
        // }

        // public void OnEndDrag(PointerEventData eventData)
        // {
        //     _canvasGroup.blocksRaycasts = true;
        // }
    }
}
