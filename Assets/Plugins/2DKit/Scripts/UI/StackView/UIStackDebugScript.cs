using System.Text;
using UnityEngine;

namespace Kit.UI
{
    [RequireComponent(typeof(UIStack))]
    public class UIStackDebugScript : MonoBehaviour
    {
        [SerializeField] private bool _debugStackables;

        private UIStack _stack;

        private void Awake()
        {
            _stack = GetComponent<UIStack>();
        }

        private void DebugStack(UIStack stack)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Stack: " + stack.name);
            sb.AppendLine("Height: " + stack.GetHeight());
            sb.AppendLine("Width: " + stack.GetWidth());
            Debug.Log(sb.ToString());
        }

        private void Update()
        {
            DebugStack(_stack);

            if (_debugStackables)
            {
                foreach (Transform child in _stack.Transform)
                {
                    if (child.TryGetComponent(out UIStack stack))
                    {
                        DebugStack(stack);
                    }
                }
            }
        }
    }
}