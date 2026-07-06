using System;
using System.Collections;
using Kit.Saving;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kit.UI
{
    public class SavedIconScript : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI _textMeshProUGUI;
        [SerializeField]
        private Image _backgroundImage;
        
        private void Awake()
        {
            if (_textMeshProUGUI == null)
            {
                Debug.LogError("Error - no TextMeshProUGUI found");
            }
            
            if (_backgroundImage == null)
            {
                Debug.LogError("Error - no Image found");
            }
            
            SaveSystem.OnSaveCreatedEvent += OnSaveCreated;
        }

        private void OnSaveCreated(bool shouldLoad)
        {
            if (shouldLoad)
            {
                StartCoroutine(ShowCoroutine());
            }
        }

        private IEnumerator ShowCoroutine()
        {
            _textMeshProUGUI.enabled = true;
            _backgroundImage.enabled = true;
            _textMeshProUGUI.gameObject.SetActive(true);
            _backgroundImage.gameObject.SetActive(true);
            
            // Fade in text and image
            float time = 0f;
            while (time < 1f)
            {
                time += Time.deltaTime;
                _textMeshProUGUI.color = new Color(_textMeshProUGUI.color.r, _textMeshProUGUI.color.g, _textMeshProUGUI.color.b, time);
                _backgroundImage.color = new Color(_backgroundImage.color.r, _backgroundImage.color.g, _backgroundImage.color.b, time);
                yield return null;
            }
            
            // Wait a bit
            yield return new WaitForSeconds(1f);
            
            // Fade out text and image
            time = 1f;
            while (time > 0f)
            {
                time -= Time.deltaTime;
                _textMeshProUGUI.color = new Color(_textMeshProUGUI.color.r, _textMeshProUGUI.color.g, _textMeshProUGUI.color.b, time);
                _backgroundImage.color = new Color(_backgroundImage.color.r, _backgroundImage.color.g, _backgroundImage.color.b, time);
                yield return null;
            }
            
            _textMeshProUGUI.gameObject.SetActive(false);
            _backgroundImage.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            SaveSystem.OnSaveCreatedEvent -= OnSaveCreated;
        }
    }
}