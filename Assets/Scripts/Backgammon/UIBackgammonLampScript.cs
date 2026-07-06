using System;
using UnityEngine;
using UnityEngine.UI;

namespace Backgammon
{
    public class UIBackgammonLampScript : MonoBehaviour
    {
        [SerializeField]
        private BackgammonPlayer _backgammonPlayer;
        [SerializeField]
        private Sprite _enabledSprite;
        [SerializeField]
        private Sprite _disabledSprite;

        private Image _image;

        private void Awake()
        {
            _image = GetComponent<Image>();

            _image.sprite = _disabledSprite;

            UIBackgammonScript.OnNewTurnEvent += OnNewTurn;
        }

        private void OnNewTurn(BackgammonPlayer backgammonPlayer)
        {
            _image.sprite = backgammonPlayer == _backgammonPlayer ? _enabledSprite : _disabledSprite;
        }

        private void OnDestroy()
        {
            UIBackgammonScript.OnNewTurnEvent -= OnNewTurn;
        }
    }
}