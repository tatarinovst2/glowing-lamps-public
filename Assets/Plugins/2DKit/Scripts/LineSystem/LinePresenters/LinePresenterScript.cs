using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Kit.Camera;
using Kit.UI;
using UnityEngine.Serialization;

namespace Kit.Lines
{
    public enum Colors
    {
        Orange,
        Yellow,
        Red,
        Blue,
        Gray
    }

    [DefaultExecutionOrder(225)]
    public class LinePresenterScript : StaticLinePresenterScript
    {
        public static readonly List<LinePresenterScript> CurrentLinePresenterScripts = new();

        [Header("Links")]
        [SerializeField]
        private GameObject _switchObject;

        [SerializeField]
        private Image _textureRenderer;
        protected Image TextureRenderer => _textureRenderer;
        [SerializeField]
        private Image _borderRenderer;
        protected Image BorderRenderer => _borderRenderer;
        [SerializeField]
        private Image _pointerRenderer;
        protected Image PointerRenderer => _pointerRenderer;

        [SerializeField]
        private Vector2 _offset;
        private Vector2 _extraOffset;

        [SerializeField]
        private bool _hideIfTalkerIsNotSeen = true;
        [SerializeField]
        private float _distanceOutsideCameraAllowed = 2f;

        [Header("Debug")]
        private Color _borderColor;
        protected Color BorderColor => _borderColor;

        protected void SetBorderColor(Color color)
        {
            _borderColor = color;
        }

        private float _lineHeight = 0.3f;

        private float _defaultBackgroundAlpha;

        private bool _isHidden = false;

        public void SetHidden(bool isHidden)
        {
            _isHidden = isHidden;

            CheckIfShowed();
        }

        public virtual void Configure(Line line, Colors colors)
        {
            switch (colors)
            {
                case Colors.Orange:
                    SetBorderColor(new Color(0.69f, 0.2f, 0.2f));
                    break;
                case Colors.Blue:
                    SetBorderColor(new Color(0.35f, 0.38f, 0.5f));
                    break;
                case Colors.Red:
                    SetBorderColor(new Color(0.9f, 0.06f, 0.06f));
                    break;
                case Colors.Yellow:
                    SetBorderColor(new Color(0.9f, 0.9f, 0.2f));
                    break;
                case Colors.Gray:
                    SetBorderColor(new Color(0.5f, 0.5f, 0.5f));
                    break;
            }

            int charactersShownPerSecond = AppearingTextScript.DefaultCharactersShownPerSecond;

            if (colors == Colors.Red)
            {
                charactersShownPerSecond = 45;
            }
            // else if (LinesInText(AppearingTextScript.CurrentText) == 1)
            // {
            //     charactersShownPerSecond = 30;
            // }
            
            Configure(line, charactersShownPerSecond);
        }

        protected virtual void Awake()
        {
            _defaultBackgroundAlpha = _textureRenderer.color.a;
        }

        protected override void Start()
        {
            base.Start();

            if (_switchObject.activeSelf == false)
            {
                _switchObject.SetActive(true);
            }

            _borderRenderer.color = new Color(_borderColor.r, _borderColor.g, _borderColor.b, Alpha);
            _pointerRenderer.color = new Color(_borderColor.r, _borderColor.g, _borderColor.b, Alpha);

            UpdateBackgroundSize();
            UpdatePosition();
        }

        public void SetExtraOffset(Vector2 extraOffset)
        {
            _extraOffset = extraOffset;
        }

        private void OnEnable()
        {
            CurrentLinePresenterScripts.Add(this);
        }

        protected virtual void OnDisable()
        {
            CurrentLinePresenterScripts.Remove(this);
        }

        protected virtual void UpdatePosition()
        {
            float basicYShift = 120f;
            float pivotBaseY = 60f;

            // TODO: Use a delegate // Set extra offset // Better idea: Stack?
            // if (_lineToShow.Talkable.HelperMode != HelperMode.Hidden) 
            // {
            //     basicYShift += 100f;
            // }

            //

            bool movedHorizontally = false;
            bool movedVertically = false;

            //

            float canvasHeight = UICanvasScript.Canvas.GetComponent<RectTransform>().sizeDelta.y;

            float yMax = canvasHeight * 0.5f;
            float yMin = -canvasHeight * 0.5f;
            float xMax = canvasHeight * CameraScript.Main.Camera.aspect * 0.5f; // TODO: Refactor for multiple cameras
            float xMin = -canvasHeight * CameraScript.Main.Camera.aspect * 0.5f;

            Vector2 resultPosition =
                (Vector2)(CameraScript.Main.Camera.WorldToScreenPoint(TalkingScript.Position()) -
                          UICanvasScript.Canvas.transform.position) / UICanvasScript.Canvas.scaleFactor +
                new Vector2(0f, basicYShift); // + new Vector2(0f, basicYShift + GetBackgroundHeight() * 0.5f);

            if (resultPosition.y > yMax - GetBackgroundHeight() - pivotBaseY)
            {
                resultPosition = new Vector2(resultPosition.x, yMax - GetBackgroundHeight() - pivotBaseY);
                movedVertically = true;
            }
            else if (resultPosition.y < yMin - pivotBaseY)
            {
                resultPosition = new Vector2(resultPosition.x, yMin - pivotBaseY);
                movedVertically = true;
            }

            if (resultPosition.x > xMax - GetBackgroundWidth() * 0.5f)
            {
                resultPosition = new Vector2(xMax - GetBackgroundWidth() * 0.5f, resultPosition.y);
                movedHorizontally = true;
            }
            else if (resultPosition.x < xMin + GetBackgroundWidth() * 0.5f)
            {
                resultPosition = new Vector2(xMin + GetBackgroundWidth() * 0.5f, resultPosition.y);
                movedHorizontally = true;
            }

            gameObject.transform.localPosition = resultPosition;

            UpdatePointerPosition(movedHorizontally, movedVertically);
        }

