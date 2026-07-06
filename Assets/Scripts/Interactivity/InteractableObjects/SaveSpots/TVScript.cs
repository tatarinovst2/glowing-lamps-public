using System;
using System.Collections;
using System.Collections.Generic;
using FunkyCode;
using UnityEngine;
using Kit.Lines;

public enum TVState
{
    Off,
    OnWithoutText,
    OnWithText
}

public class TVScript : ChatterboxScript
{
    [Header("Main variables")]
    [SerializeField]
    private TVState _tvState;

    [SerializeField]
    private GameObject _screenObject;
    [SerializeField]
    private GameObject _tvEffectObject;
    [SerializeField]
    private Light2D _tvLight;
    [SerializeField]
    private VerticalInputMoverScript _upMoverScript;
    [SerializeField]
    private VerticalInputMoverScript _downMoverScript;

    private SpriteRenderer _screenRenderer;
    private Animator _screenAnimator;

    private ChatterboxScript _chatterboxScript;

    private bool _isAnimated;
    private bool _isLineLooped;
    private float _currentAnimationStep;
    private float _timeLeftTillNextAnimationStep;
    private List<Sprite> _tvScreenSprites = new();
    private int _currentTVScreenSpriteIndex;

    private void Awake()
    {
        _screenAnimator = _screenObject.GetComponent<Animator>();
        _screenRenderer = _screenObject.GetComponent<SpriteRenderer>();

        _chatterboxScript = GetComponent<ChatterboxScript>();

        ValidateLinesType();

        if (_upMoverScript != null)
        {
            _upMoverScript.OnVerticalInputMovedEvent += OnUpMoverMoved;
        }

        if (_downMoverScript != null)
        {
            _downMoverScript.OnVerticalInputMovedEvent += OnDownMoverMoved;
        }
    }

    protected override void Start()
    {
        SetTVState(_tvState);

        base.Start();

        if (_chatterboxScript.LineSets.Count == 0)
        {
            SetTVScreen(null);
            return;
        }

        SetTVScreen(_chatterboxScript.LineSets[CurrentLineSetIndex].Lines[0] as TVLine);
    }

    private void OnDestroy()
    {
        if (_upMoverScript != null)
        {
            _upMoverScript.OnVerticalInputMovedEvent -= OnUpMoverMoved;
        }

        if (_downMoverScript != null)
        {
            _downMoverScript.OnVerticalInputMovedEvent -= OnDownMoverMoved;
        }
    }

    private void OnUpMoverMoved()
    {
        if (_tvState is TVState.Off)
        {
            SetTVState(TVState.OnWithoutText);
        }
        else if (_tvState is TVState.OnWithoutText)
        {
            SetTVState(TVState.OnWithText);
        }
    }

    private void OnDownMoverMoved()
    {
        if (_tvState is TVState.OnWithText)
        {
            SetTVState(TVState.OnWithoutText);
        }
        else if (_tvState is TVState.OnWithoutText)
        {
            SetTVState(TVState.Off);
        }
    }

    public void SetTVState(TVState tvState)
    {
        TVState oldTVState = _tvState;
        _tvState = tvState;

        switch (_tvState)
        {
            case TVState.Off:
                _screenObject.SetActive(false);
                ClearLinePresenters();
                StopTalking();
                _screenRenderer.sprite = null;

                if (_tvEffectObject != null)
                {
                    _tvEffectObject.SetActive(false);
                }

                if (_downMoverScript != null)
                {
                    _downMoverScript.gameObject.SetActive(false);
                }

                if (_upMoverScript != null)
                {
                    _upMoverScript.gameObject.SetActive(true);
                }

                if (_tvLight != null)
                {
                    _tvLight.gameObject.SetActive(false);
                }

                break;
            case TVState.OnWithoutText:
                _screenObject.SetActive(true);
                SetIsHiddenForLinePresenters(true);

                if (_tvEffectObject != null)
                {
                    _tvEffectObject.SetActive(true);
                }

                if (oldTVState is TVState.Off)
                {
                    ContinueTalking();
                }

                if (_downMoverScript != null)
                {
                    _downMoverScript.gameObject.SetActive(true);
                }

                if (_upMoverScript != null)
                {
                    _upMoverScript.gameObject.SetActive(true);
                }

                if (_tvLight != null)
                {
                    _tvLight.gameObject.SetActive(true);
                }

                break;
            case TVState.OnWithText:
                _screenObject.SetActive(true);
                SetIsHiddenForLinePresenters(false);

                if (_tvEffectObject != null)
                {
                    _tvEffectObject.SetActive(true);
                }

                if (_downMoverScript != null)
                {
                    _downMoverScript.gameObject.SetActive(true);
                }

                if (_upMoverScript != null)
                {
                    _upMoverScript.gameObject.SetActive(false);
                }

                if (_tvLight != null)
                {
                    _tvLight.gameObject.SetActive(true);
                }

                break;
        }
    }

