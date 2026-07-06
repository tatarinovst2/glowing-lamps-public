using System;
using UnityEngine;

public class BlockActivityPresenterScript : MonoBehaviour
{
    [SerializeField]
    private Sprite _brokenBlockSprite;
    [SerializeField]
    private Sprite _normalBlockSprite;
    private SpriteRenderer _spriteRenderer;

    private float _percentage = 1f;
    private float _showBlockPercentage = 0.4f;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();

        NoWeaponCombatPlayerScript.OnBlockTimeChangedEvent += OnBlockTimeChanged;
    }

    private void OnDestroy()
    {
        NoWeaponCombatPlayerScript.OnBlockTimeChangedEvent -= OnBlockTimeChanged;
    }

    private Color GetBlockColor()
    {
        if (_percentage > 0.7f)
        {
            return Color.blue;
        }

        if (_percentage > 0.5f)
        {
            // Light blue
            return new Color(0.5f, 0.5f, 1.0f);
        }
        if (_percentage > 0.3f)
        {
            return Color.yellow;
            
        }

        if (_percentage > 0.15f)
        {
            // Orange
            return new Color(1.0f, 0.5f, 0.0f);
        }

        return Color.red;
    }

    private void OnBlockTimeChanged(float blockTime, float percentage)
    {
        _percentage = percentage;

        if (percentage > _showBlockPercentage)
        {
            _spriteRenderer.enabled = false;
        }
        else
        {
            _spriteRenderer.enabled = true;

            if (_percentage <= 0f)
            {
                _spriteRenderer.color = Color.white;
                _spriteRenderer.sprite = _brokenBlockSprite;
                return;
            }

            _spriteRenderer.color = GetBlockColor();
            _spriteRenderer.sprite = _normalBlockSprite;
        }
    }
}
