using System;
using System.Collections.Generic;
using Kit.Lines;
using TMPro;
using UnityEngine;

namespace Kit.Effects
{
    [DefaultExecutionOrder(1000)]
    public class StaticEffectsTextScript : MonoBehaviour
    {
        [SerializeField]
        private bool _applyFloatEffect;
        [SerializeField]
        private bool _applyJiggleEffect;

        private TMP_Text _textComponent;
        private Vector3[] _originalVertices;

        private List<TextPresenterEffectSpan> _textPresenterEffectSpans = new();

        private void Awake()
        {
            _textComponent = GetComponent<TMP_Text>();
        }

        private void Start()
        {
            Configure(_applyFloatEffect, _applyJiggleEffect);
        }

        public void Configure(bool applyFloatEffect, bool applyJiggleEffect)
        {
            if (applyFloatEffect)
            {
                TextPresenterEffect effect = LineSystem.Instance.LinePresenterEffects.Find(e => e.GetType() == typeof(FloatTextPresenterEffect));
                _textPresenterEffectSpans.Add(new TextPresenterEffectSpan(effect, 0, _textComponent.text.Length, "0.01"));
            }

            if (applyJiggleEffect)
            {
                TextPresenterEffect effect = LineSystem.Instance.LinePresenterEffects.Find(e => e.GetType() == typeof(JiggleTextPresenterEffect));
                _textPresenterEffectSpans.Add(new TextPresenterEffectSpan(effect, 0, _textComponent.text.Length, "0.01"));
            }
        }

        private Vector3[] GetOriginalVertices(TMP_Text textComponent)
        {
            List<Vector3> originalVertices = new();

            TMP_TextInfo textInfo = textComponent.textInfo;

            for (int m = 0; m < textInfo.meshInfo.Length; m++)
            {
                if (textInfo.meshInfo[m].vertices == null)
                {
                    continue;
                }

                originalVertices.AddRange(textInfo.meshInfo[m].vertices);
            }

            return originalVertices.ToArray();
        }

        private void LateUpdate()
        {
            _textComponent.ForceMeshUpdate();

            Vector3[] originalVertices = GetOriginalVertices(_textComponent);

            foreach (TextPresenterEffectSpan effectSpan in _textPresenterEffectSpans)
            {
                effectSpan.UpdateEffect(_textComponent, originalVertices);
            }

            _textComponent.UpdateVertexData(TMP_VertexDataUpdateFlags.All);
        }
    }
}