using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Kit.Controls;
using Kit.Localization;
using UnityEngine.Serialization;
using Kit.UI;
using Kit.Documents;

namespace Kit.UI
{
    public class UIReaderScript : UIWindow, IPageable
    {
        public UITextPresenterScript titleScript;
        public UITextPresenterScript bodyScript;
        [SerializeField]
        private UIImagePresenterScript _illustrationScript;
        [SerializeField]
        private UITextPresenterScript _closeHelperTextScript;
        [SerializeField]
        private UITextPresenterScript _closeLabelTextScript;

        [SerializeField]
        private float _initialBodyWidth;

        private TextData _textData = new();
        private Dictionary<int, Sprite> _illustrations = new();

        public delegate void OnReaderQuit();
        public static OnReaderQuit OnReaderQuitEvent;

        [SerializeField]
        private AudioSource _audioSource;
        [SerializeField]
        private bool _playPageFlipOnEnable = true;
        [SerializeField]
        private AudioClip[] _pageFlipSounds;

        private int _currentPage;
        public int CurrentPage => _currentPage;

        public void PageUp()
        {
            if (_currentPage < _textData.PagesCountFor() - 1)
            {
                _currentPage += 1;
            }

            if (_audioSource && _pageFlipSounds.Length > 0)
            {
                _audioSource.PlayOneShot(_pageFlipSounds[UnityEngine.Random.Range(0, _pageFlipSounds.Length)]);
            }

            Context();
        }

        public void PageDown()
        {
            if (_currentPage > 0)
            {
                _currentPage -= 1;
            }

            if (_audioSource && _pageFlipSounds.Length > 0)
            {
                _audioSource.PlayOneShot(_pageFlipSounds[UnityEngine.Random.Range(0, _pageFlipSounds.Length)]);
            }

            Context();
        }

        protected void SetCurrentPage(int currentPage)
        {
            _currentPage = currentPage;
        }

        public int PageCount => _textData.PagesCountFor();

        // private void OnEnable()
        // {
        //     if (_playPageFlipOnEnable && _audioSource && _pageFlipSounds.Length > 0)
        //     {
        //         _audioSource.PlayOneShot(_pageFlipSounds[UnityEngine.Random.Range(0, _pageFlipSounds.Length)]);
        //     }
        // }

        public void SetDocument(Document document)
        {
            _illustrations.Clear();

            foreach (Illustration illustration in document.Illustrations)
            {
                _illustrations.Add(illustration.Page, illustration.Sprite);
            }

            SetTextDatas(document.LabelTextData, document.TextData);
        }

        public void SetTextDatas(TextData titleTextData, TextData bodyTextData, bool clearIllustrations = false)
        {
            if (clearIllustrations)
            {
                _illustrations.Clear();
            }

            _textData = bodyTextData;
            titleScript.SetTextData(titleTextData);

            Context();
        }

        public virtual void SetActive(bool isActive)
        {
            if (isActive)
            {
                gameObject.SetActive(true);
            }

            if (bodyScript)
            {
                if (bodyScript.UITransparencyScript.Opacity == 0f && isActive == false)
                {
                    gameObject.SetActive(false);
                }
            }

            gameObject.SetActive(isActive);
            titleScript.UITransparencyScript.IsShowed = isActive;
            bodyScript.UITransparencyScript.IsShowed = isActive;
            _closeHelperTextScript.UITransparencyScript.IsShowed = isActive;
            _closeLabelTextScript.UITransparencyScript.IsShowed = isActive;
        }

        protected virtual void Context()
        {
            bodyScript.SetTextData(_textData.ExtractPageForCurrentLanguage(_currentPage));
            
            if (_illustrations.TryGetValue(_currentPage, out var illustration))
            {
                _illustrationScript.SetSprite(illustration);
            }
            else
            {
                _illustrationScript.SetSprite(null);
            }
            
            _illustrationScript.gameObject.SetActive(illustration != null);
            
            bodyScript.gameObject.SetActive(true);

            if (illustration != null)
            {
                bool empty = true;

                foreach (string languageCode in LocalizationSystem.Instance.GetLanguageCodes())
                {
                    if (String.IsNullOrEmpty(bodyScript.TextData.StringFor(languageCode)) == false)
                    {
                        empty = false;
                    }
                }

                if (empty)
                {
                    bodyScript.gameObject.SetActive(false);
                    return;
                }
                
                float illustrationWidth = _illustrationScript.GetWidth();
                
                bodyScript.SetNarrowness(_initialBodyWidth - illustrationWidth);
            }
            else
            {
                bodyScript.SetNarrowness(_initialBodyWidth);
            }
        }

        protected virtual void UpdateKeyboardChoosing()
        {
            if (_textData == null)
            {
                return;
            }

            if (MoveDown())
            {
                PageUp();
            }
            else if (MoveUp())
            {
                PageDown();
            }
        }

        public override void Quit()
        {
            _currentPage = 0;
            OnReaderQuitEvent?.Invoke();
        }

        protected override void Update()
        {
            base.Update();

            UpdateKeyboardChoosing();

            if (ControlsScript.UIControls.BindWithName("Cancel").Down || 
                ControlsScript.UIControls.BindWithName("Pause Menu").Down)
            {
                Quit();
            }
        }
    }
}
