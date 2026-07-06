using System;
using System.Collections.Generic;
using Kit.Saving;
using Kit.Settings;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
internal class CustomTrack
{
    [SerializeField]
    private string _trackName;
    public string TrackName => _trackName;
    [SerializeField]
    private AudioClip _clip;
    public AudioClip Clip => _clip;
}

public class MusicLevelController : MonoBehaviour, ISaveable
{
    private static MusicLevelController _instance;
    public static MusicLevelController Instance => _instance;

    [SerializeField]
    private AudioClip[] _explorationClips;
    // [SerializeField]
    // private AudioClip[] _enemyTerritoryClips;
    [SerializeField]
    private AudioClip[] _combatClips;
    [SerializeField]
    private CustomTrack[] _customTracks;

    [SerializeField]
    private bool _waitForLevelLabel;
    private bool _explorationMusicStarted;

    private AudioSource _audioSource;

    private List<CombatBotScript> _botsInCombatWithPlayer = new();
    private AudioClip _customTrack;

    private void Awake()
    {
        LevelLabelScript.OnLevelLabelActivatedEvent += OnLevelLabelActivated;
        CombatBotScript.OnCombatInitiatedEvent += OnCombatInitiated;
        CombatBotScript.OnCombatFinishedEvent += OnCombatFinished;
        BotScript.OnDeathOrUnconsiousStaticEvent += OnBotDeathOrUnconsious;
        SettingsScript.OnSettingsAppliedEvent += OnSettingsApplied;

        _audioSource = GetComponent<AudioSource>();
        _instance = this;
    }

    private void Start()
    {
        UpdateMusic();
    }

    private void OnDestroy()
    {
        LevelLabelScript.OnLevelLabelActivatedEvent -= OnLevelLabelActivated;
        CombatBotScript.OnCombatInitiatedEvent -= OnCombatInitiated;
        CombatBotScript.OnCombatFinishedEvent -= OnCombatFinished;
        BotScript.OnDeathOrUnconsiousStaticEvent -= OnBotDeathOrUnconsious;
        SettingsScript.OnSettingsAppliedEvent -= OnSettingsApplied;

        if (_instance == this)
        {
            _instance = null;
        }
    }

    private void OnSettingsApplied()
    {
        LoadMusicVolume();
    }

    private void LoadMusicVolume()
    {
        SlidableSetting musicVolumeSetting = (SlidableSetting)SettingsScript.Instance.SettingWithName("Music volume");
        _audioSource.volume = musicVolumeSetting.CurrentValue / 400f;
    }

    private void OnDisable()
    {
        _audioSource.Stop();
    }

    private void OnEnable()
    {
        UpdateMusic();
    }

    private void OnLevelLabelActivated()
    {
        if (_waitForLevelLabel)
        {
            _explorationMusicStarted = true;
            UpdateMusic();
        }
    }

    private void OnCombatInitiated(CombatBotScript combatBotScript)
    {
        if (_botsInCombatWithPlayer.Contains(combatBotScript) == false &&
            combatBotScript.HostileTarget != null &&
            combatBotScript.HostileTarget.ReturnHumanoidType() == HumanoidType.Player)
        {
            _botsInCombatWithPlayer.Add(combatBotScript);
        }

        UpdateMusic();
    }

    private void OnCombatFinished(CombatBotScript combatBotScript)
    {
        if (_botsInCombatWithPlayer.Contains(combatBotScript))
        {
            _botsInCombatWithPlayer.Remove(combatBotScript);
        }
        
        UpdateMusic();
    }

    public void PlayCustomMusicTrack(string trackName)
    {
        foreach (CustomTrack customTrack in _customTracks)
        {
            if (customTrack.TrackName == trackName)
            {
                _customTrack = customTrack.Clip;
                break;
            }
        }

        UpdateMusic();
    }

    public void StopCustomMusicTrack()
    {
        _customTrack = null;
        UpdateMusic();
    }

    private void OnBotDeathOrUnconsious(BotScript botScript)
    {
        if (botScript is CombatBotScript == false)
        {
            return;
        }

        CombatBotScript combatBotScript = (CombatBotScript)botScript;

        if (_botsInCombatWithPlayer.Contains(combatBotScript))
        {
            _botsInCombatWithPlayer.Remove(combatBotScript);
        }

        UpdateMusic();
    }

    private void UpdateMusic()
    {
        if (_botsInCombatWithPlayer.Count > 0)
        {
            _audioSource.clip = _combatClips[Random.Range(0, _combatClips.Length)];
        }
        else
        {
            if (_customTrack != null)
            {
                _audioSource.clip = _customTrack;
            }
            else
            {
                if (_explorationMusicStarted || _waitForLevelLabel == false)
                {
                    _audioSource.clip = _explorationClips[Random.Range(0, _explorationClips.Length)];
                }
            }
        }

        if (_audioSource.isPlaying == false)
        {
            _audioSource.Play();
        }
    }

    public void Save()
    {
        if (_waitForLevelLabel)
        {
            SaveSystem.SavePrefs.SetBool("ExplorationMusicStarted", _explorationMusicStarted, sceneSensitive: true);
        }
    }

    public void Load()
    {
        if (_waitForLevelLabel)
        {
            _explorationMusicStarted = SaveSystem.SavePrefs.GetBool("ExplorationMusicStarted", sceneSensitive: true);
        }

        UpdateMusic();
    }
}
