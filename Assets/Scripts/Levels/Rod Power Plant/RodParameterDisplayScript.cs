using UnityEngine;

public class RodParameterDisplayScript : MonoBehaviour
{
    [SerializeField]
    private GameObject _targetValueObject;
    [SerializeField]
    private GameObject _actualValueObject;

    [SerializeField]
    private float _fullLocalY = 0f;
    [SerializeField]
    private float _emptyLocalY = 1f;

    public void SetValues(float targetPercentage, float actualPercentage)
    {
        float yToMove = _fullLocalY - _emptyLocalY;

        _targetValueObject.transform.localPosition = new Vector3(
            _targetValueObject.transform.localPosition.x,
            targetPercentage * yToMove + _emptyLocalY,
            _targetValueObject.transform.localPosition.z);

        _actualValueObject.transform.localPosition = new Vector3(
            _actualValueObject.transform.localPosition.x,
            actualPercentage * yToMove + _emptyLocalY,
            _actualValueObject.transform.localPosition.z);
    }
}
