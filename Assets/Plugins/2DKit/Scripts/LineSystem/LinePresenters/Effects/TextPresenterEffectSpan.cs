using System;
using TMPro;
using UnityEngine;

namespace Kit.Lines
{
    [Serializable]
    public class TextPresenterEffectSpan
    {
        private TextPresenterEffect _textPresenterEffect;
        public TextPresenterEffect TextPresenterEffect => _textPresenterEffect;

        private int _startIndex;
        public int StartIndex => _startIndex;

        private int _endIndex;
        public int EndIndex => _endIndex;

        private string _rawValue;

        private bool _applied;
        public bool Applied => _applied;

        public void ApplyEffect(AppearingTextScript appearingTextScript)
        {
            _textPresenterEffect.ApplyEffect(this, appearingTextScript);
            _applied = true;
        }

        public void UpdateEffect(TMP_Text textComponent, Vector3[] originalVertices)
        {
            _textPresenterEffect.UpdateEffect(this, textComponent, originalVertices);
        }

        public void RemoveEffect(AppearingTextScript appearingTextScript)
        {
            _textPresenterEffect.RemoveEffect(this, appearingTextScript);
        }

        public T GetValue<T>()
        {
            return (T)_textPresenterEffect.GetValue(_rawValue);
        }

        public TextPresenterEffectSpan(TextPresenterEffect textPresenterEffect, int startIndex, int endIndex, string rawValue = "")
        {
            _textPresenterEffect = textPresenterEffect;
            _startIndex = startIndex;
            _endIndex = endIndex;
            _rawValue = rawValue;
        }

        public override string ToString()
        {
            return $"LinePresenterEffectSpan: {TextPresenterEffect}, StartIndex: {StartIndex}, EndIndex: {EndIndex}";
        }
    }
}