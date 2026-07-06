using Kit.Localization;
using UnityEngine;
using TMPro;

namespace Kit.Lines
{
    public class StaticLinePresenterScript : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI _textMesh;
        protected TextMeshProUGUI TextMesh => _textMesh;

        [SerializeField]
        private AppearingTextScript _appearingTextScript;
        protected AppearingTextScript AppearingTextScript => _appearingTextScript;

        [SerializeField]
        private bool _isStatic;

        private Line _lineToShow;
        public Line LineToShow => _lineToShow;

        private TalkingScript _talkingScript;
        public TalkingScript TalkingScript => _talkingScript;

        private float _durationLeft;

        protected float DurationLeft => _durationLeft;
        
        protected void SetTalkingScript(TalkingScript talkingScript)
        {
            _talkingScript = talkingScript;
        }
        
        protected void SetDurationLeft(float durationLeft)
        {
            _durationLeft = durationLeft;
        }

        public virtual void Configure(Line line, int charactersShownPerSecond)
        {
            _lineToShow = line;

            line.ConfigureDuration(charactersShownPerSecond, line.TextData.StringForCurrentLanguage());
            // AppearingTextScript.PureText(line.TextData.StringForCurrentLanguage()));

            if (_appearingTextScript)
            {
                _appearingTextScript.NewCycle(line.TextData.StringForCurrentLanguage(), charactersShownPerSecond);
            }
            else
            {
                _textMesh.text = line.TextData.StringForCurrentLanguage();
            }

            if (_isStatic == false)
            {
                _durationLeft = line.Duration;
            }

            _talkingScript = line.TalkingScript;
        }

        protected virtual void Start()
        {
            _textMesh.GetComponent<MeshRenderer>().sortingLayerName = "UI";
        }

        private float _alpha;
        protected float Alpha => _alpha;

        protected virtual void TryIncreaseAlpha()
        {
            _alpha += Time.deltaTime * 4f;

            if (_alpha > 1f)
            {
                _alpha = 1f;
            }

            SetAlpha();
        }

        protected virtual void TryDecreaseAlpha()
        {
            _alpha -= Time.deltaTime * 4f;

            if (_alpha <= 0f)
            {
                _alpha = 0f;
            }

            SetAlpha();
        }

        protected virtual void TryDestruction()
        {
            _alpha -= Time.deltaTime * 4f;

            if (_alpha <= 0f)
            {
                Destroy(gameObject);
            }

            SetAlpha();
        }
        
        public void SelfDestruct()
        {
            _durationLeft = 0f;
        }

        public void ForceHide()
        {
            _alpha = 0f;
        }

        protected virtual void Exit()
        {
            TryDestruction();
        }

        protected virtual void SetAlpha()
        {
            _textMesh.color = new Color(_textMesh.color.r, _textMesh.color.g, _textMesh.color.b, _alpha);
        }

        protected virtual void Update()
        {
            if (_isStatic)
            {
                TryIncreaseAlpha();
                return;
            }

            if (_durationLeft <= 0f)
            {
                Exit();
                return;
            }

            if (_lineToShow.IsEmpty() == false)
            {
                TryIncreaseAlpha();
            }

            _durationLeft -= Time.deltaTime;
        }
    }
}
