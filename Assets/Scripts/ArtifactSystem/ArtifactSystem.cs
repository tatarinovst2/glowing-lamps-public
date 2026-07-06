using System.Collections.Generic;
using Kit.Saving;
using UnityEngine;

public class ArtifactSystem : MonoBehaviour, ISaveable
{
    private static ArtifactSystem _instance;
    public static ArtifactSystem Instance => _instance;

    [SerializeField]
    private List<Artifact> _allArtifacts;
    public List<Artifact> AllArtifacts => _allArtifacts;

    private int _maxEquippedArtifacts = 3;
    public int MaxEquippedArtifacts => _maxEquippedArtifacts;

    public int EquippedArtifactsCount => _allArtifacts.FindAll(artifact => artifact.IsEquipped).Count;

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

    public void UnlockArtifact(Artifact artifact)
    {
        if (artifact.IsUnlocked == false)
        {
            artifact.Unlock();
            GLUIAdderPresenterControllerScript.Instance.ShowArtifact(artifact);
        }
    }

    public void RemoveArtifact(Artifact artifact)
    {
        if (artifact.IsUnlocked)
        {
            artifact.RemoveUnlock();
        }
    }

    public bool IsArtifactUnlocked(Artifact artifact)
    {
        return artifact.IsUnlocked;
    }

    public bool IsArtifactUnlocked(string artifactName)
    {
        foreach (Artifact artifact in _allArtifacts)
        {
            if (artifact.ArtifactName == artifactName && artifact.IsUnlocked)
            {
                return true;
            }
        }

        return false;
    }

    public void EquipArtifact(Artifact artifact)
    {
        if (artifact.IsUnlocked == false)
        {
            Debug.LogError("Cannot equip artifact that is not unlocked: " + artifact.ArtifactName);
            return;
        }

        if (artifact.IsEquipped == false)
        {
            artifact.Equip();
        }
    }

    public void UnequipArtifact(Artifact artifact)
    {
        if (artifact.IsEquipped)
        {
            artifact.Unequip();
        }
    }

    public Artifact ArtifactWithName(string artifactName)
    {
        foreach (Artifact artifact in _allArtifacts)
        {
            if (artifact.ArtifactName == artifactName)
            {
                return artifact;
            }
        }

        return null;
    }

    public bool IsArtifactEquipped(Artifact artifact)
    {
        return artifact.IsEquipped;
    }

    public bool IsArtifactEquipped(string artifactName)
    {
        foreach (Artifact artifact in _allArtifacts)
        {
            if (artifact.ArtifactName == artifactName && artifact.IsEquipped)
            {
                return true;
            }
        }

        return false;
    }

    public int UnlockedArtifactsCount()
    {
        int count = 0;

        foreach (Artifact artifact in _allArtifacts)
        {
            if (artifact.IsUnlocked)
            {
                count++;
            }
        }

        return count;
    }

    public void Save()
    {
        foreach (Artifact artifact in _allArtifacts)
        {
            artifact.Save();
        }
    }

    public void Load()
    {
        foreach (Artifact artifact in _allArtifacts)
        {
            artifact.Load();
        }
    }
}
