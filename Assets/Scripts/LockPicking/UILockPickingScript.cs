using System;
using System.Collections;
using System.Collections.Generic;
using Kit.Controls;
using Kit.UI;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class UILockPickingScript : UIWindow
{
    [SerializeField]
    private Image _pickImage;
    [SerializeField]
    private List<UILockPickingRowScript> _rows = new();
    [SerializeField]
    private AudioSource _clickAudioSource;
    [SerializeField]
    private AudioSource _touchAudioSource;

    [SerializeField]
    private float _shearLineY = 84f;
    [SerializeField]
    private float _bottomLineY = -164f;
    [SerializeField]
    private float _maxLineY = 250f;

    [SerializeField]
    private float _gravity = 200f;

    [SerializeField]
    private float _bindingSpringStrength = 600f;
    [SerializeField]
    private float _springStrength = 250f;
    [SerializeField]
    private float _damping = 0.8f;

    [SerializeField]
    private List<RectTransform> _pickBlockedZones = new();

    [SerializeField]
    private List<Sprite> _keyPinSprites = new();
    [SerializeField]
    private List<Sprite> _driverPinSprites = new();

    // Binding logic parameters
    [SerializeField]
    private float _bindingPressTime = 0.2f;
    [SerializeField]
    private float _snapMargin = 10f;
    [SerializeField]
    private float _pressureDecayRate = 0.5f;
    [SerializeField]
    private float _restickDelay = 0.08f;

    // Pick feel parameters
    [SerializeField]
    private float _pickInteractUpwardSpeed = 180f;
    [SerializeField]
    private float _postUnstickDampTime = 0.12f;
    [SerializeField]
    private float _postUnstickDampFactor = 0.35f;

    private Dictionary<UILockPickingRowScript, float> _rowDriverPinYSpeeds = new();
    private Dictionary<UILockPickingRowScript, float> _rowKeyPinYSpeeds = new();
    private Dictionary<UILockPickingRowScript, float> _rowDriverRestY = new();

    private Dictionary<UILockPickingRowScript, bool> _rowStuck = new();
    private Dictionary<UILockPickingRowScript, float> _rowPressureTimers = new();
    private Dictionary<UILockPickingRowScript, float> _rowRestickTimers = new();

    private Vector2 _pickVelocity;

    private UILockPickingRowScript _bindingRow;
    private List<int> _rowsOrder = new();

    private bool _gameOver = false;
    public delegate void OnLockPicked();
    public static event OnLockPicked OnLockPickedEvent;

    private float _pickUnstickDampTimer = 0f;
    private bool _bindingRowPressingThisFrame = false;

    private float _isTouchingMetal = 99f;
    private bool _touchingMetalThisFrame;

    private static string _seed = "42";

    public static void SetSeed(string seed)
    {
        _seed = seed;
    }

    protected override void Start()
    {
        base.Start();

        foreach (var row in _rows)
        {
            _rowDriverPinYSpeeds[row] = 0f;
            _rowKeyPinYSpeeds[row] = 0f;

            _rowStuck[row] = false;
            _rowPressureTimers[row] = 0f;
            _rowRestickTimers[row] = 0f;
        }

        if (_rows.Count > 0)
        {
            _bindingRow = _rows[0];
        }
    }

    private void OnEnable()
    {
        NewGame(_seed);
    }

    private void NewGame(string seed)
    {
        System.Random random = new(seed.GetHashCode());

        foreach (var row in _rows)
        {
            row.Reset();

            int keyPinSpriteIndex = random.Next(_keyPinSprites.Count);
            int driverPinSpriteIndex = random.Next(_driverPinSprites.Count);

            row.KeyPinImage.sprite = _keyPinSprites[keyPinSpriteIndex];
            row.DriverPinImage.sprite = _driverPinSprites[driverPinSpriteIndex];

            RectTransform keyRect = row.KeyPinImage.rectTransform;
            RectTransform driverRect = row.DriverPinImage.rectTransform;

            keyRect.sizeDelta = new Vector2(row.KeyPinImage.sprite.rect.width * 8, row.KeyPinImage.sprite.rect.height * 8);
            driverRect.sizeDelta = new Vector2(row.DriverPinImage.sprite.rect.width * 8, row.DriverPinImage.sprite.rect.height * 8);

            float keyBottom = _bottomLineY + keyRect.rect.height / 2f;
            keyRect.anchoredPosition = new Vector2(keyRect.anchoredPosition.x, keyBottom);

            float driverMin = keyBottom + driverRect.rect.height / 2f;
            float driverMax = _shearLineY - 50f;

            float restY = Mathf.Lerp(driverMin, driverMax, (float)random.NextDouble());

            _rowDriverRestY[row] = restY;
            driverRect.anchoredPosition = new Vector2(driverRect.anchoredPosition.x, restY);

            _rowDriverPinYSpeeds[row] = 0f;
            _rowKeyPinYSpeeds[row] = 0f;
            _rowStuck[row] = false;
            _rowPressureTimers[row] = 0f;
            _rowRestickTimers[row] = 0f;
        }

        _rowsOrder.Clear();

        for (int i = 0; i < _rows.Count; i++)
        {
            _rowsOrder.Add(i);
        }

        for (int i = 0; i < _rowsOrder.Count; i++)
        {
            int temp = _rowsOrder[i];
            int randomIndex = random.Next(i, _rowsOrder.Count);
            _rowsOrder[i] = _rowsOrder[randomIndex];
            _rowsOrder[randomIndex] = temp;
        }

        _bindingRow = _rows[_rowsOrder[0]];
        if (_bindingRow != null)
        {
            _rowStuck[_bindingRow] = true;
            _rowPressureTimers[_bindingRow] = 0f;
            _rowRestickTimers[_bindingRow] = 0f;
        }

        _gameOver = false;

        _pickUnstickDampTimer = 0f;
        _isTouchingMetal = 99f;
    }

    protected override void Update()
    {
        base.Update();

        UpdatePick();
        UpdatePhysics();

        if (ControlsScript.UIControls.BindWithName("Cancel").Down || 
            ControlsScript.UIControls.BindWithName("Pause Menu").Down)
        {
            Quit();
        }
    }

    private void UpdatePick()
    {
        _bindingRowPressingThisFrame = false;

        RectTransform rect = _pickImage.rectTransform;

        _pickVelocity = GetPickVelocity();

        Vector2 currentPos = rect.anchoredPosition;
        Vector2 delta = _pickVelocity * DeltaTime();

        float upwardDampFactor = (_pickUnstickDampTimer > 0f) ? _postUnstickDampFactor : 1f;

        if (_pickUnstickDampTimer > 0f)
        {
            _pickUnstickDampTimer -= DeltaTime();

            if (_pickUnstickDampTimer < 0f)
            {
                _pickUnstickDampTimer = 0f;
            }
        }

        Vector2 newPosX = new Vector2(currentPos.x + delta.x, currentPos.y);
        bool blockedX = false;

        foreach (var rectTransform in _pickBlockedZones)
        {
            if (rectTransform.anchoredPosition.x - rectTransform.rect.width / 2f < newPosX.x &&
                rectTransform.anchoredPosition.x + rectTransform.rect.width / 2f > newPosX.x &&
                rectTransform.anchoredPosition.y - rectTransform.rect.height / 2f < currentPos.y &&
                rectTransform.anchoredPosition.y + rectTransform.rect.height / 2f > currentPos.y)
            {
                blockedX = true;
                break;
            }
        }

        Vector2 newPosY = new Vector2(currentPos.x, currentPos.y + delta.y);

        // Find the closest row
        UILockPickingRowScript closestRow = null;

        foreach (var row in _rows)
        {
            RectTransform rowRect = row.GetComponent<RectTransform>();
            RectTransform keyRect = row.KeyPinImage.rectTransform;

            float rowX = rowRect.anchoredPosition.x + keyRect.anchoredPosition.x;
            float pickTopY = GetPickYLimit(rowX);
            bool aligned = pickTopY > -9999f && Mathf.Abs(newPosY.x - rowX) < 30f;

            if (aligned)
            {
                closestRow = row;
                break;
            }
        }

        if (closestRow != null)
        {
            RectTransform rowRect = _bindingRow.GetComponent<RectTransform>();
            RectTransform keyRect = _bindingRow.KeyPinImage.rectTransform;
            RectTransform driverRect = _bindingRow.DriverPinImage.rectTransform;

            float rowX = rowRect.anchoredPosition.x + keyRect.anchoredPosition.x;
            float pickTopY = GetPickYLimit(rowX);

            bool isStuck = _bindingRow.IsSet == false && _rowStuck[_bindingRow];

            if (_bindingRow == closestRow)
            {
                float keyBottomY = keyRect.anchoredPosition.y - keyRect.rect.height / 2f;
                bool pickEngagesKey = pickTopY >= keyBottomY - 0.5f;

                if (pickEngagesKey)
                {
                    _touchingMetalThisFrame = true;
                }

                if (isStuck)
                {
                    float driverBottom = driverRect.anchoredPosition.y - driverRect.rect.height / 2f;
                    float keyHeight = keyRect.rect.height;
                    float pickYMaxStuck = driverBottom - keyHeight;

                    if (newPosY.y > pickYMaxStuck)
                    {
                        newPosY.y = pickYMaxStuck;
                    }

                    _bindingRowPressingThisFrame = Mathf.Abs(newPosY.y - pickYMaxStuck) < 0.5f;
                }
                else if (_bindingRow.IsSet == false && pickEngagesKey)
                {
                    if (delta.y > 0f)
                    {
                        float maxUp = _pickInteractUpwardSpeed * DeltaTime() * upwardDampFactor;
                        float appliedUp = Mathf.Min(delta.y, maxUp);
                        newPosY.y = currentPos.y + appliedUp;
                    }
                }
            }
            else if (closestRow.IsSet)
            {
                float maxY = _shearLineY - keyRect.rect.height;

                if (newPosY.y > maxY)
                {
                    newPosY.y = maxY;
                }
            }
        }

        bool blockedY = false;

        foreach (var rectTransform in _pickBlockedZones)
        {
            if (rectTransform.anchoredPosition.x - rectTransform.rect.width / 2f < currentPos.x &&
                rectTransform.anchoredPosition.x + rectTransform.rect.width / 2f > currentPos.x &&
                rectTransform.anchoredPosition.y - rectTransform.rect.height / 2f < newPosY.y &&
                rectTransform.anchoredPosition.y + rectTransform.rect.height / 2f > newPosY.y)
            {
                blockedY = true;
                break;
            }
        }

        float finalX = blockedX ? currentPos.x : newPosX.x;
        float finalY = blockedY ? currentPos.y : newPosY.y;

        rect.anchoredPosition = new Vector2(finalX, finalY);

        if (_touchingMetalThisFrame && _isTouchingMetal > 0.2f)
        {
            OnTouchedMetal();
        }

        _isTouchingMetal = _touchingMetalThisFrame ? 0f : _isTouchingMetal + DeltaTime();
        _touchingMetalThisFrame = false;
    }

    private void OnTouchedMetal()
    {
        _touchAudioSource?.Play();
    }

    private Vector2 GetPickVelocity()
    {
        if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
        {
            Vector2 mouseMovement = ControlsScript.MouseMovement();

            if (mouseMovement == Vector2.zero)
            {
                return ControlsScript.UIControls.StickWithName("Movement").Vector2 * 500f;
            }

            return mouseMovement * 300f;
        }

        return ControlsScript.UIControls.StickWithName("Movement").Vector2 * 500f;
    }

    private Vector2 GetPickTipPosition()
    {
        return _pickImage.rectTransform.anchoredPosition;
    }

    private float GetPickYLimit(float rowX)
    {
        Vector2 pickPosition = GetPickTipPosition();

        if (pickPosition.x > rowX - 10f && pickPosition.x < rowX + 20f)
        {
            return pickPosition.y;
        }

        if (pickPosition.x < rowX && pickPosition.x > rowX - 30f)
        {
            return pickPosition.y - 98f + (30f - (rowX - pickPosition.x)) * 3.2f;
        }

        if (pickPosition.x < rowX && pickPosition.x > rowX - 960f)
        {
            return pickPosition.y - 98f;
        }

        return -9999f;
    }

    private void UpdatePhysics()
    {
        foreach (var row in _rows)
        {
            UpdateRowPhysics(row);
        }
    }

    private void UpdateRowPhysics(UILockPickingRowScript row)
    {
        UpdateKeyPinPhysics(row);
        UpdateDriverPinPhysics(row);
    }

    private void UpdateKeyPinPhysics(UILockPickingRowScript row)
    {
        Image pinImage = row.KeyPinImage;
        RectTransform rect = pinImage.rectTransform;

        float height = rect.rect.height;
        float currentY = rect.anchoredPosition.y;

        float speed = _rowKeyPinYSpeeds[row];
        speed -= _gravity * DeltaTime();

        // Variables
        float minY = _bottomLineY + height / 2f;
        float newY = currentY + speed * DeltaTime();
        float maxY = _maxLineY - height / 2f;

        // Pick interaction
        float x = row.GetComponent<RectTransform>().anchoredPosition.x + rect.anchoredPosition.x;
        float pickY = GetPickYLimit(x);

        // Collision with pick
        float pickMin = pickY + height / 2f;

        if (pickMin > minY)
        {
            minY = pickMin;
            _touchingMetalThisFrame = true;
        }

        // When the binding row is stuck or a row is already set, the key pin cannot pass through the driver.
        bool isBinding = (row == _bindingRow);
        bool isStuck = isBinding && !row.IsSet && _rowStuck[row];
        bool limitByDriver = row.IsSet || isStuck;

        float driverCap = float.PositiveInfinity;

        if (limitByDriver)
        {
            RectTransform driverRect = row.DriverPinImage.rectTransform;
            float driverBottom = driverRect.anchoredPosition.y - driverRect.rect.height / 2f;
            driverCap = driverBottom - height / 2f;

            if (driverCap < maxY)
            {
                maxY = driverCap;
            }
        }

        // Clamp
        float clampedY = newY;

        if (clampedY <= minY)
        {
            clampedY = minY;
            speed = 0f;
        }

        if (clampedY >= maxY)
        {
            clampedY = maxY;
            speed = 0f;
        }

        // Pressure accumulation/decay while stuck (only for binding row)
        if (isBinding && isStuck)
        {
            if (_bindingRowPressingThisFrame)
            {
                _rowPressureTimers[row] += DeltaTime();

                if (_rowPressureTimers[row] >= _bindingPressTime)
                {
                    // Break the binding: driver becomes movable
                    _rowStuck[row] = false;
                    _rowPressureTimers[row] = 0f;

                    // Dampen pick upward motion briefly to avoid jump effect
                    _pickUnstickDampTimer = _postUnstickDampTime;

                    _clickAudioSource?.Play(); // subtle feedback when stiction breaks
                }
            }
            else
            {
                // Slow decay instead of instant reset to keep the feel responsive
                _rowPressureTimers[row] = Mathf.Max(0f, _rowPressureTimers[row] - DeltaTime() * _pressureDecayRate);
            }
        }

        _rowKeyPinYSpeeds[row] = speed;

        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, clampedY);
    }

    private void UpdateDriverPinPhysics(UILockPickingRowScript row)
    {
        Image pinImage = row.DriverPinImage;
        RectTransform rect = pinImage.rectTransform;

        RectTransform keyRect = row.KeyPinImage.rectTransform;

        float height = rect.rect.height;
        float currentY = rect.anchoredPosition.y;

        float speed = _rowDriverPinYSpeeds[row];

        bool isBinding = (row == _bindingRow);
        bool isStuck = isBinding && !row.IsSet && _rowStuck[row];

        // Freeze driver when stuck to prevent sudden drops on activation
        if (isStuck)
        {
            _rowDriverPinYSpeeds[row] = 0f;
            rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, currentY);
            return;
        }

        // Spring force towards rest position
        float restY = _rowDriverRestY[row];
        float springStrength = isBinding ? _bindingSpringStrength : _springStrength;

        float displacement = currentY - restY;
        float springForce = -springStrength * displacement;

        if (Mathf.Abs(springForce) < 10f)
        {
            springForce = 0f;
        }

        speed *= 1f - _damping * DeltaTime();
        speed += springForce * DeltaTime();

        float newY = currentY + speed * DeltaTime();

        float minY = (row.IsSet ? _shearLineY : _bottomLineY) + height / 2f;

        // Collision with key pin: only when NOT stuck and NOT already set
        float maxY = _maxLineY - height / 2f;

        if (!row.IsSet)
        {
            float keyTop = keyRect.anchoredPosition.y + keyRect.rect.height / 2f + height / 2f;

            if (keyTop > minY - 1f)
            {
                minY = keyTop;
            }
        }

        // Clamp
        if (newY <= minY)
        {
            newY = minY;
            speed = 0f;
        }
        else if (newY >= maxY)
        {
            newY = maxY;
            speed = 0f;
        }

        // Snap logic: if binding, not set, and near the shear line while being pushed/moving upward
        if (isBinding && row.IsSet == false)
        {
            float driverBottom = newY - height / 2f;
            float distanceToShear = Mathf.Abs(driverBottom - _shearLineY);

            bool contactWithKey =
                (keyRect.anchoredPosition.y + keyRect.rect.height / 2f + height / 2f) >= (newY - 0.5f);
            bool movingUp = speed > 0.01f;

            if (distanceToShear <= _snapMargin && (contactWithKey || movingUp))
            {
                // Snap into set position
                newY = _shearLineY + height / 2f;
                speed = 0f;

                row.Set();
                _clickAudioSource?.Play();

                rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, newY);
                _rowDriverPinYSpeeds[row] = speed;

                // Advance to next binding pin
                AdvanceBindingRow();
                return;
            }
        }

        // Re-stick logic: if binding, not set, currently un-stuck, and no longer lifting, re-stick after short delay
        if (isBinding && row.IsSet == false && _rowStuck[row] == false)
        {
            bool lifting = (keyRect.anchoredPosition.y + keyRect.rect.height / 2f + height / 2f) >= (newY - 0.5f);

            if (lifting)
            {
                _rowRestickTimers[row] = 0f;
            }
            else
            {
                _rowRestickTimers[row] += DeltaTime();

                if (_rowRestickTimers[row] >= _restickDelay)
                {
                    _rowStuck[row] = true;
                    _rowPressureTimers[row] = 0f;
                    _rowRestickTimers[row] = 0f;
                    // Driver will now freeze until pressure breaks stiction again.
                }
            }
        }

        _rowDriverPinYSpeeds[row] = speed;

        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, newY);
    }

    private void AdvanceBindingRow()
    {
        foreach (int idx in _rowsOrder)  // Find next row in the randomized order that isn't set
        {
            UILockPickingRowScript row = _rows[idx];

            if (row.IsSet == false)
            {
                _bindingRow = row;
                _rowStuck[_bindingRow] = true;
                _rowPressureTimers[_bindingRow] = 0f;
                _rowRestickTimers[_bindingRow] = 0f;
                return;
            }
        }

        // Game over
        _bindingRow = null;

        if (_gameOver == false)
        {
            _gameOver = true;
            StartCoroutine(GameOverCoroutine());
        }
    }

    private IEnumerator GameOverCoroutine()
    {
        yield return new WaitForSecondsRealtime(0.5f);

        OnLockPickedEvent?.Invoke();
    }

    private float DeltaTime()
    {
        return Time.unscaledDeltaTime;
    }

    public override void Quit()
    {
        UIScript.Instance.DeactivateUIMode<UILockPickingModeScript>();
    }
}
