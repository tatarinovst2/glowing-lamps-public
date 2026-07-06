using System.Collections.Generic;
using Kit.Localization;
using Kit.Messages;
using Kit.UI;
using UnityEngine;
using UnityEngine.UI;

public class UIArtifactsScript : UIButtonPresenterListScript
{
    [SerializeField]
    private GameObject _buttonPrefab;
    [SerializeField]
    private UIStack _equippedStack;
    [SerializeField]
    private UIStack _unlockedStack;
    [SerializeField]
    private Message _modeNameMessage;
    [SerializeField]
    private UITextPresenterScript _modeNameTextPresenterScript;
    [SerializeField]
    private Message _equippedMessage;
    [SerializeField]
    private UITextPresenterScript _equippedTextPresenterScript;
    [SerializeField]
    private Image _selectedArtifactSpriteImage;
    [SerializeField]
    private UITextPresenterScript _selectedArtifactNameTextPresenterScript;
    [SerializeField]
    private UITextPresenterScript _selectedArtifactDescriptionTextPresenterScript;
    [SerializeField]
    private Message _noArtifactsMessage;
    [SerializeField]
    private Artifact _noSlotArtifact;
    [SerializeField]
    private AudioClip _errorSoundClip;

    public delegate void OnArtifactsQuit();
    public static OnArtifactsQuit OnArtifactsQuitEvent;

    protected override void Start()
    {
        base.Start();

        if (_modeNameTextPresenterScript != null && _modeNameMessage != null)
        {
            _modeNameTextPresenterScript.SetTextData(_modeNameMessage.TextData);
        }

        if (_equippedTextPresenterScript != null && _equippedMessage != null)
        {
            _equippedTextPresenterScript.SetTextData(_equippedMessage.TextData);
        }
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        GenerateButtonPresenters();
    }

    private void GenerateButtonPresenters()
    {
        for (int i = 0; i < UIButtonScripts.Count; i++)
        {
            if (_equippedStack.Contains(UIButtonScripts[i].gameObject))
            {
                _equippedStack.RemoveStackable(UIButtonScripts[i].gameObject);
            }

            if (_unlockedStack.Contains(UIButtonScripts[i].gameObject))
            {
                _unlockedStack.RemoveStackable(UIButtonScripts[i].gameObject);
            }
        }

        for (int i = _equippedStack.transform.childCount - 1; i >= 0; i--)
        {
            Destroy(_equippedStack.transform.GetChild(i).gameObject);
        }

        for (int i = _unlockedStack.transform.childCount - 1; i >= 0; i--)
        {
            Destroy(_unlockedStack.transform.GetChild(i).gameObject);
        }

        UIButtonScripts.Clear();

        List<Artifact> unlockedArtifacts = ArtifactSystem.Instance.AllArtifacts.FindAll(artifact => artifact.IsUnlocked);
        List<Artifact> equippedArtifacts = ArtifactSystem.Instance.AllArtifacts.FindAll(artifact => artifact.IsEquipped);

        foreach (Artifact artifact in equippedArtifacts)
        {
            GameObject buttonObject = Instantiate(_buttonPrefab, _equippedStack.transform);
            UIImageButtonScript buttonScript = buttonObject.GetComponent<UIImageButtonScript>();
            buttonScript.UIImagePresenterScript.SetSprite(artifact.ArtifactSprite);
            buttonScript.SetButtonName($"equipped_{artifact.ArtifactName}");
            UIButtonScripts.Add(buttonScript);
            _equippedStack.AddStackable(buttonObject);
        }

        foreach (Artifact artifact in unlockedArtifacts)
        {
            if (artifact.IsEquipped)
            {
                
            }

            GameObject buttonObject = Instantiate(_buttonPrefab, _unlockedStack.transform);
            UIImageButtonScript buttonScript = buttonObject.GetComponent<UIImageButtonScript>();
            buttonScript.UIImagePresenterScript.SetSprite(artifact.ArtifactSprite);
            buttonScript.SetButtonName($"unlocked_{artifact.ArtifactName}");
            UIButtonScripts.Add(buttonScript);
            _unlockedStack.AddStackable(buttonObject);
        }

        // Fill empty slots

        int emptySlots = ArtifactSystem.Instance.MaxEquippedArtifacts - equippedArtifacts.Count;

        for (int i = 0; i < emptySlots; i++)
        {
            GameObject buttonObject = Instantiate(_buttonPrefab, _equippedStack.transform);
            UIImageButtonScript buttonScript = buttonObject.GetComponent<UIImageButtonScript>();
            buttonScript.UIImagePresenterScript.SetSprite(_noSlotArtifact.ArtifactSprite);
            buttonScript.SetButtonName($"equipped_{_noSlotArtifact.ArtifactName}");
            UIButtonScripts.Add(buttonScript);
            _equippedStack.AddStackable(buttonObject);
        }
    }

