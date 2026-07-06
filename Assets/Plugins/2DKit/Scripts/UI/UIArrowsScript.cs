using UnityEngine;
using Kit.Controls;

namespace Kit.UI
{
    public interface IPageable
    {
        public int CurrentPage { get; }
        public int PageCount { get; }
        public void PageUp();
        public void PageDown();
    }

    public class UIArrowsScript : MonoBehaviour
    {
        [SerializeField]
        private GameObject _pageableParent;
        private IPageable _pageable;

        [SerializeField]
        private UIImageButtonScript _backwardsButtonScript;
        [SerializeField]
        private UIImageButtonScript _forwardsButtonScript;

        private bool _backwardsArrowActive;
        public bool BackwardsArrowActive => _backwardsArrowActive;
        private bool _forwardsArrowActive;
        public bool ForwardsArrowActive => _forwardsArrowActive;

        private bool _backwardsArrowIsChosen;
        private bool _forwardsArrowIsChosen;

        private void Awake()
        {
            _pageable = _pageableParent.GetComponent<IPageable>();
        }

        private void UpdateStates()
        {
            _forwardsArrowActive = _pageable.CurrentPage < _pageable.PageCount - 1;
            _backwardsArrowActive = _pageable.CurrentPage > 0;

            if (_forwardsArrowActive == false)
            {
                _forwardsButtonScript.SetState(ButtonPresenterState.Secondary);
            }
            else
            {
                if (_forwardsArrowIsChosen)
                {
                    _forwardsButtonScript.SetState(ButtonPresenterState.PrimaryChosen);
                }
                else
                {
                    _forwardsButtonScript.SetState(ButtonPresenterState.Primary);
                }
            }

            if (_backwardsArrowActive == false)
            {
                _backwardsButtonScript.SetState(ButtonPresenterState.Secondary);
            }
            else
            {
                if (_backwardsArrowIsChosen)
                {
                    _backwardsButtonScript.SetState(ButtonPresenterState.PrimaryChosen);
                }
                else
                {
                    _backwardsButtonScript.SetState(ButtonPresenterState.Primary);
                }
            }
        }

        private void UpdateMouseChoosing()
        {
            _backwardsArrowIsChosen = false;
            _forwardsArrowIsChosen = false;

            if (_backwardsButtonScript.IsMousePositionInside() && _backwardsArrowActive)
            {
                _backwardsArrowIsChosen = true;

                if (ControlsScript.UIControls.BindWithName("Mouse Left").Down)
                {
                    _pageable.PageDown();
                }
            }

            if (_forwardsButtonScript.IsMousePositionInside() && _forwardsArrowActive)
            {
                _forwardsArrowIsChosen = true;

                if (ControlsScript.UIControls.BindWithName("Mouse Left").Down)
                {
                    _pageable.PageUp();
                }
            }
        }

        private void Update()
        {
            UpdateStates();
            UpdateMouseChoosing();
        }
    }
}