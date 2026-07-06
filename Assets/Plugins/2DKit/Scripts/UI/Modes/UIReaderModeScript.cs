using UnityEngine;
using Kit.Documents;

namespace Kit.UI
{
    public class UIReaderModeScript : UIModeScript
    {
        [SerializeField]
        private UIReaderScript _uiReaderScript;

        private void Awake()
        {
            DocumentScript.OnDocumentReadEvent += Activate;
            UIReaderScript.OnReaderQuitEvent += Deactivate;
        }

        private void OnDestroy()
        {
            DocumentScript.OnDocumentReadEvent -= Activate;
            UIReaderScript.OnReaderQuitEvent -= Deactivate;
        }

        private void Activate(DocumentScript documentScript, bool firstTime)
        {
            _uiReaderScript.SetDocument(documentScript.Document);
            UIScript.Instance.ActivateUIMode(this);
        }

        private void Deactivate()
        {
            UIScript.Instance.DeactivateUIMode(this);
        }

        public override void OnActivate()
        {
            _uiReaderScript.SetActive(true);
        }

        public override void OnDeactivate()
        {
            _uiReaderScript.SetActive(false);
        }

        public override void OnCache()
        {
            _uiReaderScript.enabled = false;
        }

        public override void OnUseCached()
        {
            _uiReaderScript.enabled = true;
        }
    }
}
