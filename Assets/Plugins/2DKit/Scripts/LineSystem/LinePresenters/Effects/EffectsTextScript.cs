using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Kit.Lines
{
    [DefaultExecutionOrder(1000)]
    public class EffectsTextScript : MonoBehaviour
    {
        private AppearingTextScript _appearingTextScript;
        private List<TextPresenterEffectSpan> _effectSpans = new();

        private void Start()
        {
            _appearingTextScript = GetComponent<AppearingTextScript>();

            if (_appearingTextScript != null)
            {
                _appearingTextScript.OnNewCharactersShownEvent += OnNewCharactersShown;
            }
        }

        private void OnDestroy()
        {
            if (_appearingTextScript != null)
            {
                _appearingTextScript.OnNewCharactersShownEvent -= OnNewCharactersShown;
            }
        }

        public string Preprocess(string rawText)
        {
            return Preprocess(rawText, out _effectSpans);
        }

        public static string Preprocess(string rawText, out List<TextPresenterEffectSpan> effectSpans)
        {
            effectSpans = new List<TextPresenterEffectSpan>();

            if (LineSystem.Instance == null)
            {
                Debug.LogError("LineSystem instance not found.");
                return rawText;
            }

            Stack<(TextPresenterEffect effect, int startIndex, string value)> effectStack = new();

            string cleanedText = "";
            int cleanedTextIndex = 0;

            for (int i = 0; i < rawText.Length;)
            {
                if (rawText[i] == '{') // Start of an effect marker
                {
                    int closeBracketIndex = rawText.IndexOf('}', i);
                    if (closeBracketIndex == -1)
                    {
                        Debug.LogError("Unmatched '{' in text.");
                        break; // Unmatched '{', exit early
                    }

                    string effectTag = rawText.Substring(i + 1, closeBracketIndex - i - 1);
                    bool isClosingTag = effectTag.StartsWith('/');
                    string effectName = isClosingTag ? effectTag.Substring(1) : effectTag;
                    string value = "";

                    if (!isClosingTag && effectTag.Contains("="))
                    {
                        var parts = effectTag.Split(new char[] { '=' }, 2);
                        effectName = parts[0];
                        value = parts[1];
                    }

                    TextPresenterEffect foundEffect = LineSystem.Instance.LinePresenterEffects.Find(
                        e => string.Equals(e.Name, effectName, StringComparison.CurrentCultureIgnoreCase));

                    if (foundEffect == null)
                    {
                        Debug.LogError($"Effect '{effectName}' not found in the list of effects.");
                        i = closeBracketIndex + 1; // Move past the closing '}'
                        continue;
                    }

                    if (!isClosingTag && foundEffect.HasDefaultValue && value == "")
                    {
                        value = foundEffect.DefaultValue;
                    }

                    if (foundEffect != null)
                    {
                        if (isClosingTag)
                        {
                            if (effectStack.Count > 0 && effectStack.Peek().effect == foundEffect)
                            {
                                var (effect, startIndex, value1) = effectStack.Pop();
                                effectSpans.Add(new TextPresenterEffectSpan(effect, startIndex, cleanedTextIndex, value1));
                            }
                            else
                            {
                                Debug.LogError($"Unmatched closing tag for effect '{effectName}' at position {i}.");
                            }
                        }
                        else // Opening tag
                        {
                            if (foundEffect.RequireValue && value == "")
                            {
                                Debug.LogError($"Effect '{effectName}' requires a value but none was provided.");
                            }
                            else if (!foundEffect.MustBeClosed)
                            {
                                effectSpans.Add(new TextPresenterEffectSpan(foundEffect, cleanedTextIndex, cleanedTextIndex, value)); // For immediate effects, start and end index will be the same
                            }
                            else
                            {
                                effectStack.Push((foundEffect, cleanedTextIndex, value));
                            }
                        }
                    }

                    i = closeBracketIndex + 1; // Move past the closing '}'
                }
                else if (rawText[i] == '<') // Do not update cleanedTextIndex for rich text tags
                {
                    int closeBracketIndex = rawText.IndexOf('>', i);
                    if (closeBracketIndex == -1)
                    {
                        Debug.LogError("Unmatched '<' in text.");
                        break; // Unmatched '<', exit early
                    }

                    cleanedText += rawText.Substring(i, closeBracketIndex - i + 1);
                    i = closeBracketIndex + 1;
                }
                else // Regular character
                {
                    cleanedText += rawText[i];
                    cleanedTextIndex++;
                    i++;
                }
            }

            return cleanedText;
        }

        private void OnNewCharactersShown(int currentVisibleCharactersAmount, int previousVisibleCharactersAmount)
        {
            if (_appearingTextScript == null)
            {
                return;
            }

            foreach (TextPresenterEffectSpan effectSpan in _effectSpans)
            {
                if (effectSpan.StartIndex >= previousVisibleCharactersAmount && effectSpan.StartIndex < currentVisibleCharactersAmount)
                {
                    if (effectSpan.Applied == false)
                    {
                        effectSpan.ApplyEffect(_appearingTextScript);
                    }
                }

                if (effectSpan.EndIndex >= previousVisibleCharactersAmount && effectSpan.EndIndex < currentVisibleCharactersAmount)
                {
                    if (effectSpan.Applied)
                    {
                        effectSpan.RemoveEffect(_appearingTextScript);
                    }
                }
            }
        }

        private Vector3[] GetOriginalVertices(TMP_Text textComponent)
        {
            List<Vector3> originalVertices = new();

            TMP_TextInfo textInfo = textComponent.textInfo;

            for (int m = 0; m < textInfo.meshInfo.Length; m++)
            {
                originalVertices.AddRange(textInfo.meshInfo[m].vertices);
            }

            return originalVertices.ToArray();
        }

        private void LateUpdate()
        {
            if (_effectSpans.Count == 0)
            {
                return;
            }

            TMP_Text textComponent;

            if (_appearingTextScript != null)
            {
                textComponent = _appearingTextScript.TextMeshPro;

                if (textComponent == null)
                {
                    textComponent = _appearingTextScript.TextMeshProUI;
                }
            }
            else
            {
                textComponent = GetComponent<TMP_Text>();
            }

            textComponent.ForceMeshUpdate();

            Vector3[] originalVertices = GetOriginalVertices(textComponent);

            if (_appearingTextScript != null)
            {
                foreach (TextPresenterEffectSpan effectSpan in _effectSpans)
                {
                    if (effectSpan.StartIndex <= _appearingTextScript.CurrentVisibleCharactersAmount)
                    {
                        effectSpan.UpdateEffect(textComponent, originalVertices);
                    }
                }
            }
            else
            {
                foreach (TextPresenterEffectSpan effectSpan in _effectSpans)
                {
                    effectSpan.UpdateEffect(textComponent, originalVertices);
                }
            }

            textComponent.UpdateVertexData(TMP_VertexDataUpdateFlags.All);
        }
    }
}
