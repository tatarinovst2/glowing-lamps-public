using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Kit.Lines
{
    [Serializable]
    [CreateAssetMenu(menuName = "Kit/Lines/LineSet")]
    public class LineSet : ScriptableObject
    {
        [FormerlySerializedAs("lines")] [SerializeField]
        private Line[] _lines;

        public Line[] Lines => _lines;

        [NonSerialized] private bool _wasExecuted;
        public bool WasExecuted => _wasExecuted;

        [NonSerialized] private bool _wasEnded;
        public bool WasEnded => _wasEnded;

        [NonSerialized] private bool _wasBroken;
        public bool WasBroken => _wasBroken;

        public void SetWasExecuted(bool wasExecuted)
        {
            _wasExecuted = wasExecuted;
        }
    }

    public class LinesWrapper
    {
        private Line[] _lines;
        public Line[] Lines => _lines;

        private float _timeSinceStart;
        public float TimeSinceStart => _timeSinceStart;

        private int _currentLineIndex;
        public int CurrentLineIndex => _currentLineIndex;

        private LineSet _connectedLineSet;
        public LineSet ConnectedLineSet => _connectedLineSet;

        public void SetNextLineIndexAsCurrent()
        {
            _currentLineIndex += 1;
        }

        public string LastLineName()
        {
            return Lines[^1].LineName;
        }

        public Line ReturnCurrentLine()
        {
            return Lines[CurrentLineIndex];
        }

        public void TrySetWasExecuted(bool wasExecuted)
        {
            if (ConnectedLineSet != null)
            {
                ConnectedLineSet.SetWasExecuted(wasExecuted);
            }
        }

        public void IncreaseTimeSinceStart(float deltaTime)
        {
            _timeSinceStart += deltaTime;
        }

        public LinesWrapper(Line line)
        {
            _lines = new Line[1];
            _lines[0] = line;
        }

        public LinesWrapper(Line[] lines)
        {
            _lines = lines;
        }

        public LinesWrapper(LineSet lineSet)
        {
            _lines = lineSet.Lines;
            _connectedLineSet = lineSet;
        }
    }
}