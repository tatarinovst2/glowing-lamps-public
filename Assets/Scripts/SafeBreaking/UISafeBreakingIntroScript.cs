using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Kit.Controls;
using Kit.UI;
using UnityEngine.Serialization;

public class UISafeBreakingIntroScript : MonoBehaviour
{
    [SerializeField]
    private UISafeCursorScript _uiSafeCursorScript;
    [SerializeField]
    private AudioSource _beepingAudioSource;
    [SerializeField]
    private float _distanceForYellowZone = 3f;
    public float DisanceForYellowZone => _distanceForYellowZone;
    [SerializeField]
    private GameObject _uiSafeBreakingIntroTilePrefab;

    private SafeBreakingDifficulty _safeBreakingDifficulty;

    private Vector2Int _fieldSize;

    private Vector2Int _targetPosition;
    public Vector2Int TargetPosition => _targetPosition;

    private List<UISafeBreakingIntroTileScript> _uiSafeBreakingIntroTileScripts = new();
    private UISafeBreakingIntroTileScript _targetTile;

    public delegate void OnIntroFinished(bool targetReached);
    public OnIntroFinished OnIntroFinishedEvent;

    private float _timeRequiredToStayOnTarget = 1f;

    public void NewGame(SafeBreakingDifficulty safeBreakingDifficulty)
    {
        _safeBreakingDifficulty = safeBreakingDifficulty;
        _introFinished = false;

        GenerateIntroField(safeBreakingDifficulty);
    }

    private Vector2Int GetFieldSize(SafeBreakingDifficulty safeBreakingDifficulty)
    {
        switch (safeBreakingDifficulty)
        {
            case SafeBreakingDifficulty.Easy:
                return new Vector2Int(10, 8);
            case SafeBreakingDifficulty.Medium:
                return new Vector2Int(12, 8);
            case SafeBreakingDifficulty.Hard:
                return new Vector2Int(12, 10);
            default:
                return new Vector2Int(10, 8);
        }
    }

    private void GenerateTiles()
    {
        float verticalTileSize = _uiSafeBreakingIntroTilePrefab.GetComponent<Image>().rectTransform.rect.height;
        float horizontalTileSize = _uiSafeBreakingIntroTilePrefab.GetComponent<Image>().rectTransform.rect.width;

        // Offset by half the size of the tiles to center the overall field

        Vector2 offset = new Vector2((horizontalTileSize * _fieldSize.x) / 2f, (verticalTileSize * _fieldSize.y) / 2f) - new Vector2(horizontalTileSize / 2f, verticalTileSize / 2f);

        // Generate the tiles

        for (int i = 0; i < _fieldSize.x; i++)
        {
            for (int j = 0; j < _fieldSize.y; j++)
            {
                GameObject tile = UICanvasScript.CreateElement(_uiSafeBreakingIntroTilePrefab, transform, 
                    new Vector2(i * horizontalTileSize, j * verticalTileSize) - offset);
                UISafeBreakingIntroTileScript tileScript = tile.GetComponent<UISafeBreakingIntroTileScript>();
                tileScript.Configure(new Vector2Int(i, j));
                _uiSafeBreakingIntroTileScripts.Add(tileScript);
            }
        }

        // Patch for the cursor not being on top of the tiles

        _uiSafeCursorScript.transform.SetAsLastSibling();
    }

    private void GenerateIntroField(SafeBreakingDifficulty safeBreakingDifficulty)
    {
        _fieldSize = GetFieldSize(safeBreakingDifficulty);
        GenerateTiles();

        _targetPosition = GetRandomFieldPosition();
        _targetTile = _uiSafeBreakingIntroTileScripts.Find(tile => tile.Position == _targetPosition);

        if (_targetTile == null)
        {
            Debug.LogError("UISafeBreakingIntroScript: Could not find target tile!");
            return;
        }

        Vector2Int newCursorPosition = GetRandomFieldPosition(_targetPosition, _distanceForYellowZone);

        UISafeBreakingIntroTileScript newCursorTile = _uiSafeBreakingIntroTileScripts.Find(tile => tile.Position == newCursorPosition);

        if (newCursorTile == null)
        {
            Debug.LogError("UISafeBreakingIntroScript: Could not find cursor tile!");
            return;
        }

        _uiSafeCursorScript.SetPosition(newCursorTile.transform.position);

        if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
        {
            ControlsScript.SetMousePosition(newCursorTile.transform.position);
        }
    }

