using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Saving;
using UnityEngine.Serialization;

namespace Kit.Interaction
{
    public enum TriggerSpaceType
    {
        Enter,
        Exit,
        Stay
    }

    public class TriggerSpaceScript : TriggerScript, ISaveable
    {
        [Header("Main variables")]
        [SerializeField]
        private TriggerSpaceType _triggerSpaceType;
        public TriggerSpaceType TriggerSpaceType => _triggerSpaceType;
        [FormerlySerializedAs("repeatable")]
        [SerializeField]
        private bool _repeatable;
        public bool Repeatable => _repeatable;
        [FormerlySerializedAs("triggerName")]
        [SerializeField]
        private string _triggerName;
        public string TriggerName => _triggerName;

        [FormerlySerializedAs("isAbleToFire")]
        [SerializeField]
        private bool _isAbleToFire = true;
        public bool IsAbleToFire => _isAbleToFire;

        [SerializeField]
        private List<GameObject> _targetObjects = new();

        private bool _hasFired;
        protected bool HasFired => _hasFired;

        public delegate void OnTriggerSpaceFire(TriggerSpaceScript triggerSpaceScript, GameObject initiatorObject);
        public static event OnTriggerSpaceFire OnTriggerSpaceFireEvent;

        public void Reset()
        {
            _hasFired = false;
        }

        public void SetIsAbleToFire(bool isAbleToFire)
        {
            _isAbleToFire = isAbleToFire;
        }

        protected void OnTriggerEnter2D(Collider2D collision)
        {
            if (_triggerSpaceType != TriggerSpaceType.Enter)
            {
                return;
            }

            Trigger(collision);
        }

        protected void OnTriggerStay2D(Collider2D collision)
        {
            if (_triggerSpaceType != TriggerSpaceType.Stay)
            {
                return;
            }

            Trigger(collision);
        }

        protected void OnTriggerExit2D(Collider2D collision)
        {
            if (_triggerSpaceType != TriggerSpaceType.Exit)
            {
                return;
            }

            Trigger(collision);
        }

        private void Trigger(Collider2D collision)
        {
            if (_isAbleToFire == false)
            {
                return;
            }

            if (_repeatable == false && _hasFired)
            {
                return;
            }

            if (_targetObjects.Contains(collision.gameObject) ||
                _targetObjects.Count == 0)
            {
                Fire(collision.gameObject);
            }
        }

        protected override void Fire(GameObject initiatorObject)
        {
            _hasFired = true;
            OnTriggerSpaceFireEvent?.Invoke(this, initiatorObject);

            base.Fire(initiatorObject);
        }

        public void Save()
        {
            SaveSystem.SavePrefs.SetBool("TriggerSpace" + _triggerName + "HasFired", _hasFired, sceneSensitive: true);
            SaveSystem.SavePrefs.SetBool("TriggerSpace" + _triggerName + "IsAbleToFire", IsAbleToFire, sceneSensitive: true);
        }

        public void Load()
        {
            _hasFired = SaveSystem.SavePrefs.GetBool("TriggerSpace" + _triggerName + "HasFired", sceneSensitive: true);

            if (SaveSystem.SavePrefs.HasKey("TriggerSpace" + _triggerName + "IsAbleToFire"))
            {
                _isAbleToFire = SaveSystem.SavePrefs.GetBool("TriggerSpace" + _triggerName + "IsAbleToFire",
                    sceneSensitive: true);
            }
        }
    }
}