    private void SetIsHiddenForLinePresenters(bool isHidden)
    {
        for (int i = 0; i < LinePresenterScript.CurrentLinePresenterScripts.Count; i++)
        {
            LinePresenterScript linePresenterScript = LinePresenterScript.CurrentLinePresenterScripts[i];

            if (linePresenterScript.TalkingScript == this)
            {
                linePresenterScript.SetHidden(isHidden);
            }
        }
    }

    protected override GameObject PresentLine(Line line, Colors colors = Colors.Gray, bool forDialogue = false)
    {
        GameObject linePresenter = base.PresentLine(line, colors, forDialogue);

        if (_tvState is TVState.OnWithoutText)
        {
            if (linePresenter.TryGetComponent(out LinePresenterScript linePresenterScript))
            {
                linePresenterScript.SetHidden(true);
            }
        }

        return linePresenter;
    }

    private void ValidateLinesType()
    {
        foreach (var lineSet in _chatterboxScript.LineSets)
        {
            foreach (var line in lineSet.Lines)
            {
                if (!(line is TVLine))
                {
                    Debug.LogError("Line " + line.name + " is not TVLine type");
                }
            }
        }
    }

    public override void SetLineSets(List<LineSet> lineSets)
    {
        base.SetLineSets(lineSets);

        if (_chatterboxScript.LineSets.Count > 0 && _chatterboxScript.LineSets[0].Lines.Length > 0)
        {
            SetTVScreen(_chatterboxScript.LineSets[0].Lines[0] as TVLine);
        }
    }

    protected override void NextLine()
    {
        base.NextLine();

        if (_chatterboxScript.LineSets.Count == 0)
        {
            SetTVScreen(null);
            return;
        }

        SetTVScreen(_chatterboxScript.LineSets[CurrentLineSetIndex].Lines[CurrentLinesWrapper.CurrentLineIndex] as TVLine);
    }

    protected override void NextLineSet()
    {
        base.NextLineSet();

        if (_chatterboxScript.LineSets.Count == 0)
        {
            SetTVScreen(null);
            return;
        }

        SetTVScreen(_chatterboxScript.LineSets[CurrentLineSetIndex].Lines[0] as TVLine);
    }

    private void SetTVScreen(TVLine tvLine)
    {
        if (tvLine == null || tvLine.TVScreenSprites == null)
        {
            _isAnimated = false;
            _screenAnimator.enabled = true;
            _screenAnimator.Play("Noise");
        }
        else
        {
            if (tvLine.TVScreenSprites.Count == 0)
            {
                Debug.LogError("No TVScreenSprites!");
                _isAnimated = false;
                return;
            }

            if (tvLine.TVScreenSprites.Count == 1)
            {
                _isAnimated = false;
                _screenAnimator.enabled = false;
                _screenRenderer.sprite = tvLine.TVScreenSprites[0];
            }
            else
            {
                _isAnimated = true;
                _screenAnimator.enabled = false;
                _isLineLooped = tvLine.IsLooped;

                if (tvLine.IsLooped)
                {
                    _currentAnimationStep = 0.5f;
                }
                else
                {
                    _currentAnimationStep = tvLine.Duration / (tvLine.TVScreenSprites.Count + 1);
                }

                _timeLeftTillNextAnimationStep = _currentAnimationStep;

                _tvScreenSprites = tvLine.TVScreenSprites;

                _currentTVScreenSpriteIndex = 0;
                _screenRenderer.sprite = _tvScreenSprites[_currentTVScreenSpriteIndex];
            }
        }
    }

    private void UpdateTVScreen()
    {
        if (_isAnimated == false || _tvState is TVState.Off)
        {
            return;
        }

        _timeLeftTillNextAnimationStep -= Time.deltaTime;

        if (_timeLeftTillNextAnimationStep <= 0f)
        {
            if (_currentTVScreenSpriteIndex + 1 == _tvScreenSprites.Count)
            {
                if (_isLineLooped == false)
                {
                    return;
                }

                _currentTVScreenSpriteIndex = 0;
            }
            else
            {
                _currentTVScreenSpriteIndex += 1;
            }

            _timeLeftTillNextAnimationStep = _currentAnimationStep;
            _screenRenderer.sprite = _tvScreenSprites[_currentTVScreenSpriteIndex];
        }
    }

    protected override void Update()
    {
        base.Update();

        UpdateTVScreen();
    }
}
