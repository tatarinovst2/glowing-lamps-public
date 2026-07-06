using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Kit.Controls;

public enum UISmallMenuType
{
    Horizontal,
    Vertical,
    Slider,
    PagedOnly,
    Tiled,
    Custom
}

namespace Kit.UI
{
    public class UIButtonPresenterListScript : UIWindow
    {
        [Header("Main variables")]
        [SerializeField]
        private List<UIButtonScript> _uiButtonScripts = new();
        protected List<UIButtonScript> UIButtonScripts => _uiButtonScripts;

        private int _chosenElementNumber;
        protected int ChosenElementNumber => _chosenElementNumber;

        [SerializeField]
        private AudioClip _buttonScroll;
        [SerializeField]
        private AudioClip _buttonAction;
        protected AudioClip ButtonAction => _buttonAction;

        // Weights for directional (alignment) and proximity (distance) scoring
        private float _alignmentWeight = 0.7f;
        private float _distanceWeight = 0.3f;

        protected void SetChosenElementNumber(int elementNumber)
        {
            if (elementNumber != _chosenElementNumber)
            {
                _chosenElementNumber = elementNumber;
                OnChosenElementNumberChanged();
            }
        }

        protected virtual void Action(int buttonNumber)
        {
            if (buttonNumber >= _uiButtonScripts.Count || buttonNumber < 0)
            {
                Debug.Log("Action() - error - smth wrong with buttonPresenters");
                return;
            }

            if (_buttonAction != null)
            {
                if (UIAudioSource.Instance == null)
                {
                    Debug.LogError("UIButtonPresenterListScript - Action(int) - UIAudioSource instance not found");
                    return;
                }

                UIAudioSource.Instance.Play(_buttonAction);
            }
        }

        protected virtual void Action(string buttonName)
        {
            if (_buttonAction != null)
            {
                if (UIAudioSource.Instance == null)
                {
                    Debug.LogError("UIButtonPresenterListScript - Action(string) - UIAudioSource instance not found");
                    return;
                }

                UIAudioSource.Instance.Play(_buttonAction);
            }
        }

        protected virtual void Action(UIButtonScript buttonScript)
        {
            if (buttonScript == null)
            {
                Debug.Log("Action() - error - buttonScript is null");
                return;
            }

            if (_buttonAction != null)
            {
                if (UIAudioSource.Instance == null)
                {
                    Debug.LogError("UIButtonPresenterListScript - Action(UIButtonScript) - UIAudioSource instance not found");
                    return;
                }

                UIAudioSource.Instance.Play(_buttonAction);
            }
        }

        protected override void TryAction()
        {
            if (_chosenElementNumber < _uiButtonScripts.Count)
            {
                Action(_uiButtonScripts[_chosenElementNumber].ButtonName);
            }

            Action(_chosenElementNumber);
            Action(_uiButtonScripts[_chosenElementNumber]);
        }

        protected virtual void Context()
        {

        }

        protected virtual void OnEnable()
        {
            _chosenElementNumber = 0;
            OnChosenElementNumberChanged();
        }

        protected virtual void OnChosenElementNumberChanged()
        {
            if (_buttonScroll != null)
            {
                if (UIAudioSource.Instance == null)
                {
                    Debug.LogError("UIButtonPresenterListScript - OnChosenElementNumberChanged() - UIAudioSource instance not found");
                    return;
                }

                UIAudioSource.Instance.Play(_buttonScroll);
            }
        }

        protected virtual void UpdateStates()
        {
            // Clear
            for (int i = 0; i < _uiButtonScripts.Count; i++)
            {
                _uiButtonScripts[i].SetState(ButtonPresenterState.Disabled);
            }

            // Set state
            for (int i = 0; i < _uiButtonScripts.Count; i++)
            {
                if (_uiButtonScripts[i].isActiveAndEnabled == false)
                {
                    continue;
                }

                if (_chosenElementNumber == i)
                {
                    _uiButtonScripts[i].SetState(ButtonPresenterState.PrimaryChosen);
                }
                else
                {
                    _uiButtonScripts[i].SetState(ButtonPresenterState.Primary);
                }
            }
        }

        private bool MoveLeft()
        {
            if ((ControlsScript.UIControls.StickWithName("Movement").West.Down) ||
                (ControlsScript.UIControls.StickWithName("Movement 2").West.Down))
            {
                return true;
            }

            return false;
        }