    protected override void Context()
    {
        base.Context();

        if (ArtifactSystem.Instance.UnlockedArtifactsCount() == 0)
        {
            _selectedArtifactSpriteImage.sprite = null;
            _selectedArtifactSpriteImage.enabled = false;

            _selectedArtifactNameTextPresenterScript.SetTextData(new TextData(""));
            _selectedArtifactDescriptionTextPresenterScript.SetTextData(_noArtifactsMessage.TextData);
        }
        else
        {
            if (ChosenElementNumber < 0 || ChosenElementNumber >= UIButtonScripts.Count)
            {
                Debug.LogError("ChosenElementNumber is out of range in UIArtifactsScript Context.");
                return;
            }

            UIButtonScript selectedButton = UIButtonScripts[ChosenElementNumber];

            if (selectedButton.ButtonName.StartsWith("equipped_"))
            {
                string artifactName = selectedButton.ButtonName.Substring("equipped_".Length);
                Artifact artifact = null;

                if (artifactName != "empty")
                {
                    artifact = ArtifactSystem.Instance.ArtifactWithName(artifactName);
                }

                if (artifact != null)
                {
                    _selectedArtifactSpriteImage.sprite = artifact.ArtifactSprite;
                    _selectedArtifactSpriteImage.enabled = true;

                    _selectedArtifactNameTextPresenterScript.SetTextData(artifact.ArtifactNameTextData);
                    _selectedArtifactDescriptionTextPresenterScript.SetTextData(artifact.DescriptionTextData);
                }
                else
                {
                    // Empty slot
                    _selectedArtifactSpriteImage.sprite = _noSlotArtifact.ArtifactSprite;
                    _selectedArtifactSpriteImage.enabled = true;

                    _selectedArtifactNameTextPresenterScript.SetTextData(_noSlotArtifact.ArtifactNameTextData);
                    _selectedArtifactDescriptionTextPresenterScript.SetTextData(_noSlotArtifact.DescriptionTextData);
                }
            }
            else if (selectedButton.ButtonName.StartsWith("unlocked_"))
            {
                string artifactName = selectedButton.ButtonName.Substring("unlocked_".Length);
                Artifact artifact = ArtifactSystem.Instance.ArtifactWithName(artifactName);

                if (artifact != null)
                {
                    _selectedArtifactSpriteImage.sprite = artifact.ArtifactSprite;
                    _selectedArtifactSpriteImage.enabled = true;

                    _selectedArtifactNameTextPresenterScript.SetTextData(artifact.ArtifactNameTextData);
                    _selectedArtifactDescriptionTextPresenterScript.SetTextData(artifact.DescriptionTextData);
                }
            }
        }
    }

