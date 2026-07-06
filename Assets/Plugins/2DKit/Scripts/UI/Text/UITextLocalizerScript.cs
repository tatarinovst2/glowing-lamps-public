using UnityEngine;
using TMPro;
using Kit.Localization;
using UnityEngine.Serialization;

namespace Kit.UI
{
    public class UITextLocalizerScript : MonoBehaviour
    {
        private TextMeshProUGUI _textMesh;

        [FormerlySerializedAs("textData")]
        [SerializeField]
        private TextData _textData;

        private void Update() //TODO: Optimize!
        {
            if (_textMesh == false)
            {
                _textMesh = gameObject.GetComponent<TextMeshProUGUI>();
            }

            _textMesh.text = _textData.StringForCurrentLanguage();
        }
    }
}
