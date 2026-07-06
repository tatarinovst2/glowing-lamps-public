using System;
using UnityEngine;

[Serializable]
internal class TemperatureColor
{
    [SerializeField]
    private Color _color = Color.white;
    public Color Color => _color;

    [SerializeField]
    private bool _hasLowerBound;
    public bool HasLowerBound => _hasLowerBound;
    [NaughtyAttributes.DisableIf("_hasLowerBound", false)]
    [SerializeField]
    private float _minTemperature;
    public float MinTemperature => _minTemperature;

    [SerializeField]
    private bool _hasUpperBound;
    public bool HasUpperBound => _hasUpperBound;
    [NaughtyAttributes.DisableIf("_hasUpperBound", false)]
    [SerializeField]
    private float _maxTemperature;
    public float MaxTemperature => _maxTemperature;
}

public class TemperatureColoringScript : MonoBehaviour
{
    [SerializeField]
    private TemperatureColor[] _temperatureColors;
    private ITextColorable _textColorable;

    private void Start()
    {
        _textColorable = GetComponent<ITextColorable>();

        ValidateTemperatureColors();
    }

    private void ValidateTemperatureColors()
    {
        for (int i = 0; i < _temperatureColors.Length; i++)
        {
            TemperatureColor temperatureColor = _temperatureColors[i];

            if (temperatureColor.HasLowerBound == false && temperatureColor.HasUpperBound == false)
            {
                Debug.LogError("Temperature color must have at least one bound for index " + i + "!");
            }

            if (temperatureColor.HasLowerBound && temperatureColor.HasUpperBound)
            {
                if (temperatureColor.MinTemperature >= temperatureColor.MaxTemperature)
                {
                    Debug.LogError("Min temperature must be lower than max temperature for index " + i + "!");
                }
            }

            if (i == 0)
            {
                if (temperatureColor.HasLowerBound)
                {
                    Debug.LogError("First temperature color can't have lower bound!");
                }
            }
            else
            {
                if (temperatureColor.HasLowerBound == false)
                {
                    Debug.LogError("Temperature color must have lower bound for index " + i + "!");
                }
            }

            if (i == _temperatureColors.Length - 1)
            {
                if (temperatureColor.HasUpperBound)
                {
                    Debug.LogError("Last temperature color can't have upper bound!");
                }
            }
            else
            {
                if (temperatureColor.HasUpperBound == false)
                {
                    Debug.LogError("Temperature color must have upper bound for index " + i + "!");
                }
            }
        }
    }

    private float ParseTemperature()
    {
        if (_textColorable.CurrentText.Contains("E"))
        {
            return float.MaxValue;
        }

        return float.Parse(_textColorable.CurrentText);
    }

    private void Update()
    {
        if (_textColorable == null)
        {
            return;
        }

        float temperature = ParseTemperature();

        foreach (TemperatureColor temperatureColor in _temperatureColors)
        {
            if (temperatureColor.HasLowerBound && temperatureColor.HasUpperBound)
            {
                if (temperature >= temperatureColor.MinTemperature && temperature < temperatureColor.MaxTemperature)
                {
                    foreach (var text in _textColorable.TextsToColor)
                    {
                        text.color = temperatureColor.Color;
                    }

                    return;
                }
            }
            else if (temperatureColor.HasLowerBound)
            {
                if (temperature >= temperatureColor.MinTemperature)
                {
                    foreach (var text in _textColorable.TextsToColor)
                    {
                        text.color = temperatureColor.Color;
                    }

                    return;
                }
            }
            else if (temperatureColor.HasUpperBound)
            {
                if (temperature < temperatureColor.MaxTemperature)
                {
                    foreach (var text in _textColorable.TextsToColor)
                    {
                        text.color = temperatureColor.Color;
                    }

                    return;
                }
            }
        }
    }
}
