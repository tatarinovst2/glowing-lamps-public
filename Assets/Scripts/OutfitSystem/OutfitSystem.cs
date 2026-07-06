using System;
using System.Collections.Generic;
using Kit.Interaction;
using Kit.Messages;
using Kit.Saving;
using Kit.UI;
using UnityEngine;

public class OutfitSystem : MonoBehaviour, ISaveable
{
    private static OutfitSystem _instance;
    public static OutfitSystem Instance => _instance;

    [SerializeField]
    private Outfit _defaultOutfit;
    public Outfit DefaultOutfit => _defaultOutfit;

    private Outfit _currentOutfit;
    public Outfit CurrentOutfit => _currentOutfit;

    [SerializeField]
    private List<Outfit> _allOutfits;

    [SerializeField]
    private List<Outfit> _availableOutfits;

    [SerializeField]
    private List<AudioClip> _outfitChangeClips;

    private List<Outfit> _unlockedOutfits = new();
    public List<Outfit> UnlockedOutfits => _unlockedOutfits;

    public delegate void OnOutfitUnlocked(Outfit outfit);
    public static event OnOutfitUnlocked OnOutfitUnlockedEvent;

    private void Awake()
    {
        _instance = this;
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    private void Start()
    {
        if (_defaultOutfit == null)
        {
            Debug.LogError("OutfitSystem: Default outfit is not set.");
            return;
        }

        PlayerScript.Instance.SetOutfit(_defaultOutfit);
        _currentOutfit = _defaultOutfit;

        if (_unlockedOutfits.Contains(_defaultOutfit) == false)
        {
            _unlockedOutfits.Add(_defaultOutfit);
        }
    }

    public void EquipOutfit(Outfit outfit)
    {
        if ((_unlockedOutfits.Contains(outfit) &&
            _availableOutfits.Contains(outfit)) == false)
        {
            Debug.LogError("OutfitSystem: Outfit " + outfit.OutfitName + " is not unlocked or not available.");
            return;
        }

        PlayerScript.Instance.SetOutfit(outfit);
        _currentOutfit = outfit;

        if (_outfitChangeClips.Count > 0)
        {
            AudioClip clip = _outfitChangeClips[UnityEngine.Random.Range(0, _outfitChangeClips.Count)];
            InteractionSoundScript.Instance.PlayActionSound(clip);
        }
    }

    public void UnlockOutfit(Outfit outfit)
    {
        if (_unlockedOutfits.Contains(outfit) == false &&
            _allOutfits.Contains(outfit))
        {
            _unlockedOutfits.Add(outfit);
            UIMessagePresenterControllerScript.Instance.ShowMessage(
                MessageSystem.Instance.GetMessage("outfit_received").TextData.StringForCurrentLanguage() + " " + outfit.OutfitDescription.StringForCurrentLanguage());
            OnOutfitUnlockedEvent?.Invoke(outfit);
        }
    }

    public bool HasUnlockedOutfit(Outfit outfit)
    {
        if (_unlockedOutfits.Contains(outfit))
        {
            return true;
        }

        return false;
    }

    public bool HasUnlockedOutfit(string outfitName)
    {
        foreach (Outfit outfit in _unlockedOutfits)
        {
            if (outfit.OutfitName == outfitName)
            {
                return true;
            }
        }

        return false;
    }

    public Outfit GetOutfitByName(string outfitName)
    {
        foreach (Outfit outfit in _allOutfits)
        {
            if (outfit.OutfitName == outfitName)
            {
                return outfit;
            }
        }

        return null;
    }

    public void Save()
    {
        foreach (Outfit outfit in _allOutfits)
        {
            if (_unlockedOutfits.Contains(outfit) ||
                outfit == _defaultOutfit)
            {
                SaveSystem.SavePrefs.SetBool("OutfitSystem" + outfit.OutfitName + "IsUnlocked", true);
            }
            else
            {
                SaveSystem.SavePrefs.SetBool("OutfitSystem" + outfit.OutfitName + "IsUnlocked", false);
            }

            if (outfit == _currentOutfit)
            {
                SaveSystem.SavePrefs.SetString("OutfitSystem" + "CurrentOutfit", outfit.OutfitName);
            }
        }
    }

    public void Load()
    {
        _unlockedOutfits = new List<Outfit>();

        foreach (Outfit outfit in _allOutfits)
        {
            if (SaveSystem.SavePrefs.GetBool("OutfitSystem" + outfit.OutfitName + "IsUnlocked", false) ||
                outfit == _defaultOutfit)
            {
                _unlockedOutfits.Add(outfit);
            }
        }

        string currentOutfitName = SaveSystem.SavePrefs.GetString("OutfitSystem" + "CurrentOutfit", _defaultOutfit.OutfitName);
        _currentOutfit = _defaultOutfit;

        foreach (Outfit outfit in _allOutfits)
        {
            if (outfit.OutfitName == currentOutfitName)
            {
                _currentOutfit = outfit;
                break;
            }
        }
    }
}
