using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Kit.UI
{
    public class HelperOldTextScript : OldTextPresenterScript
    {
        [Header("Main variables")]
        private HelperMode _helperMode = HelperMode.Hidden;

        public void UpdateConfigure(HelperMode helperMode)
        {
            _helperMode = helperMode;
        }

        protected override void Update()
        {
            base.Update();

            _textMesh.text = _text;
            UpdateRenderersOpacity();
            SetLeftAndRightSidesPositions();

            if (_helperMode == HelperMode.Hidden)
            {
                TryRemoveOpacity();
            }
            else
            {
                TryAddOpacity();
            }
        }
    }
}