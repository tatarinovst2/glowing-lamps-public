using System;
using Kit.Messages;
using Kit.UI;
using TMPro;
using UnityEngine;

public class UILevelLabelScript : MonoBehaviour
{
    private static UILevelLabelScript _instance;
    public static UILevelLabelScript Instance => _instance;

    [SerializeField]
    private float _timeToShow = 5f;
    [SerializeField]
    private UIMessagePresenterScript _messagePresenterScript;

    private float _timer;

    private void Awake()
    {
        _instance = this;
    }

    private void OnDestroy()
    {
        _instance = null;
    }

    public void Show(Message message)
    {
        _messagePresenterScript.Show();
        _messagePresenterScript.SetTextData(message.TextData);
    }

    private void Update()
    {
        if (_messagePresenterScript.UITransparencyScript.IsShowed)
        {
            _timer += Time.deltaTime;

            if (_timer >= _timeToShow)
            {
                _messagePresenterScript.Hide();
            }
        }
    }
}
