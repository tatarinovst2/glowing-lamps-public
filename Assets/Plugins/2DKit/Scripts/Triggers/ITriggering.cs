using UnityEngine;

namespace Kit.Interaction
{
    public interface ITriggering
    {
        public delegate void OnTriggerFire(ITriggering triggering, GameObject initiatorObject);
        public event OnTriggerFire OnTriggerFireEvent;
    }
}
