using System;
using UnityEngine;
using UnityEngine.Serialization;

[Serializable]
public class Rod
{
    // Existing properties and fields
    private float _insertionTarget;
    public float InsertionTarget => _insertionTarget;
    private float _fuelTarget;
    public float FuelTarget => _fuelTarget;
    private float _coolingTarget;
    public float CoolingTarget => _coolingTarget;

    [SerializeField]
    private float _insertionSpeed = 0.05f;
    public float InsertionSpeed => _insertionSpeed;
    [SerializeField]
    private float _fuelSpeed = 0.2f;
    public float FuelSpeed => _fuelSpeed;
    [SerializeField]
    private float _coolingSpeed = 0.1f;
    public float CoolingSpeed => _coolingSpeed;
    [SerializeField]
    private float _minInsertionPercentageToProducePower = 0.5f;
    public float MinInsertionPercentageToProducePower => _minInsertionPercentageToProducePower;

    private float _insertion;
    public float Insertion => _insertion;
    private float _fuel;
    public float Fuel => _fuel;
    private float _cooling;
    public float Cooling => _cooling;

    private float _targetPower;
    [SerializeField]
    private float _powerSmoothTime = 0.5f;
    private float _powerVelocity;

    private float _power;
    public float Power => _power;
    private float _temperature;
    public float Temperature => _temperature;

    public void Configure()
    {
        _temperature = GetBaseTemperature();
    }

    public void UpdateInsertionTarget(float delta)
    {
        _insertionTarget = Mathf.Clamp01(_insertionTarget + delta);
    }

    public void UpdateFuelTarget(float delta)
    {
        _fuelTarget = Mathf.Clamp01(_fuelTarget + delta);
    }

    public void UpdateCoolingTarget(float delta)
    {
        _coolingTarget = Mathf.Clamp01(_coolingTarget + delta);
    }

    public void UpdateParameters()
    {
        _insertion = Mathf.MoveTowards(_insertion, _insertionTarget, _insertionSpeed * Time.deltaTime);
        _fuel = Mathf.MoveTowards(_fuel, _fuelTarget, _fuelSpeed * Time.deltaTime);
        _cooling = Mathf.MoveTowards(_cooling, _coolingTarget, _coolingSpeed * Time.deltaTime);

        if (RodPowerPlantScript.Instance.EnablePowerSmoothing)
        {
            // Smoothly interpolate _power towards _targetPower
            _power = Mathf.SmoothDamp(_power, _targetPower, ref _powerVelocity, _powerSmoothTime);
        }
        else
        {
            // Immediately set _power to targetPower without smoothing
            _power = _targetPower;
        }
    }

    // Temperature is in Kelvin
    public float GetBaseTemperature()
    {
        return 300f + _insertion * 300f;
    }

    public void UpdatePower()
    {
        if (_insertion > _minInsertionPercentageToProducePower && _fuel > 0f)
        {
            // Adjust insertion by subtracting the minimum threshold
            float adjustedInsertion = (_insertion - _minInsertionPercentageToProducePower) / (1f - _minInsertionPercentageToProducePower);
            adjustedInsertion = Mathf.Clamp01(adjustedInsertion); // Ensure it stays between 0 and 1

            // Calculate power based on adjusted insertion and fuel with non-linear cooling effect
            float toMaxTemperature = Mathf.Abs(_temperature - RodPowerPlantScript.Instance.MaxTemp) / _temperature;
            float lowWaterCoolingByWaterEffect =
                Mathf.Pow(toMaxTemperature, RodPowerPlantScript.Instance.LowTemperatureCoolingEffectOnPowerExponent) *
                _cooling * RodPowerPlantScript.Instance.LowTemperatureCoolingEffectOnPowerFactor;
            float coolingByWaterEffect = Mathf.Pow(_cooling, RodPowerPlantScript.Instance.CoolingEffectOnPowerExponent) *
                                         RodPowerPlantScript.Instance.CoolingEffectOnPowerFactor;
            float calculatedPower = (adjustedInsertion * _fuel - coolingByWaterEffect - lowWaterCoolingByWaterEffect) *
                                    RodPowerPlantScript.Instance.MaxPowerProduction *
                                    RodPowerPlantScript.Instance.CalculatePowerScalingFactor();

            // Ensure power does not go below zero
            calculatedPower = Mathf.Max(calculatedPower, 0f);

            // Set the target power instead of directly setting _power
            _targetPower = calculatedPower;
        }
        else
        {
            // When conditions are not met, smoothly reduce power to zero
            _targetPower = 0f;
        }
    }

    public void UpdateTemperature(float deltaTime)
    {
        // Calculate heating from power
        float deltaToBaseTemperature = (GetBaseTemperature() - _temperature) * RodPowerPlantScript.Instance.BaseInsertionTemperatureEffectFactor * deltaTime;
        float heatingFromPower = _power * RodPowerPlantScript.Instance.HeatingFactor * deltaTime;

        // Non-linear cooling contribution using exponential decay
        float tempDifference = _temperature - RodPowerPlantScript.Instance.WaterTemperature;

        float coolingContribution = 0f;

        if (tempDifference > 0f)
        {
            coolingContribution = _cooling * RodPowerPlantScript.Instance.CoolingByWaterFactor * deltaTime * Mathf.Abs(tempDifference) * Mathf.Log(Mathf.Abs(tempDifference));
        }

        // Heat dissipation towards base temperature using a non-linear approach
        float heatDissipation = 0f;

        if (tempDifference > 0f)
        {
            heatDissipation = Mathf.Pow(Mathf.Abs(tempDifference), RodPowerPlantScript.Instance.DissipationExponent) * RodPowerPlantScript.Instance.DissipationRate * deltaTime;
        }

        // Update temperature
        _temperature += (deltaToBaseTemperature + heatingFromPower - coolingContribution - heatDissipation) * RodPowerPlantScript.Instance.UpdateSpeed;
    }
}
