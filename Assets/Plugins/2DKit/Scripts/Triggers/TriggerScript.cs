using UnityEngine;

namespace Kit.Interaction
{
    public abstract class TriggerScript : MonoBehaviour, ITriggering
    {
        public event ITriggering.OnTriggerFire OnTriggerFireEvent;

        protected virtual void Fire(GameObject initiatorObject)
        {
            OnTriggerFireEvent?.Invoke(this, initiatorObject);
        }
    }
}
