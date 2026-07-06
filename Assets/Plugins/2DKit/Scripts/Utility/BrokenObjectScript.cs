using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Kit.Utility
{
    public class BrokenObjectScript : MonoBehaviour
    {
        [FormerlySerializedAs("_childrenToFadeOut")]
        [FormerlySerializedAs("pieces")]
        [SerializeField]
        private List<GameObject> _pieces = new();
        [SerializeField]
        private float _speedMagnitude = 3f;

        private void Start()
        {
            for (int i = 0; i < _pieces.Count; i++)
            {
                _pieces[i].GetComponent<Rigidbody2D>().velocity = ((Vector2)_pieces[i].transform.localPosition).normalized + Random.insideUnitCircle * _speedMagnitude;
            }
        }
    }
}
