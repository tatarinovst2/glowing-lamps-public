using System.Collections.Generic;
using UnityEngine;

namespace Kit.UI
{
    [DefaultExecutionOrder(150)]
    public class UIOrderSetterScript : MonoBehaviour
    {
        [SerializeField]
        private bool _updateOnlyOnChildCountChange = true;

        private Transform[] _children;

        private void Start()
        {
            _children = GetChildren();
        }

        private void UpdateOrder()
        {
            System.Array.Sort(_children, (t1, t2) => t1.position.z.CompareTo(t2.position.z));

            List<Transform> negativeChildren = new List<Transform>();
            List<Transform> positiveChildren = new List<Transform>();

            foreach (var child in _children)
            {
                if (child.position.z < 0f)
                {
                    negativeChildren.Add(child);
                }
                else if (child.position.z > 0f)
                {
                    positiveChildren.Add(child);
                }
            }

            for (int i = negativeChildren.Count - 1; i >= 0; i--)
            {
                negativeChildren[i].SetAsFirstSibling();
            }

            for (int i = 0; i < positiveChildren.Count; i++)
            {
                positiveChildren[i].SetAsLastSibling();
            }
        }

        private void LateUpdate()
        {
            if (_children.Length == transform.childCount && _updateOnlyOnChildCountChange)
            {
                return;
            }

            _children = GetChildren();
            UpdateOrder();
        }

        private Transform[] GetChildren()
        {
            Transform[] children = new Transform[transform.childCount];

            for (int i = 0; i < transform.childCount; i++)
            {
                children[i] = transform.GetChild(i);
            }

            return children;
        }
    }
}
