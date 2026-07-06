using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowingObjectPresenterScript : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void LateUpdate()
    {
        if (Kit.Weapons.WeaponsSystem.Instance.CurrentWeaponScript != null &&
            Kit.Weapons.WeaponsSystem.Instance.CurrentWeaponScript is RangedWeaponScript)
        {
            RangedWeaponScript rangedWeaponScript =
                (RangedWeaponScript)Kit.Weapons.WeaponsSystem.Instance.CurrentWeaponScript;

            if (rangedWeaponScript.ThrowingObjectPresenterSprite == null)
            {
                _spriteRenderer.enabled = false;
                return;
            }
            
            _spriteRenderer.enabled = true;
            _spriteRenderer.sprite = rangedWeaponScript.ThrowingObjectPresenterSprite;
        }
        else
        {
            _spriteRenderer.enabled = false;
        }

        if (transform.lossyScale.x < 0f)
        {
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
    }
}
