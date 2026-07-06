using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class RodPowerPlantScript : MonoBehaviour
{
    private static RodPowerPlantScript _instance;
    public static RodPowerPlantScript Instance => _instance;

    [SerializeField]
    private List<RodControls> _rodControls;
    [SerializeField]
    private NumberPanelScript _generalPowerNumberPanelScript;

    [Header("Base values")]
    [SerializeField]
    private float _maxTemp = 1000f; // Maximum allowable temperature before automatic shutdown (in Kelvin)
    public float MaxTemp => _maxTemp;

    [SerializeField]
    private float _waterTemperture = 300f; // Temperature of the water in the reactor (in Kelvin)
    public float WaterTemperature => _waterTemperture;

    [SerializeField]
    private float _updateSpeed = 1f; // Determines how quickly the power plant and temperature update
    public float UpdateSpeed => _updateSpeed;

    [SerializeField]
    private bool _enablePowerSmoothing = true;
    public bool EnablePowerSmoothing => _enablePowerSmoothing;

    [Header("Multipliers")]
    [SerializeField]
    private float _maxPowerProduction = 1100f; // Determines how much fuel contributes to power
    public float MaxPowerProduction => _maxPowerProduction;

    [SerializeField]
    private float _baseInsertionTemperatureEffectFactor = 0.2f; // Determines how much insertion's base temperature affects the real temperature
    public float BaseInsertionTemperatureEffectFactor => _baseInsertionTemperatureEffectFactor;

    [SerializeField]
    private float _heatingFactor = 1f; // Determines how quickly power increases temperature
    public float HeatingFactor => _heatingFactor;

    [SerializeField]
    private float _coolingEffectOnPowerFactor = 1f; // Determines cooling efficiency
    public float CoolingEffectOnPowerFactor => _coolingEffectOnPowerFactor;

    [SerializeField]
    private float _lowTemperatureCoolingEffectOnPowerFactor = 2f; // Determines cooling efficiency at low temperatures
    public float LowTemperatureCoolingEffectOnPowerFactor => _lowTemperatureCoolingEffectOnPowerFactor;

    [SerializeField]
    private float _coolingByWaterFactor = 1f; // Determines cooling efficiency
    public float CoolingByWaterFactor => _coolingByWaterFactor;

    [SerializeField]
    private float _dissipationRate = 0.1f; // Rate at which temperature dissipates towards base temperature
    public float DissipationRate => _dissipationRate;

    [FormerlySerializedAs("_coolingExponent")]
    [Header("Non-linearity factors")]
    [SerializeField]
    private float _coolingEffectOnPowerExponent = 3f; // Higher exponent for more non-linearity
    public float CoolingEffectOnPowerExponent => _coolingEffectOnPowerExponent;

    [SerializeField]
    private float _lowTemperatureCoolingEffectOnPowerExponent = 2f; // Exponent for low temperature effect on power
    public float LowTemperatureCoolingEffectOnPowerExponent => _lowTemperatureCoolingEffectOnPowerExponent;

    [SerializeField]
    private float _dissipationExponent = 2f; // Exponent for heat dissipation
    public float DissipationExponent => _dissipationExponent;

    [SerializeField]
    private AudioSource _shutdownAudioSource;
    public AudioSource ShutdownAudioSource => _shutdownAudioSource;

    private int ActiveRodCount
    {
        get
        {
            int count = 0;

            foreach (RodControls rodControls in _rodControls)
            {
                if (rodControls.Rod.Insertion > rodControls.Rod.MinInsertionPercentageToProducePower)
                {
                    count++;
                }
            }

            return count;
        }
    }

    private int _rodsInEmergencyShutdown;
    public int RodsInEmergencyShutdown => _rodsInEmergencyShutdown;

    public void AddRodToEmergencyShutdown()
    {
        if (_rodsInEmergencyShutdown == 0)
        {
            _shutdownAudioSource.Play();
        }

        _rodsInEmergencyShutdown++;
    }

    public void RemoveRodFromEmergencyShutdown()
    {
        if (_rodsInEmergencyShutdown == 1)
        {
            _shutdownAudioSource.Stop();
        }

        _rodsInEmergencyShutdown--;
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else
        {
            Debug.LogError("RodPowerPlantScript already exists!");
            Destroy(this);
        }
    }

    private void Start()
    {
        foreach (RodControls rodControls in _rodControls)
        {
            rodControls.Configure();
        }
    }

    private void OnDestroy()
    {
        foreach (RodControls rodControls in _rodControls)
        {
            rodControls.Deconfigure();
        }

        if (_instance == this)
        {
            _instance = null;
        }
    }

    public float CalculatePowerScalingFactor()
    {
        int activeRodCount = ActiveRodCount;

        if (activeRodCount <= 0)
        {
            return 1f; // Default scaling if no active rods
        }

        float scalingFactor = 1f; // Base scaling for the first rod

        for (int i = 1; i < activeRodCount; i++)
        {
            float additionalFactor = 0.9f - 0.1f * (i - 1);
            additionalFactor = Mathf.Max(additionalFactor, 0.1f); // Ensure a minimum addition
            scalingFactor += additionalFactor;
        }

        return scalingFactor / activeRodCount;
    }

    private void Update()
    {
        foreach (RodControls rodControls in _rodControls)
        {
            rodControls.OuterUpdate();
        }

        float totalPower = 0f;

        foreach (RodControls rodControls in _rodControls)
        {
            totalPower += rodControls.Rod.Power;
        }

        _generalPowerNumberPanelScript.SetNumber((int)totalPower);
    }
}
