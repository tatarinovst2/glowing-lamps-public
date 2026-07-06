using System.Collections;
using Kit.Items;
using Kit.Messages;
using Kit.Saving;
using Kit.UI;
using UnityEngine;

public class PonziSchemeBondScript : MonoBehaviour, ISaveable
{
    [SerializeField, Tooltip("Interval in minutes between dividend payouts.")]
    private float _dividendIntervalMinutes = 3f;
    [SerializeField, Tooltip("Lower bound of the dividend amount (in rubles).")]
    private int _dividendLowerBound = 2;
    [SerializeField, Tooltip("Upper bound of the dividend amount (in rubles).")]
    private int _dividendUpperBound = 6;
    [SerializeField, Tooltip("Increment in collapse probability after each paid dividend.")]
    private float _collapseProbabilityIncrement = 0.001f;
    [SerializeField, Tooltip("Number of initial dividend payouts that have no collapse chance.")]
    private int _freeDividends = 2;

    private float _currentCollapseProbability = 0f;
    private int _totalDividendsAdded = 0;
    private bool _schemeActive = true;

    [SerializeField]
    private Message _collapseMessage;

    private void Awake()
    {
        if (_collapseMessage == null)
        {
            Debug.LogError("Collapse message is not assigned in PonziSchemeBondScript.");
        }
    }

    private void Start()
    {
        StartCoroutine(DividendRoutine());
    }

    private IEnumerator DividendRoutine()
    {
        float intervalSeconds = _dividendIntervalMinutes * 60f;

        while (_schemeActive)
        {
            yield return new WaitForSeconds(intervalSeconds);

            if (ArtifactSystem.Instance.IsArtifactEquipped(ArtifactNames.VSCHSMBond))
            {
                int dividend = GenerateUniformDividend(_dividendLowerBound, _dividendUpperBound);
                _totalDividendsAdded += dividend;

                ItemSystem.Instance.TryAddItem(ItemType.Money, dividend);

                if (_freeDividends > 0)
                {
                    _freeDividends -= 1;
                }
                else
                {
                    _currentCollapseProbability += _collapseProbabilityIncrement;
                }

                if (_freeDividends <= 0 && Random.value < _currentCollapseProbability)
                {
                    _schemeActive = false;

                    int collapseCost = _totalDividendsAdded * 2;

                    ItemSystem.Instance.ForceUseItem(ItemType.Money, collapseCost);
                    UIMessagePresenterControllerScript.Instance.ShowMessage(_collapseMessage);
                }
            }
        }
    }

    private int GenerateUniformDividend(int lowerBound, int upperBound)
    {
        return Random.Range(lowerBound, upperBound + 1);
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetInt("PonziSchemeBond" + "TotalDividendsAdded", _totalDividendsAdded);
        SaveSystem.SavePrefs.SetFloat("PonziSchemeBond" + "CurrentCollapseProbability", _currentCollapseProbability);
        SaveSystem.SavePrefs.SetInt("PonziSchemeBond" + "FreeDividends", _freeDividends);
        SaveSystem.SavePrefs.SetInt("PonziSchemeBond" + "SchemeActive", _schemeActive ? 1 : 0);
    }

    public void Load()
    {
        _totalDividendsAdded = SaveSystem.SavePrefs.GetInt("PonziSchemeBond" + "TotalDividendsAdded", 0);
        _currentCollapseProbability = SaveSystem.SavePrefs.GetFloat("PonziSchemeBond" + "CurrentCollapseProbability", 0f);
        _freeDividends = SaveSystem.SavePrefs.GetInt("PonziSchemeBond" + "FreeDividends", 2);
        _schemeActive = SaveSystem.SavePrefs.GetInt("PonziSchemeBond" + "SchemeActive", 1) == 1;
    }
}
