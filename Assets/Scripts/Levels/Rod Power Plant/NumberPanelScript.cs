using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class NumberPanelScript : MonoBehaviour, ITextColorable
{
    [SerializeField]
    private List<TMP_Text> _numberTexts;
    [SerializeField]
    private bool _canShowNegativeNumbers;

    private int _currentNumber;
    private int _maxNumberLength;

    public string CurrentText
    {
        get
        {
            StringBuilder stringBuilder = new StringBuilder();

            foreach (TMP_Text numberText in _numberTexts)
            {
                stringBuilder.Append(numberText.text);
            }

            return stringBuilder.ToString();
        }
    }

    public TMP_Text[] TextsToColor => _numberTexts.ToArray();

    private void Start()
    {
        _maxNumberLength = _numberTexts.Count;
    }

    public void SetNumber(int number)
    {
        if (number < 0 && _canShowNegativeNumbers == false)
        {
            Debug.LogError("Can't show negative numbers!");
        }

        _currentNumber = number;
    }

    private void Update()
    {
        int numberToDisplay = _currentNumber;

        if (_currentNumber < 0 && _canShowNegativeNumbers == false)
        {
            if (_maxNumberLength > 0)
            {
                _numberTexts[0].text = "E";
            }

            if (_maxNumberLength > 1)
            {
                for (int i = 1; i < _maxNumberLength; i++)
                {
                    _numberTexts[i].text = "R";
                }
            }

            return;
        }

        for (int i = _maxNumberLength - 1; i >= 0; i--)
        {
            if (i == 0 && numberToDisplay < 0)
            {
                _numberTexts[i].text = "-";
                break;
            }

            if (numberToDisplay == 0)
            {
                _numberTexts[i].text = "0";
                continue;
            }

            int digit = numberToDisplay % 10;
            numberToDisplay /= 10;

            _numberTexts[i].text = digit.ToString();
        }
    }
}
