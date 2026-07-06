using UnityEngine;

namespace Kit.UI
{
    public class UIStackableDebugScript : MonoBehaviour
    {
        private IStackable _stackable;

        private void Awake()
        {
            _stackable = GetComponent<IStackable>();

            if (_stackable is null)
            {
                Debug.LogError("UIStackableDebugScript requires IStackable component");
            }
        }

        private void Update()
        {
            Debug.Log(_stackable.Transform.name + " Width: " + _stackable.GetWidth() + " Height: " +
                      _stackable.GetHeight());
        }
    }
}