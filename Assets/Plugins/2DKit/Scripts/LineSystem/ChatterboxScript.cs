using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Kit.Lines
{
    public class ChatterboxScript : TalkingScript
    {
        [SerializeField]
        private List<LineSet> _lineSets = new();
        public List<LineSet> LineSets => _lineSets;

        [SerializeField]
        private bool _isLooped = true;
        public bool IsLooped => _isLooped;

        private int _currentLineSetIndex;
        protected int CurrentLineSetIndex => _currentLineSetIndex;

        private bool _isStopped;
        public bool IsStopped => _isStopped;

        protected virtual void Start()
        {
            if (_lineSets.Count > 0 && _isStopped == false)
            {
                SayLinesWrapper(_lineSets[0]);
            }
        }

        public void StopTalking()
        {
            _isStopped = true;
        }

        public void ContinueTalking()
        {
            _isStopped = false;

            if (CurrentLinesWrapper != null)
            {
                if (CurrentLinesWrapper.CurrentLineIndex < CurrentLinesWrapper.Lines.Length - 1)
                {
                    NextLine();
                    return;
                }

                FinishLinesWrapper();
            }
            else
            {
                NextLineSet();
            }
        }

        public virtual void SetLineSets(List<LineSet> lineSets)
        {
            _lineSets = lineSets;

            if (_lineSets.Count > 0)
            {
                SayLinesWrapper(_lineSets[0]);
            }
        }

        protected virtual void NextLineSet()
        {
            if (_isStopped)
            {
                return;
            }

            int nextProgramIndex = _currentLineSetIndex + 1;

            if (nextProgramIndex > _lineSets.Count - 1)
            {
                _currentLineSetIndex = 0;

                if (_isLooped == false)
                {
                    _isStopped = true;
                    return;
                }
            }
            else
            {
                _currentLineSetIndex = nextProgramIndex;
            }

            SayLinesWrapper(_lineSets[_currentLineSetIndex].Lines);
        }

        protected override void FinishLinesWrapper()
        {
            base.FinishLinesWrapper();

            NextLineSet();
        }
    }
}
