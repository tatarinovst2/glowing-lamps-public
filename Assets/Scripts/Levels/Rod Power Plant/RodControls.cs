using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class RodControls
{
    private Rod _rod = new();
    public Rod Rod => _rod;

    [SerializeField]
    private CommandPanelDeskScript _insertionCommandPanelDeskScript;
    public CommandPanelDeskScript InsertionCommandPanelDeskScript => _insertionCommandPanelDeskScript;
    [SerializeField]
    private CommandPanelDeskScript _fuelCommandPanelDeskScript;
    public CommandPanelDeskScript FuelCommandPanelDeskScript => _fuelCommandPanelDeskScript;
    [SerializeField]
    private CommandPanelDeskScript _coolingCommandPanelDeskScript;
    public CommandPanelDeskScript CoolingCommandPanelDeskScript => _coolingCommandPanelDeskScript;

    [SerializeField]
    private RodParameterDisplayScript _insertionParameterDisplayScript;
    public RodParameterDisplayScript InsertionParameterDisplayScript => _insertionParameterDisplayScript;
    [SerializeField]
    private RodParameterDisplayScript _fuelParameterDisplayScript;
    public RodParameterDisplayScript FuelParameterDisplayScript => _fuelParameterDisplayScript;
    [SerializeField]
    private RodParameterDisplayScript _coolingParameterDisplayScript;
    public RodParameterDisplayScript CoolingParameterDisplayScript => _coolingParameterDisplayScript;

    [SerializeField]
    private NumberPanelScript _powerNumberPanelScript;
    public NumberPanelScript PowerNumberPanelScript => _powerNumberPanelScript;
    [SerializeField]
    private NumberPanelScript _temperatureNumberPanelScript;
    public NumberPanelScript TemperatureNumberPanelScript => _temperatureNumberPanelScript;

    [SerializeField]
    private EmergencyShutdownLightScript _emergencyShutdownLightScript;
    public EmergencyShutdownLightScript EmergencyShutdownLightScript => _emergencyShutdownLightScript;

    [SerializeField]
    private EmergencyShutdownButtonScript _emergencyShutdownButtonScript;
    public EmergencyShutdownButtonScript EmergencyShutdownButtonScript => _emergencyShutdownButtonScript;

    private bool _shuttingDown;
    public bool ShuttingDown => _shuttingDown;

    public void Configure()
    {
        _insertionCommandPanelDeskScript.OnCommandPanelDeskMovedEvent += OnInsertionCommandPanelDeskMoved;
        _fuelCommandPanelDeskScript.OnCommandPanelDeskMovedEvent += OnFuelCommandPanelDeskMoved;
        _coolingCommandPanelDeskScript.OnCommandPanelDeskMovedEvent += OnCoolingCommandPanelDeskMoved;
        
        _emergencyShutdownButtonScript.OnEmergencyShutdownButtonPressedEvent += OnEmergencyShutdownButtonPressed;

        _rod.Configure();
    }

    public void Deconfigure()
    {
        _insertionCommandPanelDeskScript.OnCommandPanelDeskMovedEvent -= OnInsertionCommandPanelDeskMoved;
        _fuelCommandPanelDeskScript.OnCommandPanelDeskMovedEvent -= OnFuelCommandPanelDeskMoved;
        _coolingCommandPanelDeskScript.OnCommandPanelDeskMovedEvent -= OnCoolingCommandPanelDeskMoved;

        _emergencyShutdownButtonScript.OnEmergencyShutdownButtonPressedEvent -= OnEmergencyShutdownButtonPressed;
    }

    public void OuterUpdate()
    {
        // Update UI displays
        if (_insertionParameterDisplayScript != null)
        {
            _insertionParameterDisplayScript.SetValues(_rod.InsertionTarget, _rod.Insertion);
        }

        if (_fuelParameterDisplayScript != null)
        {
            _fuelParameterDisplayScript.SetValues(_rod.FuelTarget, _rod.Fuel);
        }

        if (_coolingParameterDisplayScript != null)
        {
            _coolingParameterDisplayScript.SetValues(_rod.CoolingTarget, _rod.Cooling);
        }

        // Update rod parameters
        _rod.UpdateParameters();

        // Update power and temperature
        _rod.UpdatePower();
        _rod.UpdateTemperature(Time.deltaTime);

        // Update UI panels for power and temperature
        UpdatePowerNumberPanel();

        // Check for overheating
        if (!_shuttingDown && _rod.Temperature > RodPowerPlantScript.Instance.MaxTemp)
        {
            RodPowerPlantScript.Instance.StartCoroutine(ShutdownCoroutine());
        }
    }

    private void UpdatePowerNumberPanel()
    {
        if (_powerNumberPanelScript != null)
        {
            _powerNumberPanelScript.SetNumber((int)_rod.Power);
        }

        int temperatureInCelsius = (int)(_rod.Temperature - 273.15f);

        if (_temperatureNumberPanelScript != null)
        {
            _temperatureNumberPanelScript.SetNumber(temperatureInCelsius);
        }
    }

    private void OnEmergencyShutdownButtonPressed()
    {
        if (_shuttingDown)
        {
            return;
        }

        RodPowerPlantScript.Instance.StartCoroutine(ShutdownCoroutine());
    }

    private IEnumerator ShutdownCoroutine()
    {
        if (_shuttingDown)
        {
            yield break;
        }

        RodPowerPlantScript.Instance.AddRodToEmergencyShutdown();

        float desiredInsertionTarget = _rod.MinInsertionPercentageToProducePower - 0.01f;

        if (desiredInsertionTarget > _rod.InsertionTarget)
        {
            desiredInsertionTarget = _rod.InsertionTarget;
        }

        float deltaInsertion = desiredInsertionTarget - _rod.InsertionTarget;
        _rod.UpdateInsertionTarget(deltaInsertion);
        _rod.UpdateFuelTarget(-_rod.FuelTarget);
        _rod.UpdateCoolingTarget(1f - _rod.CoolingTarget);
        _shuttingDown = true;
        _emergencyShutdownLightScript.TurnOn();

        while (_rod.Insertion > _rod.MinInsertionPercentageToProducePower || _rod.Fuel > 0f || !Mathf.Approximately(_rod.Cooling, 1f))
        {
            yield return null;
        }

        _shuttingDown = false;
        _emergencyShutdownLightScript.TurnOff();

        RodPowerPlantScript.Instance.RemoveRodFromEmergencyShutdown();
    }

    private void OnInsertionCommandPanelDeskMoved(float delta)
    {
        if (_shuttingDown)
        {
            return;
        }

        _rod.UpdateInsertionTarget(delta);
    }

    private void OnFuelCommandPanelDeskMoved(float delta)
    {
        if (_shuttingDown)
        {
            return;
        }

        _rod.UpdateFuelTarget(delta);
    }

    private void OnCoolingCommandPanelDeskMoved(float delta)
    {
        if (_shuttingDown)
        {
            return;
        }

        _rod.UpdateCoolingTarget(delta);
    }
}
