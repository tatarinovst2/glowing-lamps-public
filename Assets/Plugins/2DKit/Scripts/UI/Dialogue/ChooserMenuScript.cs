using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Kit.Dialogue;
using Kit.Messages;
using UnityEngine.Serialization;

namespace Kit.UI
{
    public class ChooserMenuScript : UIButtonPresenterListScript
    {
        private static ChooserMenuScript _current;
        public static ChooserMenuScript Current => _current;

        private List<PlayerResponse> _playerResponses = new();
        public List<PlayerResponse> PlayerResponses => _playerResponses;

        [SerializeField]
        private GameObject _buttonPrefab;

        [SerializeField]
        private UIStack _stackScript;

        [FormerlySerializedAs("arrowImage")]
        [SerializeField]
        private Image _arrowImage;

        public delegate void OnChooserStarted();
        public static event OnChooserStarted OnChooserStartedEvent;

        public delegate void OnChooserQuited();
        public static event OnChooserQuited OnChooserQuitedEvent;

        [SerializeField]
        private Color _chosenArrowColor;
        [SerializeField]
        private Color _grayChosenArrowColor;

        [SerializeField]
        private float _shiftToLeftByMaxButtonLengthMultiplier = 0.2f;
        [SerializeField]
        private float _allowedLengthToStayCentered = 200f;
        private float _originalStackPositionX;

        protected override void Start()
        {
            _originalStackPositionX = _stackScript.transform.position.x;

            base.Start();

            GenerateButtonPresenters();
            UpdateStates();
            UpdateArrow();

            OnChooserStartedEvent?.Invoke();
        }

        protected virtual List<PlayerResponse> FilterPlayerResponses(List<PlayerResponse> playerResponses)
        {
            List<PlayerResponse> filteredPlayerResponses = new List<PlayerResponse>();

            foreach (PlayerResponse playerResponse in playerResponses)
            {
                if (playerResponse.IsHidden == false)
                {
                    filteredPlayerResponses.Add(playerResponse);
                }
            }

            return filteredPlayerResponses;
        }

        private void GenerateButtonPresenters()
        {
            List<PlayerResponse> activePlayerResponses = FilterPlayerResponses(_playerResponses);

            foreach (PlayerResponse playerResponse in activePlayerResponses)
            {
                GameObject button = Instantiate(_buttonPrefab, _stackScript.transform);
                UITextButtonScript uiTextButtonScript = button.GetComponent<UITextButtonScript>();
                uiTextButtonScript.UITextPresenterScript.SetTextData(playerResponse.TextData);
                UIButtonScripts.Add(uiTextButtonScript);
                _stackScript.AddStackable(uiTextButtonScript.gameObject);
            }

            _playerResponses = activePlayerResponses;

            // Shift stack to left by max button length * multiplier

            float maxButtonLength = 0f;

            foreach (UIButtonScript buttonPresenter in UIButtonScripts)
            {
                UITextButtonScript uiTextButtonScript = buttonPresenter as UITextButtonScript;

                if (uiTextButtonScript != null)
                {
                    float buttonLength = uiTextButtonScript.UITextPresenterScript.GetWidth();

                    if (buttonLength > maxButtonLength)
                    {
                        maxButtonLength = buttonLength;
                    }
                }
            }

            Vector3 stackPosition = _stackScript.transform.position;

            _stackScript.transform.position = new Vector3(_originalStackPositionX - Mathf.Max((maxButtonLength - _allowedLengthToStayCentered) * _shiftToLeftByMaxButtonLengthMultiplier, 0f),
                stackPosition.y, stackPosition.z);
        }

        public void Configure(Chooser chooser)
        {
            _playerResponses = chooser.PlayerResponses;
        }

        private void Awake()
        {
            if (_current is not null)
            {
                Debug.LogError("There is already a ChooserMenuScript in the scene!");
            }

            _current = this;
        }

        private void OnDestroy()
        {
            if (_current == this)
            {
                _current = null;
            }
        }

        protected override void Action(int buttonNumber)
        {
            base.Action(buttonNumber);

            if (_playerResponses[buttonNumber].IsLockedByItems())
            {
                MessageSystem.Instance.ShowMessage(_playerResponses[buttonNumber].GetLockReason());
                return;
            }

            DialogueSystem.Instance.ChoosePlayerResponse(_playerResponses[buttonNumber]);
            Quit();
        }

        public override void Quit()
        {
            base.Quit();

            OnChooserQuitedEvent?.Invoke();

            // Destroy(gameObject); // In theory there should be smth like UITransperancyScript destroying this, but its ok
        }

        protected override void UpdateStates()
        {
            // Clear

            for (int i = 0; i < UIButtonScripts.Count; i++)
            {
                UIButtonScripts[i].SetState(ButtonPresenterState.Disabled);
            }

            // Set state

            for (int i = 0; i < UIButtonScripts.Count; i++)
            {
                if (ChosenElementNumber == i)
                {
                    if (_playerResponses[i].IsLockedByItems())
                    {
                        UIButtonScripts[i].SetState(ButtonPresenterState.TertiaryChosen);
                    }
                    else if (_playerResponses[i].HasBeenUsed == false)
                    {
                        UIButtonScripts[i].SetState(ButtonPresenterState.PrimaryChosen);
                    }
                    else
                    {
                        UIButtonScripts[i].SetState(ButtonPresenterState.SecondaryChosen);
                    }
                }
                else
                {
                    if (_playerResponses[i].IsLockedByItems())
                    {
                        UIButtonScripts[i].SetState(ButtonPresenterState.Tertiary);
                    }
                    else if (_playerResponses[i].HasBeenUsed == false)
                    {
                        UIButtonScripts[i].SetState(ButtonPresenterState.Primary);
                    }
                    else
                    {
                        UIButtonScripts[i].SetState(ButtonPresenterState.Secondary);
                    }
                }
            }
        }

        private void UpdateArrow()
        {
            foreach (UIButtonScript buttonPresenter in UIButtonScripts)
            {
                Vector3 buttonPresenterPosition = buttonPresenter.transform.position;

                if (buttonPresenter.ButtonPresenterState == ButtonPresenterState.PrimaryChosen)
                {
                    _arrowImage.transform.position = new Vector3(_stackScript.transform.position.x - 40f,
                        buttonPresenterPosition.y, buttonPresenterPosition.z);
                    _arrowImage.color = _chosenArrowColor;
                }
                else if (buttonPresenter.ButtonPresenterState == ButtonPresenterState.SecondaryChosen)
                {
                    _arrowImage.transform.position = new Vector3(_stackScript.transform.position.x - 40f,
                        buttonPresenterPosition.y, buttonPresenterPosition.z);
                    _arrowImage.color = _grayChosenArrowColor;
                }
                else if (buttonPresenter.ButtonPresenterState == ButtonPresenterState.TertiaryChosen)
                {
                    _arrowImage.transform.position = new Vector3(_stackScript.transform.position.x - 40f,
                        buttonPresenterPosition.y, buttonPresenterPosition.z);
                    _arrowImage.color = _grayChosenArrowColor;
                }
            }
        }

        protected override void Update()
        {
            UpdateBaseChoosing();

            //

            UpdateStates();
            UpdateKeyboardChoosing();
            UpdateMouseChoosing();

            UpdateArrow();
        }
    }
}