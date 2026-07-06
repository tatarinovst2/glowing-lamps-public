using System;
using Kit.Effects;
using Kit.Localization;
using Kit.Text;
using UnityEngine;

public class TranslationTextScript : MonoBehaviour
{
    [SerializeField]
    private Translation _translation;
    // [SerializeField]
    // private GameObject _textObjectPrefab;

    [SerializeField]
    private bool _applyFloatEffect;
    [SerializeField]
    private bool _applyJiggleEffect;

    [SerializeField]
    private TextPresenterScript _textPresenter;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerScript _) && LocalizationSystem.Instance.CurrentLanguage.LanguageCode != "RUS")
        // if (other.TryGetComponent(out PlayerScript _))
        {
            // _textPresenter = Instantiate(_textObjectPrefab, transform.position + new Vector3(0f, 0.5f, 0f), Quaternion.identity).GetComponent<TextPresenterScript>();
            _textPresenter.SetTextData(_translation.TextData);
            _textPresenter.Show();

            StaticEffectsTextScript staticEffectsTextScript = _textPresenter.TextMesh.GetComponent<StaticEffectsTextScript>();
            staticEffectsTextScript.Configure(_applyFloatEffect, _applyJiggleEffect);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerScript _))
        {
            if (_textPresenter != null)
            {
                _textPresenter.Hide();
            }
        }
    }
}
