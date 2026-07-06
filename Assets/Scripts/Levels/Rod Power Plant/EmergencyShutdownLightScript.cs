using FunkyCode;
using UnityEngine;

public class EmergencyShutdownLightScript : MonoBehaviour
{
    [SerializeField]
    private Light2D _lightSource;
    public Light2D LightSource => _lightSource;

    [SerializeField]
    private Sprite _lightOnSprite;
    [SerializeField]
    private Sprite _lightOffSprite;

    private LightSinusoidalFlickerScript _lightSinusoidalFlickerScript;
    private SpriteRenderer _spriteRenderer;

    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _lightSinusoidalFlickerScript = _lightSource.GetComponent<LightSinusoidalFlickerScript>();
    }

    public void TurnOff()
    {
        _lightSource.enabled = false;

        if (_lightSinusoidalFlickerScript != null)
        {
            _lightSinusoidalFlickerScript.enabled = false;
        }

        if (_lightOffSprite != null)
        {
            _spriteRenderer.sprite = _lightOffSprite;
        }
    }

    public void TurnOn()
    {
        _lightSource.enabled = true;

        if (_lightSinusoidalFlickerScript != null)
        {
            _lightSinusoidalFlickerScript.enabled = true;
        }

        if (_lightOnSprite != null)
        {
            _spriteRenderer.sprite = _lightOnSprite;
        }
    }
}
