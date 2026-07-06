using System;
using System.Collections;
using System.Collections.Generic;
using Kit.Controls;
using Kit.Messages;
using UnityEngine;
using UnityEngine.UI;
using Kit.UI;
using TMPro;
using Random = System.Random;

public class UISafeBreakingMainScript : MonoBehaviour
{
    [SerializeField]
    private Image _leftArrow;
    [SerializeField]
    private Image _rightArrow;
    [SerializeField]
    private UIHelperScript _changeDirectionHelper;
    [SerializeField]
    private TextMeshProUGUI _timerText;
    [SerializeField]
    private GameObject _resultObject;
    [SerializeField]
    private TextMeshProUGUI _resultText;
    [SerializeField]
    private AudioSource _audioSource;
    [SerializeField]
    private AudioClip _pressed;
    [SerializeField]
    private AudioClip _missed;
    [SerializeField]
    private AudioClip _playerWon;
    [SerializeField]
    private AudioClip _playerLost;

    [SerializeField]
    private Vector2 _leftKeyDespawnPosition;
    [SerializeField]
    private Vector2 _rightKeyDespawnPosition;

    [SerializeField]
    private int _keysToSpawn = 4;

    [SerializeField]
    private ControlsScript _safeBreakingMainControlsScript;

    [SerializeField]
    private GameObject _keyPrefab;

    private bool _isMovementDirectionFlipped; // Default is left to right movement
    private float _keyMovingSpeed = 100f;
    private float _arrowMovementPerKey = 100f;
    private float _maxArrowMeetDistanceToWin = 50f;
    private float _timeLeft;

    private Vector2 _initialLeftArrowPosition;
    private Vector2 _initialRightArrowPosition;

    private float _keyLength = 55f;

    private List<Bind> _availableBinds = new();

    private int _randomSeed;
    private Random _random;

    private List<UIHelperScript> _uiHelperScripts = new();
    private float _timeSinceNewGameStarted;
    private bool _isGameOver;

    public delegate void OnMainFinished(bool successful);
    public OnMainFinished OnMainFinishedEvent;

    public delegate void OnGameOver();
    public OnGameOver OnGameOverEvent;

    private Vector2 LeftInitKeyPosition
    {
        get
        {
            float distanceBetweenKeys = Mathf.Abs(_rightKeyDespawnPosition.x - _leftKeyDespawnPosition.x) / _keysToSpawn;
            float halfDistanceBetweenKeys = distanceBetweenKeys / 2;
            return _leftKeyDespawnPosition + new Vector2(halfDistanceBetweenKeys, 0);
        }
    }

    private void Awake()
    {
        _initialLeftArrowPosition = _leftArrow.transform.localPosition;
        _initialRightArrowPosition = _rightArrow.transform.localPosition;
        UISafeBreakingExitMenuScript.OnSafeBreakingExitEvent += OnOnSafeBreakingExitMenuUsed;

        for (int i = 1; i <= 6; i++)
        {
            _availableBinds.Add(_safeBreakingMainControlsScript.BindWithName("Button " + i));
        }
    }

    private void OnDestroy()
    {
        UISafeBreakingExitMenuScript.OnSafeBreakingExitEvent -= OnOnSafeBreakingExitMenuUsed;
    }

    public void NewGame(SafeBreakingDifficulty difficultyFactor, int randomSeed = 42)
    {
        _isGameOver = false;
        _isMovementDirectionFlipped = false;
        _timeSinceNewGameStarted = 0;
        _resultObject.SetActive(false);
        _currentKey = null;
        _randomSeed = randomSeed;
        _random = new Random(_randomSeed);
        _leftArrow.transform.localPosition = _initialLeftArrowPosition;
        _rightArrow.transform.localPosition = _initialRightArrowPosition;

        switch (difficultyFactor)
        {
            case SafeBreakingDifficulty.Easy:
                _keyMovingSpeed = 120f;
                _timeLeft = 30f;
                break;
            case SafeBreakingDifficulty.Medium:
                _keyMovingSpeed = 160f;
                _timeLeft = 25f;
                break;
            case SafeBreakingDifficulty.Hard:
                _keyMovingSpeed = 200f;
                _timeLeft = 20f;
                break;
            default:
                _keyMovingSpeed = 120f;
                break;
        }

        GenerateKeys();
    }

    private void UpdateTimer()
    {
        _timerText.text = GetTimerTime();

        if (_timeLeft < 5f)
        {
            _timerText.color = Color.HSVToRGB(0, 1, 1);
        }
        else
        {
            _timerText.color = Color.HSVToRGB(60f / 360f, 1, 1);
        }

        _timeLeft -= Time.unscaledDeltaTime;

        if (_timeLeft < 0)
        {
            StartCoroutine(GameOver(false));
        }
    }

