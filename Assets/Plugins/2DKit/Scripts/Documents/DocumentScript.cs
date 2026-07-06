using Kit.Interaction;
using Kit.Saving;
using UnityEngine;

namespace Kit.Documents
{
    public class DocumentScript : MonoBehaviour, ISaveable, IEasilyInteractable
    {
        [SerializeField]
        private string _documentName;
        public string DocumentName => _documentName;

        [SerializeField]
        private Document _document;
        public Document Document => _document;

        [SerializeField]
        private bool _isDisabled;
        public bool IsDisabled => _isDisabled;

        [SerializeField]
        private bool _isHidden;
        public bool IsHidden => _isHidden;

        private bool _hasBeenRead;
        public bool HasBeenRead => _hasBeenRead;

        public delegate void OnDocumentRead(DocumentScript documentScript, bool firstTime);
        public static event OnDocumentRead OnDocumentReadEvent;

        private void Start()
        {
            if (_isHidden)
            {
                gameObject.SetActive(false);
            }
        }

        public void SetHidden(bool isHidden)
        {
            gameObject.SetActive(!isHidden);
            _isHidden = isHidden;
        }

        public void Read()
        {
            OnDocumentReadEvent?.Invoke(this, _hasBeenRead == false);
            _hasBeenRead = true;
        }

        public void Action(InteractorScript interactorScript, KeyEasilyInteractableScript keyEasilyInteractableScript)
        {
            Read();
        }

        public void OnInteractableAreaLeave()
        {
            
        }

        public void OnInteractableAreaEnter()
        {
            
        }

        public void UpdateDocument(Document document)
        {
            _document = document;
        }

        public void Save()
        {
            SaveSystem.SavePrefs.SetBool("Document" + _documentName + "IsDisabled", _isDisabled, sceneSensitive: true);
            SaveSystem.SavePrefs.SetBool("Document" + _documentName + "IsHidden", _isHidden, sceneSensitive: true);
            SaveSystem.SavePrefs.SetBool("Document" + _documentName + "HasBeenRead", _hasBeenRead,
                sceneSensitive: true);
        }

        public void Load()
        {
            _isDisabled = SaveSystem.SavePrefs.GetBool("Document" + _documentName + "IsDisabled", sceneSensitive: true);
            _isHidden = SaveSystem.SavePrefs.GetBool("Document" + _documentName + "IsHidden", sceneSensitive: true);
            _hasBeenRead =
                SaveSystem.SavePrefs.GetBool("Document" + _documentName + "HasBeenRead", sceneSensitive: true);
        }
    }
}