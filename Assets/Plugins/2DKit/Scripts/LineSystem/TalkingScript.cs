using System;
using Kit.UI;
using UnityEngine;

namespace Kit.Lines
{
    public abstract class TalkingScript : MonoBehaviour
    {
        [SerializeField]
        private bool _isStaticallyPresented;

        private LinesWrapper _currentLinesWrapper;
        public LinesWrapper CurrentLinesWrapper => _currentLinesWrapper;

        private bool _isCurrentLineWrapperFromDialogue;

        private bool _isTalking;
        public bool IsTalking => _isTalking;

        private float _timeSinceTalked;
        public float TimeSinceTalked => _timeSinceTalked;

        public delegate void OnLinesWrapperEnded(LinesWrapper linesWrapper, TalkingScript talkingScript);
        public static event OnLinesWrapperEnded OnLinesWrapperEndedEvent;

        public delegate void OnLineReceived(Line line, TalkingScript talkingScript);
        public static event OnLineReceived OnLineReceivedEvent;

        public void SayLinesWrapper(Line line, Colors colors = Colors.Gray)
        {
            LinesWrapper linesWrapper = new LinesWrapper(line);

            SayLinesWrapper(linesWrapper, colors: colors);
        }

        public void SayLinesWrapper(Line[] lines, bool forDialogue = false, Colors colors = Colors.Gray)
        {
            LinesWrapper linesWrapper = new LinesWrapper(lines);

            SayLinesWrapper(linesWrapper, forDialogue: forDialogue, colors: colors);
        }

        public void SayLinesWrapper(LineSet lineSet, bool forDialogue = false, Colors colors = Colors.Gray)
        {
            LinesWrapper linesWrapper = new LinesWrapper(lineSet);

            SayLinesWrapper(linesWrapper, forDialogue: forDialogue, colors: colors);
        }

        public void SayLinesWrapper(LinesWrapper linesWrapper, bool forDialogue = false, Colors colors = Colors.Gray)
        {
            if (linesWrapper.Lines.Length == 0)
            {
                Debug.LogError("TrySetLinesWrapper() - linesWrapper is empty");
                return;
            }

            SetTalking(true);
            linesWrapper.TrySetWasExecuted(true);

            _currentLinesWrapper = linesWrapper;
            _isCurrentLineWrapperFromDialogue = forDialogue;

            PresentLine(_currentLinesWrapper.Lines[0], forDialogue: forDialogue, colors: colors);
        }

        public virtual void ResetTalking()
        {
            SetTalking(false);
            ClearLinePresenters();
        }

        private void SetTalking(bool isTalking)
        {
            if (isTalking == false && _isTalking)
            {
                _timeSinceTalked = 0f;
                _currentLinesWrapper = null;
            }

            _isTalking = isTalking;
        }

        protected void RaiseOnLineReceivedEvent(Line line)
        {
            OnLineReceivedEvent?.Invoke(line, this);
        }

        protected virtual GameObject PresentLine(Line line, Colors colors = Colors.Gray, bool forDialogue = false)
        {
            ClearLinePresenters();
            line.TalkingScript = this;

            OnLineReceivedEvent?.Invoke(line, this);

            if (_isStaticallyPresented)
            {
                GameObject staticLinePresenter = CreateStaticLinePresenter();
                StaticLinePresenterScript staticLinePresenterScript = staticLinePresenter.GetComponent<StaticLinePresenterScript>();
                staticLinePresenterScript.Configure(line, AppearingTextScript.DefaultCharactersShownPerSecond);
                return staticLinePresenter;
            }

            GameObject linePresenter = CreateLinePresenter(forDialogue: forDialogue);
            LinePresenterScript linePresenterScript = linePresenter.GetComponent<LinePresenterScript>();
            linePresenterScript.Configure(line, colors);
            return linePresenter;
        }

        protected virtual GameObject CreateStaticLinePresenter()
        {
            return UICanvasScript.CreateElement("UI/Presenters/Static Line Presenter");
        }

        protected virtual GameObject CreateLinePresenter(bool forDialogue = false)
        {
            if (forDialogue)
            {
                return UICanvasScript.CreateElement("UI/Presenters/Dialogue Line Presenter");
            }

            return UICanvasScript.CreateElement("UI/Presenters/Line Presenter");
        }

        public void ClearLinePresenters()
        {
            for (int i = 0; i < LinePresenterScript.CurrentLinePresenterScripts.Count; i++)
            {
                LinePresenterScript linePresenterScript = LinePresenterScript.CurrentLinePresenterScripts[i];

                if (linePresenterScript.TalkingScript == this)
                {
                    linePresenterScript.SelfDestruct();
                }
            }
        }

        protected virtual void NextLine()
        {
            _currentLinesWrapper.SetNextLineIndexAsCurrent();

            PresentLine(_currentLinesWrapper.Lines[_currentLinesWrapper.CurrentLineIndex], forDialogue: _isCurrentLineWrapperFromDialogue);
        }

        protected virtual void FinishLinesWrapper()
        {
            LinesWrapper linesWrapper = _currentLinesWrapper;

            SetTalking(false);
            OnLinesWrapperEndedEvent?.Invoke(linesWrapper, this);
        }

        protected virtual void Update()
        {
            UpdateTalking();
        }

        private void UpdateTalking()
        {
            if (_isTalking == false)
            {
                _timeSinceTalked += Time.deltaTime;
                return;
            }

            if (_currentLinesWrapper == null)
            {
                Debug.Log("UpdateTalking() - error - no _currentLinesWrapper");
                return;
            }

            _currentLinesWrapper.IncreaseTimeSinceStart(Time.deltaTime);
            float endOfCurrentLineTime = 0f;

            // Count the time when the next line should be executed

            for (int i = 0; i < _currentLinesWrapper.Lines.Length; i++)
            {
                if (i <= _currentLinesWrapper.CurrentLineIndex)
                {
                    Line thisLine = _currentLinesWrapper.Lines[i];
                    endOfCurrentLineTime += thisLine.Duration;
                }
            }

            // Try next line or quit if is done

            if (_currentLinesWrapper.TimeSinceStart > endOfCurrentLineTime)
            {
                if (_currentLinesWrapper.CurrentLineIndex >= _currentLinesWrapper.Lines.Length - 1)
                {
                    FinishLinesWrapper();
                }
                else
                {
                    NextLine();
                }
            }
        }

        public virtual Vector2 Position()
        {
            return transform.position;
        }
    }
}
