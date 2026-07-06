using Kit.Settings;
using UnityEngine;
using TMPro;

namespace Kit.UI
{
    [DefaultExecutionOrder(-100)]
    public class UITextSizeScalerScript : MonoBehaviour
    {
        [SerializeField]
        private float _scale = 1f;

        private TextMeshProUGUI _textMeshPro;

        private void Awake()
        {
            _textMeshPro = GetComponent<TextMeshProUGUI>();
            UpdateFontSize();

            SettingsScript.OnSettingsAppliedEvent += UpdateFontSize;
        }

        private void OnDestroy()
        {
            SettingsScript.OnSettingsAppliedEvent -= UpdateFontSize;
        }

        private void UpdateFontSize()
        {
            _textMeshPro.fontSize = Screen.height % 540 == 0 ? 50 * _scale : 45 * _scale;
        }
    }
}
