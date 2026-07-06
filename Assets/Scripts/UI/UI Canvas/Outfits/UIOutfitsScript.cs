using System.Collections.Generic;
using Kit.Messages;
using Kit.UI;
using UnityEngine;

public class UIOutfitsScript : UIButtonPresenterListScript
{
    [SerializeField]
    private GameObject _buttonPrefab;
    [SerializeField]
    private UIStack _stackScript;
    [SerializeField]
    private UITextPresenterScript _modeNameTextPresenterScript;
    [SerializeField]
    private Message _modeNameMessage;
    [SerializeField]
    private UITextPresenterScript _noOutfitsTextPresenterScript;
    [SerializeField]
    private Message _noOutfitsMessage;

    public delegate void OnOutfitsQuit();
    public static OnOutfitsQuit OnOutfitsQuitEvent;

    protected override void Start()
    {
        base.Start();

        if (_modeNameTextPresenterScript != null && _modeNameMessage != null)
        {
            _modeNameTextPresenterScript.SetTextData(_modeNameMessage.TextData);
        }

        if (_noOutfitsTextPresenterScript != null && _noOutfitsMessage != null)
        {
            _noOutfitsTextPresenterScript.SetTextData(_noOutfitsMessage.TextData);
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
            _stackScript.RemoveStackable(UIButtonScripts[i].gameObject);
        }

        for (int i = _stackScript.transform.childCount - 1; i >= 0; i--)
        {
            Destroy(_stackScript.transform.GetChild(i).gameObject);
        }

        UIButtonScripts.Clear();

        List<Outfit> unlockedOutfits = OutfitSystem.Instance.UnlockedOutfits;

        if (unlockedOutfits.Count < 2)
        {
            _noOutfitsTextPresenterScript.gameObject.SetActive(true);
            return;
        }
        else
        {
            _noOutfitsTextPresenterScript.gameObject.SetActive(false);
        }

        foreach (Outfit outfit in unlockedOutfits)
        {
            GameObject button = Instantiate(_buttonPrefab, _stackScript.transform);
            UIImageButtonScript uiImageButtonScript = button.GetComponent<UIImageButtonScript>();
            uiImageButtonScript.UIImagePresenterScript.SetSprite(outfit.Sprite);
            UIButtonScripts.Add(uiImageButtonScript);
            _stackScript.AddStackable(uiImageButtonScript.gameObject);
        }
    }

    protected override void Action(int buttonNumber)
    {
        base.Action(buttonNumber);

        if (buttonNumber > UIButtonScripts.Count)
        {
            return;
        }

        if (OutfitSystem.Instance.UnlockedOutfits.Count < buttonNumber)
        {
            Debug.LogError("Button number " + buttonNumber + " is out of range of unlocked outfits.");
            return;
        }

        OutfitSystem.Instance.EquipOutfit(OutfitSystem.Instance.UnlockedOutfits[buttonNumber]);
        Quit();
    }

    public override void Quit()
    {
        OnOutfitsQuitEvent?.Invoke();
    }
}
