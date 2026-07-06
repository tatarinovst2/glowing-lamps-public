using System;
using UnityEngine;
using UnityEngine.UI;

public class UILockPickingRowScript : MonoBehaviour
{
    [SerializeField]
    private Image _driverPinImage;
    public Image DriverPinImage => _driverPinImage;
    [SerializeField]
    private Image _keyPinImage;
    public Image KeyPinImage => _keyPinImage;

    private bool _isSet;
    public bool IsSet => _isSet;

    public void Set()
    {
        _isSet = true;
    }

    public void Reset()
    {
        _isSet = false;
    }
}