        private bool MoveRight()
        {
            if ((ControlsScript.UIControls.StickWithName("Movement").East.Down) ||
                (ControlsScript.UIControls.StickWithName("Movement 2").East.Down))
            {
                return true;
            }

            return false;
        }

        // Converts a RectTransform's center to absolute (screen) coordinates,
        // so comparisons work across different parent hierarchies and canvases.
        private Vector2 GetAbsoluteScreenCenter(RectTransform rectTransform)
        {
            if (rectTransform == null)
                return Vector2.zero;

            Canvas canvas = rectTransform.GetComponentInParent<Canvas>();
            if (canvas != null)
                canvas = canvas.rootCanvas;

            UnityEngine.Camera cam = null;
            if (canvas != null &&
                (canvas.renderMode == RenderMode.ScreenSpaceCamera || canvas.renderMode == RenderMode.WorldSpace))
            {
                cam = canvas.worldCamera;
            }

            // Use the rect center to represent the button's "position" for navigation
            Vector3 worldCenter = rectTransform.TransformPoint(rectTransform.rect.center);
            return RectTransformUtility.WorldToScreenPoint(cam, worldCenter);
        }

        protected UIButtonScript GetClosestCellByDirection(Vector2 direction, List<UIButtonScript> availableButtonScripts = null)
        {
            if (availableButtonScripts == null)
                availableButtonScripts = _uiButtonScripts;

            if (_uiButtonScripts == null || _uiButtonScripts.Count == 0)
            {
                return null;
            }

            if (_chosenElementNumber < 0 || _chosenElementNumber >= _uiButtonScripts.Count)
            {
                return null;
            }

            // Ensure the input direction is normalized
            Vector2 normalizedDirection = direction.normalized;
            if (normalizedDirection.sqrMagnitude == 0f)
            {
                return null;
            }

            UIButtonScript currentButton = _uiButtonScripts[_chosenElementNumber];
            if (currentButton == null || currentButton.GetBorderRectTransform() == null)
            {
                return null;
            }

            // Use absolute (screen) space positions for all calculations
            Vector2 currentPos = GetAbsoluteScreenCenter(currentButton.GetBorderRectTransform());

            UIButtonScript bestButton = null;
            float bestScore = float.MinValue;

            // Determine the maximum distance for normalization in absolute (screen) space
            float maxDistance = 0f;
            for (int i = 0; i < availableButtonScripts.Count; i++)
            {
                UIButtonScript button = availableButtonScripts[i];
                if (button == null || button == currentButton || button.GetBorderRectTransform() == null)
                {
                    continue;
                }

                Vector2 pos = GetAbsoluteScreenCenter(button.GetBorderRectTransform());
                float dist = Vector2.Distance(pos, currentPos);
                if (dist > maxDistance)
                {
                    maxDistance = dist;
                }
            }

            // Handle the case where all cells overlap or only one is present
            if (maxDistance == 0f)
            {
                return null;
            }

            for (int i = 0; i < availableButtonScripts.Count; i++)
            {
                UIButtonScript buttonScript = availableButtonScripts[i];

                if (buttonScript == null || buttonScript == currentButton ||
                    buttonScript.GetBorderRectTransform() == null)
                {
                    continue;
                }

                Vector2 otherPos = GetAbsoluteScreenCenter(buttonScript.GetBorderRectTransform());
                Vector2 toOther = otherPos - currentPos;

                if (toOther.sqrMagnitude <= Mathf.Epsilon)
                {
                    continue;
                }

                Vector2 directionToCell = toOther.normalized;
                float dotProduct = Vector2.Dot(directionToCell, normalizedDirection);

                // Only consider buttons that lie in the requested direction
                if (dotProduct <= 0f)
                {
                    continue;
                }

                float distance = toOther.magnitude;
                float normalizedDistance = distance / maxDistance; // [0,1]

                // Composite score: favor alignment, then closeness
                float score = (_alignmentWeight * dotProduct) + (_distanceWeight * (1f - normalizedDistance));

                if (score > bestScore)
                {
                    bestScore = score;
                    bestButton = buttonScript;
                }
            }

            // Optional: threshold to avoid accidental jumps when nothing is sufficiently aligned
            float minimumScoreThreshold = 0.1f;
            if (bestScore < minimumScoreThreshold)
            {
                return null;
            }

            return bestButton;
        }