    private string GetTimerTime()
    {
        int minutes = (int) _timeLeft / 60;
        int seconds = (int) _timeLeft % 60;
        return minutes + ":" + seconds.ToString("00");
    }

    private void GenerateKeys()
    {
        for (int i = 0; i < _keysToSpawn; i++)
        {
            SpawnKey(isInitialSpawn: true);
        }
    }

    private void SpawnKey(bool isInitialSpawn = false)
    {
        int buttonIndex = _random.Next(1, 7);
        UIHelperScript key = Instantiate(_keyPrefab, transform).GetComponent<UIHelperScript>();
        key.SetShouldShowHoldSign(false);
        key.SetBind(_safeBreakingMainControlsScript.BindWithName("Button " + buttonIndex));

        if (isInitialSpawn)
        {
            key.transform.localPosition = GetNewInitKeyPosition();
        }
        else
        {
            key.transform.localPosition = GetNewKeyPosition();
        }

        _uiHelperScripts.Add(key);
    }

    private Vector2 GetNewInitKeyPosition()
    {
        float distanceBetweenKeys = Mathf.Abs(_rightKeyDespawnPosition.x - _leftKeyDespawnPosition.x) / _keysToSpawn;
        int keysSpawned = _uiHelperScripts.Count;
        return LeftInitKeyPosition + new Vector2(distanceBetweenKeys * keysSpawned, 0);
    }

    private Vector2 GetNewKeyPosition()
    {
        if (_isMovementDirectionFlipped)
        {
            return _rightKeyDespawnPosition;
        }

        return _leftKeyDespawnPosition;
    }

    private void UpdateChangeDirectionHelper()
    {
        if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
        {
            _changeDirectionHelper.SetBind(_safeBreakingMainControlsScript.BindWithName("Change Direction"));

            if (_safeBreakingMainControlsScript.BindWithName("Change Direction").Down)
            {
                FlipMovementDirection();
            }
        }
        else
        {
            if (_isMovementDirectionFlipped)
            {
                _changeDirectionHelper.SetBind(_safeBreakingMainControlsScript.BindWithName("Change Direction Right"));

                if (_safeBreakingMainControlsScript.BindWithName("Change Direction Right").Down)
                {
                    FlipMovementDirection();
                }
            }
            else
            {
                _changeDirectionHelper.SetBind(_safeBreakingMainControlsScript.BindWithName("Change Direction Left"));

                if (_safeBreakingMainControlsScript.BindWithName("Change Direction Left").Down)
                {
                    FlipMovementDirection();
                }
            }
        }
    }

    private UIHelperScript _currentKey;
    private bool _currentKeyWasPressed;

    private void UpdateKeys()
    {
        // Update movement

        // If _timeSinceNewGameStarted is less than 1, don't move the keys. If less than 2, move the keys slowly.
        float keyMovingSpeed = _keyMovingSpeed * Mathf.Clamp01(_timeSinceNewGameStarted - 1);

        if (_isMovementDirectionFlipped == false)
        {
            for (int i = 0; i < _uiHelperScripts.Count; i++)
            {
                _uiHelperScripts[i].transform.localPosition += new Vector3(keyMovingSpeed * Time.unscaledDeltaTime, 0, 0);

                if (_uiHelperScripts[i].transform.localPosition.x > _rightKeyDespawnPosition.x)
                {
                    Destroy(_uiHelperScripts[i].gameObject);
                    _uiHelperScripts.RemoveAt(i);
                    SpawnKey();
                }
            }
        }
        else
        {
            for (int i = 0; i < _uiHelperScripts.Count; i++)
            {
                _uiHelperScripts[i].transform.localPosition -= new Vector3(keyMovingSpeed * Time.unscaledDeltaTime, 0, 0);

                if (_uiHelperScripts[i].transform.localPosition.x < _leftKeyDespawnPosition.x)
                {
                    Destroy(_uiHelperScripts[i].gameObject);
                    _uiHelperScripts.RemoveAt(i);
                    SpawnKey();
                }
            }
        }

        // Check if keys are pressed

        bool foundKey = false;

        foreach (UIHelperScript key in _uiHelperScripts)
        {
            if (Mathf.Abs(key.transform.localPosition.x) < _keyLength)
            {
                foundKey = true;

                if (_currentKey == null) // Update key to a new one
                {
                    _currentKey = key;
                    _currentKeyWasPressed = false;
                }
                else if (_currentKey == key) // Check if the key is pressed
                {
                    if (_currentKeyWasPressed == false)
                    {
                        if (_currentKey.Bind.Down)
                        {
                            _currentKeyWasPressed = true;
                            GrowArrow();
                            _audioSource.PlayOneShot(_pressed);
                        }
                        else
                        {
                            foreach (Bind bind in _availableBinds)
                            {
                                if (bind == _currentKey.Bind)
                                {
                                    continue;
                                }

                                if (bind.Down) // Pressed the wrong key
                                {
                                    _currentKeyWasPressed = true;
                                    ShrinkArrow();
                                    _audioSource.PlayOneShot(_missed);
                                    break;
                                }
                            }
                        }
                    }
                }

                break;
            }
        }

        if (foundKey == false && _currentKey != null)
        {
            if (_currentKeyWasPressed == false) // Failed to press the key
            {
                ShrinkArrow();
                _audioSource.PlayOneShot(_missed);
            }

            _currentKey = null;
        }
    }

