using System.Collections.Generic;
using UnityEngine;

namespace Kit.Controls
{
    public abstract class BaseBind
    {
        private bool _up;
        public bool Up { get => _up; protected set => OnSetUp(value); }
        private bool _down;
        public bool Down { get => _down; protected set => OnSetDown(value); }
        private bool _hold;
        public bool Hold { get => _hold; protected set => _hold = value; }

        private float _timeSinceDown;
        public float TimeSinceDown => _timeSinceDown;

        private List<BindInput> _bindInputsHistory = new();
        private bool _ignoreUntilNextDown;

        public void IgnoreUntilNextDown()
        {
            _ignoreUntilNextDown = true;
            ResetValue();
        }

        private void OnSetDown(bool down)
        {
            if (down)
            {
                _bindInputsHistory.Add(new BindInput(BindInputType.Down));

                if (_ignoreUntilNextDown)
                {
                    _ignoreUntilNextDown = false;
                }
            }

            _down = down;
        }

        private void OnSetUp(bool up)
        {
            if (_ignoreUntilNextDown)
            {
                return;
            }

            if (up)
            {
                _bindInputsHistory.Add(new BindInput(BindInputType.Up));
            }

            _up = up;
        }

        public virtual void Update(bool useUnscaledDeltaTime = false)
        {
            UpdateBindInputsHistory();

            if (Hold == false && Up == false)
            {
                _timeSinceDown = 0f;
            }
            else
            {
                _timeSinceDown += useUnscaledDeltaTime ? Time.unscaledDeltaTime : Time.deltaTime;
            }
        }

        private void UpdateBindInputsHistory(bool useUnscaledDeltaTime = false)
        {
            for (int i = _bindInputsHistory.Count - 1; i >= 0; i--)
            {
                _bindInputsHistory[i].AddDeltaTime(useUnscaledDeltaTime ? Time.unscaledDeltaTime : Time.deltaTime);

                if (_bindInputsHistory[i].TimeSince > 2f)
                {
                    _bindInputsHistory.RemoveAt(i);
                }
            }
        }

        public bool IsTriggered(BinderTrigger binderTrigger)
        {
            switch (binderTrigger)
            {
                case BinderTrigger.Down:
                    return Down;

                case BinderTrigger.Up:
                    return Up;

                case BinderTrigger.Hold:
                    return Hold;

                default:
                    Debug.LogError("Unsupported binder trigger: " + binderTrigger);
                    return false;
            }
        }

        public bool IsTriggered(BinderTrigger binderTrigger, float clickHoldThreshold)
        {
            switch (binderTrigger)
            {
                case BinderTrigger.Down:
                    return Down;

                case BinderTrigger.Up:
                    return Up;

                case BinderTrigger.Hold:
                    return Hold;

                case BinderTrigger.UpQuick:
                    return (_up && _timeSinceDown < clickHoldThreshold);

                case BinderTrigger.UpLong:
                    return (_up && _timeSinceDown >= clickHoldThreshold);

                case BinderTrigger.HoldLong:
                    return (_hold && _timeSinceDown >= clickHoldThreshold);

                case BinderTrigger.ClickAndDownQuick:
                    if (_bindInputsHistory.Count < 3 || _down == false)
                    {
                        return false;
                    }
                    
                    return (_bindInputsHistory[^3].BindInputType == BindInputType.Down &&
                            _bindInputsHistory[^3].TimeSince < clickHoldThreshold);

                case BinderTrigger.DoubleUpQuick:
                    if (_bindInputsHistory.Count < 4 || _up == false)
                    {
                        return false;
                    }
                    
                    return (_bindInputsHistory[^4].BindInputType == BindInputType.Down &&
                            _bindInputsHistory[^4].TimeSince < clickHoldThreshold);

                default:
                    Debug.LogError("Unsupported binder trigger: " + binderTrigger);
                    return false;
            }
        }

        public void ResetValue()
        {
            _hold = false;
            _down = false;
            _up = false;

            _bindInputsHistory.Clear();
        }

        public override string ToString()
        {
            return $"BaseBind (Hold: {Hold}, Down: {Down}, Up: {Up}, TimeSinceDown: {TimeSinceDown}, BindInputsHistory count: {_bindInputsHistory.Count})";
        }
    }
}