    private Vector2Int GetRandomFieldPosition(Vector2Int? ignorePosition = null, float ignoreDistance = 0f)
    {
        Vector2Int randomPosition = new Vector2Int(Random.Range(0, _fieldSize.x), Random.Range(0, _fieldSize.y));

        if (ignorePosition != null)
        {
            while (Vector2.Distance(randomPosition, ignorePosition.Value) < ignoreDistance)
            {
                randomPosition = new Vector2Int(Random.Range(0, _fieldSize.x), Random.Range(0, _fieldSize.y));
            }
        }

        return randomPosition;
    }

    private float _timeSinceTargetReached;
    private bool _targetReached;
    private bool _introFinished;

    private void UpdateTargetChoice()
    {
        _targetReached = false;
        _uiSafeCursorScript.UpdateColor(UISafeCursorColorScheme.Default);

        foreach (UISafeBreakingIntroTileScript tileScript in _uiSafeBreakingIntroTileScripts)
        {
            if (tileScript.IsCursorPositionInside(_uiSafeCursorScript))
            {
                float distanceToTarget = Vector2.Distance(tileScript.Position, _targetPosition);

                if (distanceToTarget == 0f)
                {
                    tileScript.SetColor(Color.red);
                    _uiSafeCursorScript.UpdateColor(UISafeCursorColorScheme.OnTarget);
                    _targetReached = true;
                }
                else if (distanceToTarget < _distanceForYellowZone)
                {
                    tileScript.SetColor(Color.yellow);
                    _uiSafeCursorScript.UpdateColor(UISafeCursorColorScheme.NearTarget);
                }
                else
                {
                    tileScript.SetColor(Color.white);
                }
            }
            else
            {
                tileScript.SetColor(Color.gray);
            }
        }

        if (_targetReached)
        {
            _timeSinceTargetReached += Time.unscaledDeltaTime;
        }
        else
        {
            _timeSinceTargetReached = 0f;
        }

        if (_timeSinceTargetReached > _timeRequiredToStayOnTarget && _introFinished == false)
        {
            OnIntroFinishedEvent?.Invoke(true);
            _introFinished = true;
        }
    }

    private float _timeSinceLastBeep;

    private void UpdateBeeping()
    {
        int beepsPerSecond = 1;
        float distanceToTarget = Vector2.Distance(_uiSafeCursorScript.transform.position, _targetTile.transform.position);

        if (_targetReached)
        {
            beepsPerSecond = 5;
        }
        else if (distanceToTarget / _uiSafeBreakingIntroTilePrefab.GetComponent<Image>().rectTransform.rect.height < 5f)
        {
            beepsPerSecond = Mathf.RoundToInt(5f - distanceToTarget / _uiSafeBreakingIntroTilePrefab.GetComponent<Image>().rectTransform.rect.height);
            beepsPerSecond = Mathf.Clamp(beepsPerSecond, 1, 5);
        }

        _timeSinceLastBeep += Time.unscaledDeltaTime;

        if (_timeSinceLastBeep > 1f / beepsPerSecond)
        {
            _beepingAudioSource.Play();
            _timeSinceLastBeep = 0f;
        }
    }

    private void Update()
    {
        UpdateTargetChoice();
        UpdateBeeping();

        if (ControlsScript.UIControls.BindWithName("Cancel").Down ||
            ControlsScript.UIControls.BindWithName("Pause Menu").Down)
        {
            UIScript.Instance.DeactivateUIMode("Safe Breaking");
        }
    }
}
