using UnityEngine;
using UnityEngine.Serialization;

public class ShadowScript : MonoBehaviour
{
    [FormerlySerializedAs("parentLightScript")]
    [SerializeField]
    private LightScript _parentLightScript;
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        if (_parentLightScript != null)
        {
            _parentLightScript.OnIsShiningChangedEvent += OnIsShiningChanged;
            OnIsShiningChanged(_parentLightScript.IsShining);
        }
    }

    private void OnDisable()
    {
        if (_parentLightScript)
        {
            _parentLightScript.OnIsShiningChangedEvent -= OnIsShiningChanged;
        }
    }

    public void SetParentLightScript(LightScript parentLightScript)
    {
        _parentLightScript = parentLightScript;
    }

    private void OnIsShiningChanged(bool isShining)
    {
        if (isShining)
        {
            _spriteRenderer.enabled = true;
        }
        else
        {
            _spriteRenderer.enabled = false;
        }
    }
}
