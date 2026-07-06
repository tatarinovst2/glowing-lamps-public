using UnityEngine;

public class CommandPanelDeskScript : MonoBehaviour
{
    [SerializeField]
    private VerticalInputMoverScript _upMoverScript;
    [SerializeField]
    private VerticalInputMoverScript _downMoverScript;

    [SerializeField]
    private float _sensitivity = 0.5f;
    [SerializeField]
    private bool _inverted;

    public delegate void OnCommandPanelDeskMoved(float value);
    public OnCommandPanelDeskMoved OnCommandPanelDeskMovedEvent;

    private void Start()
    {
        if (_inverted)
        {
            _upMoverScript.OnVerticalInputMovedEvent += OnDownMoved;
            _downMoverScript.OnVerticalInputMovedEvent += OnUpMoved;
            return;
        }

        _upMoverScript.OnVerticalInputMovedEvent += OnUpMoved;
        _downMoverScript.OnVerticalInputMovedEvent += OnDownMoved;
    }

    private void OnDestroy()
    {
        if (_inverted)
        {
            _upMoverScript.OnVerticalInputMovedEvent -= OnDownMoved;
            _downMoverScript.OnVerticalInputMovedEvent -= OnUpMoved;
            return;
        }

        _upMoverScript.OnVerticalInputMovedEvent -= OnUpMoved;
        _downMoverScript.OnVerticalInputMovedEvent -= OnDownMoved;
    }

    private void OnUpMoved()
    {
        OnCommandPanelDeskMovedEvent?.Invoke(_sensitivity * Time.deltaTime);
    }

    private void OnDownMoved()
    {
        OnCommandPanelDeskMovedEvent?.Invoke(-_sensitivity * Time.deltaTime);
    }
}