        protected void ChooseInDirection(Vector2 direction, List<UIButtonScript> availableButtonScripts = null)
        {
            UIButtonScript closestCell = GetClosestCellByDirection(direction, availableButtonScripts);

            if (closestCell != null)
            {
                SetChosenElementNumber(_uiButtonScripts.IndexOf(closestCell));
            }
        }

        protected virtual void UpdateKeyboardChoosing()
        {
            if (ControlsFreezeType != ControlsFreezeType.None)
            {
                return;
            }

            if (_smallMenuType == UISmallMenuType.Tiled)
            {
                List<UIButtonScript> availableCellScripts = _uiButtonScripts.Where(i => i.ButtonPresenterState != ButtonPresenterState.Disabled).ToList();

                if (MoveLeft())
                {
                    ChooseInDirection(Vector2.left, availableCellScripts);
                }
                else if (MoveRight())
                {
                    ChooseInDirection(Vector2.right, availableCellScripts);
                }
                else if (MoveUp())
                {
                    ChooseInDirection(Vector2.up, availableCellScripts);
                }
                else if (MoveDown())
                {
                    ChooseInDirection(Vector2.down, availableCellScripts);
                }
            }
            else
            {
                if (MoveDown())
                {
                    ChooseDown();
                }
                else if (MoveUp())
                {
                    ChooseUp();
                }
            }

            if (ControlsScript.UIControls.BindWithName("Enter").Down ||
                ControlsScript.UIControls.BindWithName("Enter 2").Down)
            {
                ControlsScript.UIControls.BindWithName("Enter").ResetValue();
                ControlsScript.UIControls.BindWithName("Enter 2").ResetValue();

                if (_chosenElementNumber < _uiButtonScripts.Count)
                {
                    Action(_uiButtonScripts[_chosenElementNumber].ButtonName);
                }

                Action(_chosenElementNumber);
                Action(_uiButtonScripts[_chosenElementNumber]);
            }
        }

        protected void ChooseUp()
        {
            int currentNumber = _chosenElementNumber;

            while (true)
            {
                currentNumber -= 1;

                if (currentNumber < 0)
                {
                    break;
                }

                if (_uiButtonScripts[currentNumber].ButtonPresenterState != ButtonPresenterState.Disabled)
                {
                    SetChosenElementNumber(currentNumber);
                    break;
                }
            }
        }

        protected void ChooseDown()
        {
            int currentNumber = _chosenElementNumber;

            while (true)
            {
                currentNumber += 1;

                if (currentNumber >= _uiButtonScripts.Count)
                {
                    break;
                }

                if (_uiButtonScripts[currentNumber].ButtonPresenterState != ButtonPresenterState.Disabled)
                {
                    SetChosenElementNumber(currentNumber);
                    break;
                }
            }
        }

        protected virtual void UpdateMouseChoosing()
        {
            if (ControlsFreezeType == ControlsFreezeType.All)
            {
                return;
            }

            for (int i = 0; i < _uiButtonScripts.Count; i++)
            {
                if (i < _uiButtonScripts.Count)
                {
                    if (_uiButtonScripts[i].ButtonPresenterState == ButtonPresenterState.Disabled) // TODO: Do I need to make this optional?
                    {
                        continue;
                    }

                    if (_uiButtonScripts[i].IsMousePositionInside())
                    {
                        if (ControlsScript.MouseMovement() != new Vector2())
                        {
                            SetChosenElementNumber(i);
                        }

                        if (ControlsScript.UIControls.BindWithName("Mouse Left").Down)
                        {
                            CollapseAllChildren();
                            Action(_uiButtonScripts[_chosenElementNumber].ButtonName);
                            Action(_chosenElementNumber);
                            Action(_uiButtonScripts[_chosenElementNumber]);
                        }
                    }
                }
            }
        }

        public virtual void ForceUpdate()
        {
            Context();
            UpdateStates();
        }

        protected override void Update()
        {
            base.Update();

            Context();
            UpdateStates();
            UpdateMouseChoosing();

            if (ControlsFreezeType != ControlsFreezeType.None)
            {
                return;
            }

            UpdateKeyboardChoosing();

            if ((ControlsScript.UIControls.BindWithName("Cancel").Down) ||
                (ControlsScript.UIControls.BindWithName("Pause Menu").Down))
            {
                Quit();
            }
        }
    }
}
