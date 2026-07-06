using UnityEngine;

namespace Kit.UI
{
    public interface IStackable
    {
        public Transform Transform { get; }
        public GameObject GameObject { get; }

        public delegate void OnStackablesChanged();

        public event OnStackablesChanged OnStackablesChangedEvent;

        public float GetWidth();
        public float GetHeight();
    }
}