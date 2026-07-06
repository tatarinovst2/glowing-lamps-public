using System;
using UnityEngine;

namespace Kit.UI
{
    public class UITutorialPresenterScript : UITextPresenterScript // TODO: Deprecated. Look into!
    {
        private Tutorial _tutorial;

        private UIGifPlayerScript _gifPlayerScript;

        protected override void Start()
        {
            if (Image is not null)
            {
                _gifPlayerScript = Image.GetComponent<UIGifPlayerScript>();
            }
            else
            {
                Debug.Log($"{_tutorial.Name} has no image attached!");
            }

            if (_gifPlayerScript is null)
            {
                Debug.Log($"{_tutorial.Name} has no gif player script attached to the image!");
            }

            UpdateInfo();

            base.Start();
        }

        public void SetTutorial(Tutorial tutorial)
        {
            _tutorial = tutorial;
        }

        private void UpdateInfo()
        {
            // _textData = _tutorial.TextData;

            if (_gifPlayerScript is not null)
            {
                _gifPlayerScript.Configure(_tutorial.ImagesDirectoryPath);
            }
        }
    }
}