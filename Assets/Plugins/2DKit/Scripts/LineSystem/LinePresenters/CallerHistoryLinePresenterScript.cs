using System.Collections.Generic;
using Kit.Camera;
using Kit.Lines;
using Kit.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Kit.Dialogue
{
    public class CallerHistoryLinePresenterScript : HistoryLinePresenterScript
    {
        [SerializeField]
        private Image _callerImage;
        private UITransparencyScript _callerImageTransparencyScript;
        [SerializeField]
        private UITextPresenterScript _callerNamePresenterScript;

        protected override void Awake()
        {
            base.Awake();

            _callerImageTransparencyScript = _callerImage.GetComponent<UITransparencyScript>();
        }

        public override void Configure(List<Line> lines, TalkingScript talkingScript)
        {
            if (lines.Count == 0)
            {
                Debug.Log("Lines list is empty!");
                return;
            }

            base.Configure(lines, talkingScript);

            _callerImageTransparencyScript.IsShowed = true;
            _callerNamePresenterScript.UITransparencyScript.IsShowed = true;

            CallerData callerData = CallSystem.Instance.CallerDataForLine(lines[0]);

            if (callerData is null)
            {
                return;
            }

            if (callerData.PhotoSprite != null)
            {
                _callerImage.sprite = callerData.PhotoSprite;
            }
            else
            {
                _callerImage.sprite = Resources.Load<Sprite>("Calls/DefaultPhoto");
            }

            _callerNamePresenterScript.SetTextData(callerData.NameData);

            _callerNamePresenterScript.Border.color = new Color(BorderColor.r, BorderColor.b, BorderColor.g);
        }

        protected override void UpdatePosition()
        {
            gameObject.transform.localPosition =
                (Vector2)(CameraScript.Main.Camera.WorldToScreenPoint(CallerNpcScript.Instance.transform.position) -
                          UICanvasScript.Canvas.transform.position) / UICanvasScript.Canvas.scaleFactor +
                new Vector2(-610f, -95f);
            UpdatePointerPosition(false, false);
        }

        protected override void UpdatePointerPosition(bool movedHorizontally, bool movedVertically)
        {
            PointerRenderer.transform.localPosition = new Vector2(GetBackgroundWidth() * 0.5f, 35f);
            PointerRenderer.transform.localEulerAngles = new Vector3(0f, 0f, 90f);
        }

        protected override void TryIncreaseAlpha()
        {
            _callerImageTransparencyScript.IsShowed = true;
            _callerNamePresenterScript.UITransparencyScript.IsShowed = true;

            base.TryIncreaseAlpha();
        }

        protected override void TryDecreaseAlpha()
        {
            _callerImageTransparencyScript.IsShowed = false;
            _callerNamePresenterScript.UITransparencyScript.IsShowed = false;

            base.TryDecreaseAlpha();
        }

        protected override void TryDestruction()
        {
            _callerImageTransparencyScript.IsShowed = false;
            _callerNamePresenterScript.UITransparencyScript.IsShowed = false;

            base.TryDestruction();
        }
    }
}