        protected virtual void UpdateBackgroundSize()
        {
            _borderRenderer.rectTransform.sizeDelta =
                new Vector3(_borderRenderer.rectTransform.sizeDelta.x, GetHeight(TextMesh), 1f);
            _textureRenderer.rectTransform.sizeDelta =
                new Vector3(_borderRenderer.rectTransform.sizeDelta.x, GetHeight(TextMesh), 1f);
        }

        protected virtual void UpdatePointerPosition(bool movedHorizontally, bool movedVertically) // Tip: _pointerRenderer.transform.localEulerAngles = new Vector3(0f, 0f, +90f);
        {
            Vector2 talkableScreenPosition =
                CameraScript.Main.Camera.WorldToScreenPoint(TalkingScript.Position());

            if (movedVertically)
            {
                _pointerRenderer.enabled = false;
                _pointerRenderer.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
            }
            else if (movedHorizontally)
            {
                _pointerRenderer.enabled = true;
                _pointerRenderer.transform.localPosition = new Vector2(
                    (talkableScreenPosition.x - transform.position.x) / UICanvasScript.Canvas.scaleFactor, 0f);
                _pointerRenderer.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
            }
            else
            {
                _pointerRenderer.enabled = true;
                _pointerRenderer.transform.localPosition = new Vector2(0f, 0f);
                _pointerRenderer.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
            }
        }

        protected float GetWidth(TextMeshProUGUI mesh)
        {
            return mesh.bounds.size.x;
        }

        protected float GetHeight(TextMeshProUGUI mesh)
        {
            return mesh.GetRenderedValues(true).y + 25;
        }

        protected float GetBackgroundWidth()
        {
            return _borderRenderer.rectTransform.sizeDelta.x;
        }

        private float GetBackgroundHeight()
        {
            return _borderRenderer.rectTransform.sizeDelta.y;
        }

        protected override void SetAlpha()
        {
            if (Alpha <= _defaultBackgroundAlpha)
            {
                _textureRenderer.color = new Color(_textureRenderer.color.r, _textureRenderer.color.g,
                    _textureRenderer.color.b, Alpha);
            }
            else
            {
                _textureRenderer.color = new Color(_textureRenderer.color.r, _textureRenderer.color.g,
                    _textureRenderer.color.b, _defaultBackgroundAlpha);
            }

            _borderRenderer.color = new Color(_borderRenderer.color.r, _borderRenderer.color.g, _borderRenderer.color.b,
                Alpha);
            _pointerRenderer.color = new Color(_pointerRenderer.color.r, _pointerRenderer.color.g,
                _pointerRenderer.color.b, Alpha);
            TextMesh.color = new Color(TextMesh.color.r, TextMesh.color.g, TextMesh.color.b, Alpha);
        }

        protected virtual void CheckIfShowed()
        {
            if (_hideIfTalkerIsNotSeen == false)
            {
                _switchObject.SetActive(_isHidden == false);
                return;
            }

            Vector2 cameraDirectionFromTalkingScript = ((Vector2)CameraScript.Main.Camera.transform.position - TalkingScript.Position()).normalized;

            if (CameraScript.Main.IsWorldPositionInCameraView(TalkingScript.Position() + cameraDirectionFromTalkingScript * _distanceOutsideCameraAllowed) == false)
            {
                _switchObject.SetActive(false);
            }
            else
            {
                _switchObject.SetActive(_isHidden == false);
            }
        }

        private void CorrectSize()
        {
            float cameraSize = CameraScript.Main.Camera.orthographicSize;
            float scaleFactor = 3f / cameraSize;
            _switchObject.transform.localScale = new Vector3(scaleFactor, scaleFactor, 1f);
        }

        protected virtual void LateUpdate()
        {
            UpdateBackgroundSize();
            UpdatePosition();
            CheckIfShowed();
            CorrectSize();
        }
    }
}
