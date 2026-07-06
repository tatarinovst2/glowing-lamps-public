using System;
using Kit.Saving;
using UnityEngine;

public class GateScript : MonoBehaviour, ISaveable
{
    [SerializeField]
    private int _boomGateTag;
    [SerializeField]
    private ButtonObjectScript _buttonObjectScript;

    private Animator _animator;
    private bool _isGateClosed = true;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Start()
    {
        if (_buttonObjectScript != null)
        {
            _buttonObjectScript.OnButtonPressedEvent += OnButtonPressed;
        }
    }

    private void OnButtonPressed()
    {
        if (_isGateClosed)
        {
            _animator.Play("ToOpened");
            _isGateClosed = false;
        }
        else
        {
            _animator.Play("ToClosed");
            _isGateClosed = true;
        }
    }

    private void OnDestroy()
    {
        if (_buttonObjectScript != null)
        {
            _buttonObjectScript.OnButtonPressedEvent -= OnButtonPressed;
        }
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("Gate" + _boomGateTag + "IsGateClosed", _isGateClosed, sceneSensitive: true);
    }

    public void Load()
    {
        if (SaveSystem.SavePrefs.HasKey("Gate" + _boomGateTag + "IsGateClosed", sceneSensitive: true))
        {
            _isGateClosed = SaveSystem.SavePrefs.GetBool("Gate" + _boomGateTag + "IsGateClosed", true, sceneSensitive: true);

            if (_isGateClosed)
            {
                _animator.Play("Closed");
            }
            else
            {
                _animator.Play("Opened");
            }
        }
    }
}