    private void GrowArrow()
    {
        if (_isMovementDirectionFlipped == false)
        {
            _leftArrow.transform.localPosition += new Vector3(_arrowMovementPerKey, 0);

            float maxArrowPosition = _rightArrow.transform.localPosition.x - _rightArrow.rectTransform.rect.width;
            _leftArrow.transform.localPosition = new Vector3(Mathf.Clamp(_leftArrow.transform.localPosition.x, -1000, maxArrowPosition),
                _leftArrow.transform.localPosition.y, _leftArrow.transform.localPosition.z);
        }
        else
        {
            _rightArrow.transform.localPosition -= new Vector3(_arrowMovementPerKey, 0);

            float minArrowPosition = _leftArrow.transform.localPosition.x + _leftArrow.rectTransform.rect.width;
            _rightArrow.transform.localPosition = new Vector3(Mathf.Clamp(_rightArrow.transform.localPosition.x, minArrowPosition, 1000),
                _rightArrow.transform.localPosition.y, _rightArrow.transform.localPosition.z);
        }

        CheckArrows();
    }

    private void ShrinkArrow()
    {
        if (_isMovementDirectionFlipped == false)
        {
            _leftArrow.rectTransform.anchoredPosition -= new Vector2(_arrowMovementPerKey, 0);
        }
        else
        {
            _rightArrow.rectTransform.anchoredPosition += new Vector2(_arrowMovementPerKey, 0);
        }

        CheckArrows();
    }

    private void CheckArrows()
    {
        if (_leftArrow.transform.localPosition.x <= -1000f ||
            _rightArrow.transform.localPosition.x >= 1000f)
        {
            StartCoroutine(GameOver(false));
        }

        float distanceBetweenArrows = Mathf.Abs(_rightArrow.transform.localPosition.x - _leftArrow.transform.localPosition.x -
                                                _leftArrow.rectTransform.rect.width / 2 - _rightArrow.rectTransform.rect.width / 2);

        if (distanceBetweenArrows < _maxArrowMeetDistanceToWin)
        {
            StartCoroutine(GameOver(true));
        }
    }

    private void OnOnSafeBreakingExitMenuUsed(bool didChooseToLeave)
    {
        enabled = true;

        if (didChooseToLeave)
        {
            StartCoroutine(GameOver(false));
        }
    }

    private IEnumerator GameOver(bool hasWon)
    {
        _isGameOver = true;
        OnGameOverEvent?.Invoke();
        _resultObject.SetActive(true);
        _resultObject.GetComponent<RectTransform>().SetAsLastSibling();
        ClearKeys();

        if (hasWon)
        {
            _audioSource.PlayOneShot(_playerWon);
            _resultText.text = MessageSystem.Instance.GetMessage("success").TextData.StringForCurrentLanguage();
        }
        else
        {
            _audioSource.PlayOneShot(_playerLost);
            _resultText.text = MessageSystem.Instance.GetMessage("failure").TextData.StringForCurrentLanguage();
        }

        yield return new WaitForSecondsRealtime(2f);

        OnMainFinishedEvent?.Invoke(hasWon);
    }

    private void ClearKeys()
    {
        for (int i = _uiHelperScripts.Count; i > 0; i--)
        {
            Destroy(_uiHelperScripts[i - 1].gameObject);
            _uiHelperScripts.RemoveAt(i - 1);
        }
    }

    public void FlipMovementDirection()
    {
        _isMovementDirectionFlipped = !_isMovementDirectionFlipped;
    }

    private void Update()
    {
        if (_isGameOver)
        {
            return;
        }

        _timeSinceNewGameStarted += Time.unscaledDeltaTime;
        UpdateChangeDirectionHelper();
        UpdateKeys();
        UpdateTimer();

        if (ControlsScript.UIControls.BindWithName("Pause Menu").Down)
        {
            enabled = false;
            UICanvasScript.CreateElement("UI/Menu/PopUps/SafeBreakingExitMenu", gameObject);
        }
    }
}
