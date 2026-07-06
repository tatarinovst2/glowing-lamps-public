using UnityEngine;
using Kit.Localization;

namespace Kit.UI
{
    [CreateAssetMenu(menuName = "Tutorial")]
    [System.Serializable]
    public class Tutorial : ScriptableObject
    {
        [SerializeField] private string _name;
        public string Name => _name;

        [SerializeField] private string _imagesDirectoryPath;
        public string ImagesDirectoryPath => _imagesDirectoryPath;

        [SerializeField] private TextData _textData;
        public TextData TextData => _textData;

        private bool _isCompleted;
        public bool IsCompleted => _isCompleted;

        public void Complete()
        {
            _isCompleted = true;

            TutorialSystem.Instance.Save();
        }

        public void Save()
        {
            TutorialSystem.Instance.TutorialsCustomPrefs.SetBool(_name, _isCompleted);
        }

        public void Load()
        {
            _isCompleted = TutorialSystem.Instance.TutorialsCustomPrefs.GetBool(_name, false);
        }
    }
}