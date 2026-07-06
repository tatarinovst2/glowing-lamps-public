using System.Collections.Generic;
using UnityEngine;
using Kit.Saving;
using Kit.UI;

namespace Kit.UI
{
    public class TutorialSystem : MonoBehaviour, ISaveable
    {
        private static TutorialSystem _instance;
        public static TutorialSystem Instance => _instance;

        [SerializeField] private List<Tutorial> _tutorials = new();

        private CustomPrefs _tutorialsCustomPrefs;
        public CustomPrefs TutorialsCustomPrefs => _tutorialsCustomPrefs;

        private void Awake()
        {
            _instance = this;

            _tutorialsCustomPrefs = new CustomPrefs("/Kit/Tutorials.txt");
        }

        public void ShowTutorial(string tutorialName)
        {
            foreach (Tutorial tutorial in _tutorials)
            {
                if (tutorial.Name == tutorialName)
                {
                    ShowTutorial(tutorial);
                    return;
                }
            }
        }

        public void ShowTutorial(Tutorial tutorial)
        {
            UITutorialPresenterControllerScript.Instance.ShowTutorial(tutorial);
        }

        private void OnDestroy()
        {
            _instance = null;
        }

        public void Save()
        {
            foreach (Tutorial tutorial in _tutorials)
            {
                tutorial.Save();
            }

            _tutorialsCustomPrefs.Flush();
        }

        public void Load()
        {
            foreach (Tutorial tutorial in _tutorials)
            {
                tutorial.Load();
            }
        }
    }
}