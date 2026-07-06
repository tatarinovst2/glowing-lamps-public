using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using Kit.Controls;
using UnityEngine.Serialization;

namespace Kit.UI
{
    [RequireComponent(typeof(Canvas))]
    public class UIScript : MonoBehaviour
    {
        private static UIScript _instance;
        public static UIScript Instance => _instance;
        private static Canvas _canvas;
        public static Canvas Canvas => _canvas;

        public UIModeScript CurrentUIModeScript => _currentUIModeScripts.Count > 0 ? _currentUIModeScripts[^1] : null;

        private List<UIModeScript> _currentUIModeScripts = new();
        public List<UIModeScript> CurrentUIModeScripts => _currentUIModeScripts;

        [SerializeField]
        private UIModeScript[] _uiModeScripts = Array.Empty<UIModeScript>();

        [FormerlySerializedAs("_blurScript")]
        [SerializeField]
        private UIBlurScript _uiBlurScript;

        [SerializeField]
        private Sprite _customCursorSprite;

        public delegate void OnCurrentModesChangedDelegate();
        public static event OnCurrentModesChangedDelegate OnCurrentModesChangedEvent;

        private void Awake()
        {
            _instance = this;
            _canvas = GetComponent<Canvas>();

            if (_customCursorSprite)
            {
                Cursor.SetCursor(_customCursorSprite.texture, Vector2.zero, CursorMode.Auto);
            }
        }

        private void OnDestroy()
        {
            _instance = null;
            _canvas = null;
        }

        public void ActivateUIMode(string uiModeName)
        {
            foreach (UIModeScript uiModeScript in _uiModeScripts)
            {
                if (uiModeScript.ModeName == uiModeName)
                {
                    ActivateUIMode(uiModeScript);
                    return;
                }
            }
            
            Debug.LogError($"Trying to activate UIModeScript {uiModeName} that is not in the list");
        }

        public void ActivateUIMode(UIModeScript uiModeScript)
        {
            if (uiModeScript == null)
            {
                Debug.LogError("Trying to activate null UIModeScript");
                return;
            }

            if (CurrentUIModeScript == uiModeScript)
            {
                Debug.LogWarning("Trying to activate current UIModeScript. Ignoring.");
                return;
            }

            if (CurrentUIModeScript && CurrentUIModeScript.IsCachable == false && uiModeScript.SuperMode == false)
            {
                Debug.LogWarning("CurrentMode is uncachable, so can't activate this mode: " + uiModeScript.ModeName);
                return;
            }

            if (_currentUIModeScripts.Count > 0)
            {
                _currentUIModeScripts[^1].OnCache();
            }

            if (_currentUIModeScripts.Contains(uiModeScript))
            {
                uiModeScript.OnUseCached();
                _currentUIModeScripts.Remove(uiModeScript);
            }
            else
            {
                uiModeScript.OnActivate();
            }

            _currentUIModeScripts.Add(uiModeScript);

            OnCurrentModesChanged();
        }

        public void ActivateUIMode<T>() where T : UIModeScript
        {
            foreach (UIModeScript uiModeScript in _uiModeScripts)
            {
                if (uiModeScript is T)
                {
                    ActivateUIMode(uiModeScript);
                    return;
                }
            }

            Debug.LogError($"Trying to activate UIModeScript of type {typeof(T).Name} that is not in the list");
        }

        public void DeactivateUIMode(string uiModeName)
        {
            foreach (UIModeScript uiModeScript in _uiModeScripts)
            {
                if (uiModeScript.ModeName == uiModeName)
                {
                    DeactivateUIMode(uiModeScript);
                    return;
                }
            }

            Debug.LogError($"Trying to deactivate UIModeScript {uiModeName} that is not in the list");
        }

        public void DeactivateUIMode(UIModeScript uiModeScript)
        {
            if (uiModeScript == null)
            {
                Debug.LogError("Trying to deactivate null UIModeScript");
                return;
            }

            if (_currentUIModeScripts.Contains(uiModeScript) == false)
            {
                Debug.LogError($"Trying to deactivate UIModeScript {uiModeScript.name} that is not in the list");
                return;
            }

            uiModeScript.OnDeactivate();
            _currentUIModeScripts.Remove(uiModeScript);

            if (_currentUIModeScripts.Count > 0)
            {
                _currentUIModeScripts[^1].OnUseCached();
            }

            OnCurrentModesChanged();
        }

        public void DeactivateUIMode<T>() where T : UIModeScript
        {
            foreach (UIModeScript uiModeScript in _uiModeScripts)
            {
                if (uiModeScript is T)
                {
                    DeactivateUIMode(uiModeScript);
                    return;
                }
            }

            Debug.LogError($"Trying to deactivate UIModeScript of type {typeof(T).Name} that is not in the list");
        }

        private void OnCurrentModesChanged()
        {
            OnCurrentModesChangedEvent?.Invoke();
            UpdateBlur();
        }

        public T GetModeScript<T>() where T : UIModeScript
        {
            foreach (UIModeScript uiModeScript in _uiModeScripts)
            {
                if (uiModeScript is T)
                {
                    return (T)uiModeScript;
                }
            }

            return null;
        }

        private void UpdateBlur()
        {
            if (_currentUIModeScripts.Count == 0)
            {
                _uiBlurScript.SetActive(false);
                return;
            }

            _uiBlurScript.SetActive(CurrentUIModeScript.UseDefaultBlur);
        }

        public void ResetUIModes()
        {
            for (int i = _currentUIModeScripts.Count - 1; i >= 0; i--)
            {
                try
                {
                    UIModeScript uiModeScript = _currentUIModeScripts[i];
                    uiModeScript.OnDeactivate();
                    _currentUIModeScripts.Remove(uiModeScript);
                }
                catch (System.Exception e)
                {
                    Debug.Log($"Ignoring error when resetting UIModeScript {_currentUIModeScripts[i].name}: {e}");
                }
            }

            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Transform child = transform.GetChild(i);

                if (child.name.Contains("(Clone)"))
                {
                    try
                    {
                        child.GetComponent<UIWindow>().Quit();
                    }
                    catch (System.Exception e)
                    {
                        Debug.Log($"Ignoring error when resetting UIWindow {child.name}: {e}");
                    }
                }
            }

            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Transform child = transform.GetChild(i);

                if (child.name.Contains("(Clone)"))
                {
                    try
                    {
                        Destroy(child.gameObject);
                    }
                    catch (System.Exception e)
                    {
                        Debug.Log($"Ignoring error when destroying {child.name}: {e}");
                    }
                }
            }
        }
    }
}
