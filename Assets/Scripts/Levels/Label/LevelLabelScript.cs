using System;
using Kit.Messages;
using Kit.Saving;
using UnityEngine;

public class LevelLabelScript : MonoBehaviour, ISaveable
{
    [SerializeField]
    private Message _levelNameMessage;

    private bool _activated;

    private bool _isInside;
    private float _timeInside;
    private float _timeToActivate = 1f;

    public delegate void OnLevelLabelActivated();
    public static event OnLevelLabelActivated OnLevelLabelActivatedEvent;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (_activated)
        {
            return;
        }

        if (other.gameObject.GetComponent<PlayerScript>())
        {
            _isInside = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<PlayerScript>())
        {
            _timeInside = 0f;
            _isInside = false;
        }
    }

    private void Update()
    {
        if (_activated)
        {
            return;
        }

        if (_isInside)
        {
            _timeInside += Time.deltaTime;

            if (_timeInside >= _timeToActivate)
            {
                _activated = true;
                UILevelLabelScript.Instance.Show(_levelNameMessage);
                OnLevelLabelActivatedEvent?.Invoke();
            }
        }
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("LevelLabelActivated", _activated, sceneSensitive: true);
    }

    public void Load()
    {
        _activated = SaveSystem.SavePrefs.GetBool("LevelLabelActivated", sceneSensitive: true);
    }
}
