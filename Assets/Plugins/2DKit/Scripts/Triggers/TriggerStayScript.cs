using System.Collections.Generic;
using UnityEngine;
using Kit.Saving;

namespace Kit.Interaction
{
    public class TriggerStayScript : TriggerScript, ISaveable
    {
        [Header("Main variables")]
        [SerializeField]
        private bool _repeatable;
        public bool Repeatable => _repeatable;
        [SerializeField]
        private bool _canRepeatWithoutExit;
        [SerializeField]
        private string _triggerName;
        public string TriggerName => _triggerName;
        [SerializeField]
        private float _targetTime = 2f;

        [SerializeField]
        private bool _isAbleToFire = true;
        public bool IsAbleToFire => _isAbleToFire;

        [SerializeField]
        private List<GameObject> _targetObjects = new();

        private bool _isCurrentlyActive;
        public bool IsCurrentlyActive => _isCurrentlyActive;

        private bool _hasFired;
        public bool HasFired => _hasFired;

        private bool _canCurrentlyRepeat = true;

        public delegate void OnTriggerStayFire(TriggerStayScript triggerStayScript, GameObject initiatorObject);
        public static event OnTriggerStayFire OnTriggerStayFireEvent;

        public void Reset()
        {
            _timeSpentInside = 0f;
            _hasFired = false;
        }

        private float _timeSpentInside;

        private void OnTriggerStay2D(Collider2D collision)
        {
            if (_isAbleToFire == false)
            {
                return;
            }
            
            if (_repeatable == false && _hasFired)
            {
                return;
            }

            if (_targetObjects.Contains(collision.gameObject) == false &&
                _targetObjects.Count != 0)
            {
                return;
            }

            _isCurrentlyActive = true;

            _timeSpentInside += Time.deltaTime;
            
            if (_timeSpentInside > _targetTime && _canCurrentlyRepeat)
            {
                Fire(collision.gameObject);
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (_targetObjects.Contains(collision.gameObject) == false &&
                _targetObjects.Count != 0)
            {
                return;
            }

            _timeSpentInside = 0f;
            _isCurrentlyActive = false;
            _canCurrentlyRepeat = true;
        }

        public void SetIsAbleToFire(bool isAbleToFire)
        {
            _isAbleToFire = isAbleToFire;
        }

        protected override void Fire(GameObject initiatorObject)
        {
            _timeSpentInside = 0f;

            if (_canRepeatWithoutExit == false)
            {
                _canCurrentlyRepeat = false;
            }

            _hasFired = true;
            OnTriggerStayFireEvent?.Invoke(this, initiatorObject);

            base.Fire(initiatorObject);
        }

        public void Save()
        {
            SaveSystem.SavePrefs.SetBool("TriggerStay" + _triggerName + "HasFired", _hasFired, sceneSensitive: true);
            SaveSystem.SavePrefs.SetBool("TriggerStay" + _triggerName + "IsAbleToFire", IsAbleToFire, sceneSensitive: true);
        }

        public void Load()
        {
            _hasFired = SaveSystem.SavePrefs.GetBool("TriggerStay" + _triggerName + "HasFired", sceneSensitive: true);
            _isAbleToFire = SaveSystem.SavePrefs.GetBool("TriggerStay" + _triggerName + "IsAbleToFire", sceneSensitive: true);
        }
    }
}