    protected override void UpdateStates()
    {
        // Clear
        for (int i = 0; i < UIButtonScripts.Count; i++)
        {
            UIButtonScripts[i].SetState(ButtonPresenterState.Disabled);
        }

        // Set state
        for (int i = 0; i < UIButtonScripts.Count; i++)
        {
            Artifact artifact = null;

            if (UIButtonScripts[i].ButtonName.StartsWith("equipped_"))
            {
                string artifactName = UIButtonScripts[i].ButtonName.Substring("equipped_".Length);

                if (artifactName != "empty")
                {
                    artifact = ArtifactSystem.Instance.ArtifactWithName(artifactName);
                }
            }
            else if (UIButtonScripts[i].ButtonName.StartsWith("unlocked_"))
            {
                string artifactName = UIButtonScripts[i].ButtonName.Substring("unlocked_".Length);
                artifact = ArtifactSystem.Instance.ArtifactWithName(artifactName);
            }

            if (ChosenElementNumber == i)
            {
                if (artifact != null && artifact.IsEquipped)
                {
                    UIButtonScripts[i].SetState(ButtonPresenterState.SecondaryChosen);
                }
                else
                {
                    UIButtonScripts[i].SetState(ButtonPresenterState.PrimaryChosen);
                }
            }
            else
            {
                if (artifact != null && artifact.IsEquipped)
                {
                    UIButtonScripts[i].SetState(ButtonPresenterState.Secondary);
                }
                else
                {
                    UIButtonScripts[i].SetState(ButtonPresenterState.Primary);
                }
            }
        }
    }

    protected override void Action(UIButtonScript uiButtonScript)
    {
        string buttonName = uiButtonScript.ButtonName;

        if (buttonName.StartsWith("equipped_"))
        {
            string artifactName = buttonName.Substring("equipped_".Length);
            Artifact artifact = null;

            if (artifactName != "empty")
            {
                artifact = ArtifactSystem.Instance.ArtifactWithName(artifactName);
            }

            if (artifact != null)
            {
                ArtifactSystem.Instance.UnequipArtifact(artifact);
                UpdateButtonUsingArtifact(_noSlotArtifact, (UIImageButtonScript)uiButtonScript);
            }
        }
        else if (buttonName.StartsWith("unlocked_"))
        {
            string artifactName = buttonName.Substring("unlocked_".Length);
            Artifact artifact = ArtifactSystem.Instance.ArtifactWithName(artifactName);

            if (artifact != null)
            {
                if (artifact.IsEquipped == false)
                {
                    if (ArtifactSystem.Instance.EquippedArtifactsCount >=
                        ArtifactSystem.Instance.MaxEquippedArtifacts)
                    {
                        if (_errorSoundClip != null)
                        {
                            UIAudioSource.Instance.Play(_errorSoundClip);
                        }

                        return;
                    }

                    ArtifactSystem.Instance.EquipArtifact(artifact);

                    foreach (UIImageButtonScript buttonScript in
                             UIButtonScripts) // Find an empty equipped slot to update
                    {
                        if (buttonScript.ButtonName == $"equipped_{_noSlotArtifact.ArtifactName}")
                        {
                            UpdateButtonUsingArtifact(artifact, buttonScript);
                            break;
                        }
                    }
                }
                else
                {
                    ArtifactSystem.Instance.UnequipArtifact(artifact);

                    foreach (UIImageButtonScript buttonScript in
                             UIButtonScripts) // Find the equipped slot to update
                    {
                        if (buttonScript.ButtonName == $"equipped_{artifact.ArtifactName}")
                        {
                            UpdateButtonUsingArtifact(_noSlotArtifact, buttonScript);
                            break;
                        }
                    }
                }
            }
        }
    }

    private void UpdateButtonUsingArtifact(Artifact artifact, UIImageButtonScript uiImageButtonScript)
    {
        uiImageButtonScript.UIImagePresenterScript.SetSprite(artifact.ArtifactSprite);

        if (uiImageButtonScript.ButtonName.StartsWith("equipped_"))
        {
            uiImageButtonScript.SetButtonName($"equipped_{artifact.ArtifactName}");
        }
        else
        {
            uiImageButtonScript.SetButtonName($"unlocked_{artifact.ArtifactName}");
        }
    }

    public override void Quit()
    {
        OnArtifactsQuitEvent?.Invoke();
    }
}
