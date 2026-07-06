using System.Collections.Generic;
using System.Text;
using Kit.Camera;
using Kit.Lines;
using Kit.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Kit.Dialogue
{
    public class HistoryLinePresenterScript : LinePresenterScript
    {
        [SerializeField]
        private ScrollRect _scrollRect;
        public ScrollRect ScrollRect => _scrollRect;

        private float _maxHeight = 800f;
        private bool _scrollable;
        public bool Scrollable => _scrollable;

        private List<Line> _oldLines = new();

        private EffectsTextScript _effectsTextScript;

        protected override void Awake()
        {
            base.Awake();

            _effectsTextScript = TextMesh.GetComponent<EffectsTextScript>();
        }

        public virtual void Configure(List<Line> lines, TalkingScript talkingScript)
        {
            if (DialogueHistorySystem.Instance.AllowDuplicateHistoryLines == false)
            {
                List<Line> deduplicatedLines = new();

                foreach (Line line in lines)
                {
                    if (deduplicatedLines.Contains(line) == false)
                    {
                        deduplicatedLines.Add(line);
                    }
                }

                lines = deduplicatedLines;
            }

            _oldLines = lines;

            if (DialogueHistorySystem.CurrentHistoryLinePresenterScripts.Contains(this) == false)
            {
                DialogueHistorySystem.CurrentHistoryLinePresenterScripts.Add(this);
            }

            SetTalkingScript(talkingScript);

            ShowDialogue();

            if (talkingScript is PlayerDialogueableScript)
            {
                SetBorderColor(new Color(0.35f, 0.38f, 0.5f));
            }
            else
            {
                SetBorderColor(new Color(0.5f, 0.5f, 0.5f));
            }
        }

        private void OnDestroy()
        {
            if (DialogueHistorySystem.CurrentHistoryLinePresenterScripts.Contains(this))
            {
                DialogueHistorySystem.CurrentHistoryLinePresenterScripts.Remove(this);
            }
        }

        private void UpdateDialogueInfo()
        {
            if (DialogueHistorySystem.Instance.ChosenHistoryLinePresenterScript == this)
            {
                TryIncreaseAlpha();
                
                _scrollRect.gameObject.SetActive(true);
            }
            else
            {
                TryDecreaseAlpha();

                if (Alpha <= 0f)
                {
                    _scrollRect.gameObject.SetActive(false);
                }
            }
        }

        private void ShowDialogue()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.Append(string.Join("\n\n", _oldLines.ConvertAll(line => line.TextData.StringForCurrentLanguage())));

            string preprocessedText = _effectsTextScript.Preprocess(stringBuilder.ToString());

            TextMesh.text = preprocessedText;
        }

        private void UpdateScrolling()
        {
            if (_scrollRect == null)
            {
                return;
            }

            if (GetHeight(TextMesh) > GetMaxHeight())
            {
                _scrollable = true;

                _scrollRect.enabled = true;
                _scrollRect.GetComponent<RectTransform>().sizeDelta =
                    new Vector2(_scrollRect.GetComponent<RectTransform>().sizeDelta.x, GetMaxHeight());

                _scrollRect.content.GetComponent<RectTransform>().sizeDelta =
                    new Vector2(_scrollRect.content.GetComponent<RectTransform>().sizeDelta.x, GetHeight(TextMesh));
            }
            else
            {
                _scrollable = false;

                _scrollRect.enabled = false;
                _scrollRect.GetComponent<RectTransform>().sizeDelta = new Vector2(_scrollRect.GetComponent<RectTransform>().sizeDelta.x, GetHeight(TextMesh));

                _scrollRect.content.GetComponent<RectTransform>().sizeDelta = new Vector2(_scrollRect.content.GetComponent<RectTransform>().sizeDelta.x, GetHeight(TextMesh));
            }
        }

        private float GetMaxHeight()
        {
            if (_scrollRect == null)
            {
                return _maxHeight;
            }

            RectTransform canvasRect = UICanvasScript.Canvas.GetComponent<RectTransform>();
            RectTransform viewport = _scrollRect.viewport != null
                ? _scrollRect.viewport
                : _scrollRect.GetComponent<RectTransform>();

            UnityEngine.Camera cam = CameraScript.Main.Camera;

            Vector3[] corners = new Vector3[4];
            viewport.GetWorldCorners(corners);

            Vector2 bottomInCanvas;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, RectTransformUtility.WorldToScreenPoint(cam, corners[0]),
                cam, out bottomInCanvas);

            float availableCanvas = canvasRect.rect.yMax - bottomInCanvas.y;
            if (availableCanvas < 0f)
            {
                availableCanvas = 0f;
            }

            float canvasScale = canvasRect.lossyScale.y;
            float scrollScale = _scrollRect.GetComponent<RectTransform>().lossyScale.y;

            float availableLocal = availableCanvas * (canvasScale / scrollScale);

            return Mathf.Min(_maxHeight, availableLocal);
        }

        protected override void UpdateBackgroundSize()
        {
            if (GetHeight(TextMesh) > GetMaxHeight())
            {
                float sizeDeltaX = BorderRenderer.rectTransform.sizeDelta.x;

                BorderRenderer.rectTransform.sizeDelta = new Vector3(sizeDeltaX, GetMaxHeight(), 1f);
                TextureRenderer.rectTransform.sizeDelta = new Vector3(sizeDeltaX, GetMaxHeight(), 1f);
            }
            else
            {
                base.UpdateBackgroundSize();
            }
        }

        protected override void Exit()
        {
            if (DialogueSystem.Instance.InDialogue && DialogueSystem.Instance.ShowDialogueHistory)
            {
                TryDecreaseAlpha();
                return;
            }

            TryDestruction();
        }

        protected override void Update()
        {
            if (DialogueSystem.Instance.ShowDialogueHistory)
            {
                UpdateDialogueInfo();
                return;
            }

            base.Update();
        }

        protected override void LateUpdate()
        {
            base.LateUpdate();

            if (DialogueSystem.Instance.ShowDialogueHistory)
            {
                UpdateScrolling();
            }
        }
    }
}
