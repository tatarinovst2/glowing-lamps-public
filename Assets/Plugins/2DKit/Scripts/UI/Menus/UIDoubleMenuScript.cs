using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Controls;
using Kit.Settings;
using System;

namespace Kit.UI
{
    public class UIDoubleMenuScript : UIButtonPresenterListScript, IPageable
    {
        [SerializeField]
        private List<UIButtonScript> _valueButtons = new();
        protected List<UIButtonScript> ValueButtons => _valueButtons;

        [SerializeField]
        private List<ScriptableObject> _settingObjects = new();
        protected List<ISetting> _settingsToShow = new();

        public int PageCount => Mathf.FloorToInt(_settingsToShow.Count / _valueButtons.Count) + 1;
        public int CurrentPage => Mathf.FloorToInt(ChosenElementNumber / _valueButtons.Count);

        public void PageUp()
        {
            if (CurrentPage < PageCount - 1)
            {
                SetChosenElementNumber((CurrentPage + 1) * UIButtonScripts.Count);
            }
        }

        public void PageDown()
        {
            if (CurrentPage > 0)
            {
                SetChosenElementNumber((CurrentPage - 1) * UIButtonScripts.Count);
            }
        }

        protected virtual void Awake()
        {
            foreach (ScriptableObject settingObject in _settingObjects)
            {
                if (settingObject is not ISetting)
                {
                    Debug.LogError("Setting " + settingObject.name + " does not implement ISetting");
                    continue;
                }

                _settingsToShow.Add((ISetting)settingObject);
            }
        }

        protected override void Context()
        {
            for (int i = CurrentPage * _valueButtons.Count;
                 i < CurrentPage * _valueButtons.Count + ReturnSettingsPerCurrentList(); i++)
            {
                if (UIButtonScripts[i - CurrentPage * _valueButtons.Count] is not UITextButtonScript)
                {
                    Debug.LogError($"{UIButtonScripts[i - CurrentPage * _valueButtons.Count].gameObject.name} is not UITextButtonScript.");
                    continue;
                }

                UITextButtonScript uiTextButtonScript =
                    (UITextButtonScript)UIButtonScripts[i - CurrentPage * _valueButtons.Count];
                
                uiTextButtonScript.UITextPresenterScript.SetTextData(_settingsToShow[i].NameTextData);
                
                if (_valueButtons[i - CurrentPage * _valueButtons.Count] is not UITextButtonScript)
                {
                    Debug.LogError($"{_valueButtons[i - CurrentPage * _valueButtons.Count].gameObject.name} is not UITextButtonScript.");
                    continue;
                }
                
                UITextButtonScript uiValueButtonScript =
                    (UITextButtonScript)_valueButtons[i - CurrentPage * _valueButtons.Count];
                
                uiValueButtonScript.UITextPresenterScript.SetTextData(_settingsToShow[i].CurrentValueTextData());
            }
        }

        protected override void UpdateStates()
        {
            // Clear

            for (int i = 0; i < _valueButtons.Count; i++)
            {
                _valueButtons[i].SetState(ButtonPresenterState.Disabled);
            }

            for (int i = 0; i < UIButtonScripts.Count; i++)
            {
                UIButtonScripts[i].SetState(ButtonPresenterState.Disabled);
            }

            // Set state

            for (int i = 0; i < _valueButtons.Count; i++)
            {
                if (_valueButtons[i].isActiveAndEnabled == false)
                {
                    continue;
                }

                if (i < ReturnSettingsPerCurrentList())
                {
                    if (ChosenElementNumber - (CurrentPage * _valueButtons.Count) == i)
                    {
                        _valueButtons[i].SetState(ButtonPresenterState.PrimaryChosen);
                    }
                    else
                    {
                        _valueButtons[i].SetState(ButtonPresenterState.Primary);
                    }
                }
            }

            for (int i = 0; i < UIButtonScripts.Count; i++)
            {
                if (UIButtonScripts[i].isActiveAndEnabled == false)
                {
                    continue;
                }

                if (i < ReturnSettingsPerCurrentList())
                {
                    if (ChosenElementNumber - (CurrentPage * _valueButtons.Count) == i)
                    {
                        UIButtonScripts[i].SetState(ButtonPresenterState.PrimaryChosen);
                    }
                    else
                    {
                        UIButtonScripts[i].SetState(ButtonPresenterState.Primary);
                    }
                }
            }
        }

        protected override void UpdateKeyboardChoosing()
        {
            if (ControlsFreezeType != ControlsFreezeType.None)
            {
                return;
            }

            if (MoveDown())
            {
                if (ChosenElementNumber < _settingsToShow.Count - 1)
                {
                    SetChosenElementNumber(ChosenElementNumber + 1);
                }
            }
            else if (MoveUp())
            {
                if (ChosenElementNumber > 0)
                {
                    SetChosenElementNumber(ChosenElementNumber - 1);
                }
            }

            if (ControlsScript.UIControls.BindWithName("Enter").Down ||
                ControlsScript.UIControls.BindWithName("Enter 2").Down)
            {
                Action(UIButtonScripts[ChosenElementNumber - CurrentPage * UIButtonScripts.Count].ButtonName);
                Action(ChosenElementNumber);
                Action(UIButtonScripts[ChosenElementNumber - CurrentPage * UIButtonScripts.Count]);
            }
        }

        protected override void UpdateMouseChoosing()
        {
            if (ControlsFreezeType == ControlsFreezeType.All)
            {
                return;
            }

            for (int i = 0; i < UIButtonScripts.Count; i++)
            {
                if (i < UIButtonScripts.Count && i + CurrentPage * UIButtonScripts.Count < _settingsToShow.Count)
                {
                    if (UIButtonScripts[i].IsMousePositionInside())
                    {
                        if (ControlsScript.MouseMovement() != new Vector2())
                        {
                            SetChosenElementNumber(i + CurrentPage * UIButtonScripts.Count);
                        }

                        if (ControlsScript.UIControls.BindWithName("Mouse Left").Down)
                        {
                            CollapseAllChildren();
                            Action(UIButtonScripts[ChosenElementNumber - CurrentPage * UIButtonScripts.Count]
                                .ButtonName);
                            Action(ChosenElementNumber);
                            Action(UIButtonScripts[ChosenElementNumber - CurrentPage * UIButtonScripts.Count]);
                        }
                    }
                }
            }

            for (int i = 0; i < _valueButtons.Count; i++)
            {
                if (i < _valueButtons.Count && i + CurrentPage * _valueButtons.Count < _settingsToShow.Count)
                {
                    if (_valueButtons[i].IsMousePositionInside())
                    {
                        if (ControlsScript.MouseMovement() != new Vector2())
                        {
                            SetChosenElementNumber(i + CurrentPage * UIButtonScripts.Count);
                        }

                        if (ControlsScript.UIControls.BindWithName("Mouse Left").Down)
                        {
                            CollapseAllChildren();
                            Action(UIButtonScripts[ChosenElementNumber - CurrentPage * UIButtonScripts.Count]
                                .ButtonName);
                            Action(ChosenElementNumber);
                            Action(UIButtonScripts[ChosenElementNumber - CurrentPage * UIButtonScripts.Count]);
                        }
                    }
                }
            }
        }

        protected int ReturnSettingsPerCurrentList()
        {
            if (CurrentPage < PageCount - 1 && _settingsToShow.Count > _valueButtons.Count)
            {
                return _valueButtons.Count;
            }
            else
            {
                return _settingsToShow.Count % _valueButtons.Count;
            }
        }
    }
}
