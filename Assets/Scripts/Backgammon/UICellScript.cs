using System;
using System.Collections.Generic;
using Backgammon.AI;
using Kit.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Backgammon
{
    // public class UICellScript : UIImageButtonScript, IDropHandler
    public class UICellScript : UIImageButtonScript
    {
        [Header("UICell")]
        [SerializeField]
        private int _id;

        [SerializeField]
        private float _extraCheckersVerticalShift;

        private List<UIChipScript> _uiChipScripts = new();
        public List<UIChipScript> UIChipScripts => _uiChipScripts;

        private bool _placeable;

        // public delegate void OnCheckerReceived(UICheckerScript uiCheckerScript, UICellScript uiCellScript);
        // public static event OnCheckerReceived OnCheckerReceivedEvent;

        protected override void Awake()
        {
            base.Awake();

            // OnCheckerReceivedEvent += OnReceiveChecker;
        }

        private void OnDestroy()
        {
            // OnCheckerReceivedEvent -= OnReceiveChecker;
        }

        // private void OnReceiveChecker(UICheckerScript uiCheckerScript, UICellScript uiCellScript)
        // {
        //     if (uiCellScript == this)
        //     {
        //         return;
        //     }
        //
        //     if (_uiCheckerScripts.Contains(uiCheckerScript))
        //     {
        //         // Remove the checker from the list because it is no longer ours
        //         _uiCheckerScripts.Remove(uiCheckerScript);
        //     }
        // }

        // public void OnDrop(PointerEventData eventData)
        // {
        //     UICheckerScript uiCheckerScript = eventData.pointerDrag.GetComponent<UICheckerScript>();
        //
        //     if (uiCheckerScript != null)
        //     {
        //         if (_uiCheckerScripts.Contains(uiCheckerScript))
        //         {
        //             // Dropped on the same point => Restore the position
        //             int index = _uiCheckerScripts.IndexOf(uiCheckerScript);
        //             uiCheckerScript.transform.localPosition = GetCheckerPositionAt(index);
        //             return;
        //         }
        //         
        //         uiCheckerScript.transform.localPosition = GetNewCheckerPosition();
        //         OnCheckerReceivedEvent?.Invoke(uiCheckerScript, this);
        //         _uiCheckerScripts.Add(uiCheckerScript);
        //     }
        // }

        public Vector2 GetNewCheckerPosition(bool startCell = false)
        {
            return GetCheckerPositionAt(_uiChipScripts.Count, startCell: startCell);
        }
        
        public Vector2 GetLastCheckerPosition(bool startCell = false)
        {
            return GetCheckerPositionAt(_uiChipScripts.Count - 1, startCell: startCell);
        }

        private Vector2 GetCheckerPositionAt(int index, bool startCell = false)
        {
            Vector2 position = GetBorderRectTransform().anchoredPosition;
            float verticalShift = _extraCheckersVerticalShift * index;

            if (startCell)
            {
                verticalShift *= 0.4f;
            }

            position.y += verticalShift;

            return position;
        }
    }
}
