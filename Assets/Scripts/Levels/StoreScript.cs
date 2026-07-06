using System;
using System.Collections;
using System.Collections.Generic;
using Kit.Dialogue;
using Kit.Effects;
using UnityEngine;
using Kit.Localization;
using Kit.UI;
using Kit.Messages;
using Kit.Items;
using Kit.Lines;
using Kit.Saving;
using UnityEngine.Serialization;

[System.Serializable]
public class StoreLeavingTurnAround
{
    [SerializeField]
    private string _lastNodeName;
    public string LastNodeName => _lastNodeName;
    [SerializeField]
    private Vector2 _position;
    public Vector2 Position => _position;
    [SerializeField]
    private bool _isFlipped;
    public bool IsFlipped => _isFlipped;
}

public class StoreScript : MonoBehaviour, ISaveable
{
    [UnityEngine.Serialization.FormerlySerializedAs("sellerScript")]
    [SerializeField]
    private BotScript _sellerScript;
    [SerializeField]
    private List<BotScript> _guardScripts = new();
    [SerializeField]
    private string _protectionGroupName;
    public string ProtectionGroupName => _protectionGroupName;
    [UnityEngine.Serialization.FormerlySerializedAs("productScripts")]
    [SerializeField]
    private List<GameObject> _productObjects = new();
    [SerializeField]
    private bool _splitIntoLegalAndIllegalZones;
    [SerializeField]
    private List<TeleporterProtectionScript> _teleporterProtectionScripts = new();
    [SerializeField]
    private List<ButtonObjectScript> _alarmButtonScripts = new();
    [SerializeField]
    private DialogueStarter _playerPressedAlarmDialogueStarter;
    [SerializeField]
    private List<StoreTriggerSpaceScript> _storeTriggerSpaceScripts = new();
    [SerializeField]
    private AudioSource _alarmAudioSource;
    [SerializeField]
    private Sprite _bagSprite;
    [SerializeField]
    private Color _bagOverLimitBackgroundColor;
    [SerializeField]
    private Color _bagOverLimitTextAndBorderColor;
    [SerializeField]
    private List<LightScript> _lightScriptsToChangeColor = new();
    private List<Color> _defaultLightColors = new();

    private StoreTriggerSpaceScript _lastTriggeredStoreTriggerSpaceScript;

    private List<IProductable> _productables = new();
    private List<IProductable> _takenProductables = new();

    [SerializeField]
    private string _proceedWithPaymentResponseName = "seller_player_pay_response";
    [SerializeField]
    private string _leaveProductsResponseName = "seller_player_leave_products_response";

    private UIStaticItemPresenterScript _moneyPresenterScript;
    private UITextPresenterScript _bagAmountPresenterScript;

    private bool _isStoreBeingLooted;
    public bool IsStoreBeingLooted => _isStoreBeingLooted;

    private void SetIsStoreBeingLooted(bool isStoreBeingLooted)
    {
        _isStoreBeingLooted = isStoreBeingLooted;

        if (!string.IsNullOrEmpty(_protectionGroupName))
        {
            ProtectionSystem.Instance.TriggerProtection(_protectionGroupName);
        }
    }

    private bool _isAlarmOn;
    public bool IsAlarmOn => _isAlarmOn;

    private bool _accessToIllegalZoneProvided;
    public bool AccessToIllegalZoneProvided => _accessToIllegalZoneProvided;
    private int _timesAlarmButtonPressed;

    private bool _takingOverLimitAllowed = false;
    public bool TakingOverLimitAllowed => _takingOverLimitAllowed;

    public void SetTakingOverLimitAllowed(bool takingOverLimitAllowed)
    {
        _takingOverLimitAllowed = takingOverLimitAllowed;
    }

    private int _paymentPriceOverall;
    public int PaymentPriceOverall => _paymentPriceOverall;

    private Color _originalBagBackgroundColor;
    private Color _originalBagTextAndBorderColor;

    private void Awake()
    {
        for (int i = 0; i < _productObjects.Count; i++)
        {
            if (_productObjects[i].TryGetComponent<IProductable>(out var productable))
            {
                _productables.Add(productable);
            }
            else
            {
                Debug.Log("StoreScript - Awake() - error - no productable for: " + _productObjects[i].name);
            }
        }

        foreach (IProductable productable in _productables)
        {
            productable.Configure(this);
        }

        DialogueSystem.OnPlayerResponseHasBeenChosenEvent += PlayerResponseHasBeenHasBeenChosen;
        DialogueSystem.OnDialogueDidExitEvent += DialogueHasExited;
        DialogueStarter.OnDialogueExecuteEvent += DialogueWillExecute;
    }

    private void Start()
    {
        foreach (ButtonObjectScript alarmButtonScript in _alarmButtonScripts)
        {
            alarmButtonScript.OnButtonPressedEvent += OnAlarmButtonPressed;
        }

        _sellerScript.OnGetDamageEvent += OnStoreBotGotDamaged;
        _sellerScript.OnGotPunchedEvent += OnStoreBotGotPunched;

        foreach (BotScript guardScript in _guardScripts)
        {
            guardScript.OnGetDamageEvent += OnStoreBotGotDamaged;
            guardScript.OnGotPunchedEvent += OnStoreBotGotPunched;
        }

        foreach (StoreTriggerSpaceScript storeTriggerSpaceScript in _storeTriggerSpaceScripts)
        {
            storeTriggerSpaceScript.OnStoreTriggerFireEvent += TriggerSpaceHasFired;
        }
    }

    private void OnDestroy()
    {
        DialogueSystem.OnPlayerResponseHasBeenChosenEvent -= PlayerResponseHasBeenHasBeenChosen;
        DialogueSystem.OnDialogueDidExitEvent -= DialogueHasExited;
        DialogueStarter.OnDialogueExecuteEvent -= DialogueWillExecute;

        foreach (ButtonObjectScript alarmButtonScript in _alarmButtonScripts)
        {
            if (alarmButtonScript != null)
            {
                alarmButtonScript.OnButtonPressedEvent -= OnAlarmButtonPressed;
            }
        }

        if (_sellerScript != null)
        {
            _sellerScript.OnGetDamageEvent -= OnStoreBotGotDamaged;
            _sellerScript.OnGotPunchedEvent -= OnStoreBotGotPunched;
        }

        foreach (BotScript guardScript in _guardScripts)
        {
            if (guardScript != null)
            {
                guardScript.OnGetDamageEvent -= OnStoreBotGotDamaged;
                guardScript.OnGotPunchedEvent -= OnStoreBotGotPunched;
            }
        }

        foreach (StoreTriggerSpaceScript storeTriggerSpaceScript in _storeTriggerSpaceScripts)
        {
            if (storeTriggerSpaceScript != null)
            {
                storeTriggerSpaceScript.OnStoreTriggerFireEvent -= TriggerSpaceHasFired;
            }
        }
    }

    private void OnStoreBotGotDamaged(HumanoidScript humanoidScript, float damage, HumanoidScript attackerScript, bool lethal)
    {
        if (attackerScript != null && attackerScript.humanoidType != HumanoidType.Player) // Is something else
        {
            if (_isAlarmOn == false)
            {
                Alarm();
            }

            MakeHostileTowards(attackerScript);
            return;
        }

        if (_isAlarmOn == false)
        {
            Alarm();
        }

        SetIsStoreBeingLooted(true);
        HideBagAndMoneyInfo();
        MakeHostileTowards(PlayerScript.Instance);
    }

    private void OnStoreBotGotPunched(AttackObjectScript attackObjectScript, HumanoidScript attackerScript, AttackResult attackResult)
    {
        if (attackerScript != null && attackerScript.humanoidType != HumanoidType.Player) // Is something else
        {
            if (_isAlarmOn == false)
            {
                Alarm();
            }

            MakeHostileTowards(attackerScript);
            return;
        }

        if (_isAlarmOn == false)
        {
            Alarm();
        }

        SetIsStoreBeingLooted(true);
        HideBagAndMoneyInfo();
        MakeHostileTowards(PlayerScript.Instance);
    }

    private void Alarm(bool pressedByPlayer = false) // If is pressed by player, then no need to play the button animation
    {
        _isAlarmOn = true;

        foreach (TeleporterProtectionScript teleporterProtectionScript in _teleporterProtectionScripts)
        {
            teleporterProtectionScript.SetIsActivated(true);
        }

        if (_alarmAudioSource != null)
        {
            _alarmAudioSource.Play();
        }

        _defaultLightColors.Clear();

        foreach (LightScript lightScript in _lightScriptsToChangeColor)
        {
            _defaultLightColors.Add(lightScript.LightSource.color);
            lightScript.LightSource.color = Color.red;
        }

        if (pressedByPlayer)
        {
            return;
        }

        foreach (ButtonObjectScript alarmButtonScript in _alarmButtonScripts) // TODO: Only one button is more logical
        {
            alarmButtonScript.PlayPressedAnimation();
        }
    }

    private void DeactivateAlarm(bool pressedByPlayer = false)
    {
        _isAlarmOn = false;

        foreach (TeleporterProtectionScript teleporterProtectionScript in _teleporterProtectionScripts)
        {
            teleporterProtectionScript.SetIsActivated(false);
        }

        if (_alarmAudioSource != null)
        {
            _alarmAudioSource.Stop();
        }

        for (int i = 0; i < _lightScriptsToChangeColor.Count; i++)
        {
            _lightScriptsToChangeColor[i].LightSource.color = _defaultLightColors[i];
        }

        if (pressedByPlayer)
        {
            return;
        }

        foreach (ButtonObjectScript alarmButtonScript in _alarmButtonScripts) // TODO: Only one button is more logical
        {
            alarmButtonScript.PlayPressedAnimation();
        }
    }

    private void MakeHostileTowards(HumanoidScript humanoidScript)
    {
        foreach (BotScript guardScript in _guardScripts)
        {
            foreach (EntityRelationship entityRelationship in guardScript.Relationships)
            {
                if (entityRelationship.HumanoidScript == humanoidScript)
                {
                    entityRelationship.SetViewTowards(ViewTowards.AttackOnSight);

                    if (guardScript.State is not State.Combat and not State.GoingToCheck)
                    {
                        guardScript.RaiseAwareness(100f, humanoidScript.Position());
                    }
                }
            }
        }

        foreach (EntityRelationship entityRelationship in _sellerScript.Relationships)
        {
            if (entityRelationship.HumanoidScript == humanoidScript)
            {
                entityRelationship.SetViewTowards(ViewTowards.AttackOnSight);
            }
        }
    }

    private void OnAlarmButtonPressed()
    {
        if (_isStoreBeingLooted == false)
        {
            _timesAlarmButtonPressed += 1;

            if (_timesAlarmButtonPressed >= 2)
            {
                Alarm(true);
                SetIsStoreBeingLooted(true);
                HideBagAndMoneyInfo();
                MakeHostileTowards(PlayerScript.Instance);
            }
            else
            {
                if (_playerPressedAlarmDialogueStarter == null)
                {
                    Debug.Log("StoreScript - OnAlarmButtonPressed() - error - no dialogue starter");
                    return;
                }

                Alarm(true);
                _playerPressedAlarmDialogueStarter.Execute(_sellerScript.DialogueableNpcScript);
            }

            return;
        }

        if (_isAlarmOn)
        {
            DeactivateAlarm(true);
        }
        else
        {
            Alarm(true);
        }
    }

    private void ProceedWithPayment()
    {
        ItemCell moneyItemCell = ItemSystem.Instance.ReturnItemCellWithName(ItemType.Money);

        if (moneyItemCell == null)
        {
            Debug.Log("StoreScript - ProceedWithPayment() - error - no money item cell");
            return;
        }

        if (_paymentPriceOverall > moneyItemCell.CurrentAmount)
        {
            Message notEnoughMoneyMessage = MessageSystem.Instance.GetMessage("not_enough_money");

            if (notEnoughMoneyMessage != null)
            {
                MessageSystem.Instance.ShowMessage(notEnoughMoneyMessage);
                return;
            }

            Debug.Log("StoreScript - ProceedWithPayment() - error - no not enough money message");
            return;
        }

        ItemSystem.Instance.TryUseItem(ItemType.Money, _paymentPriceOverall);
        _sellerScript.BotInventoryScript.TryAddItem(ItemType.Money, _paymentPriceOverall);

        _takenProductables.Clear();
        TryUpdateBagData();
    }

    private void ReturnProducts()
    {
        for (int i = _takenProductables.Count - 1; i >= 0; i--)
        {
            if (_takenProductables[i].TryReturn())
            {
                _takenProductables.RemoveAt(i);
            }
        }

        _takingOverLimitAllowed = false;

        TryUpdateBagData();
    }

    private void ShowBagAndMoneyInfo()
    {
        if (_bagAmountPresenterScript == null)
        {
            GameObject bagObject = UICanvasScript.CreateElement("UI/Presenters/Horizontal Text", new Vector2(780f, 320f));

            _bagAmountPresenterScript = bagObject.GetComponent<UITextPresenterScript>();
            _bagAmountPresenterScript.SetImage(_bagSprite);

            if (_bagAmountPresenterScript != null)
            {
                _originalBagBackgroundColor = _bagAmountPresenterScript.Background.color;
                _originalBagTextAndBorderColor = _bagAmountPresenterScript.Border.color;
            }
        }

        _bagAmountPresenterScript.UITransparencyScript.IsShowed = true;

        TryUpdateBagData();

        if (_moneyPresenterScript == null)
        {
            GameObject moneyObject = UICanvasScript.CreateElement("UI/Item Presenter/Static Item Presenter", new Vector2(780f, 400f));

            _moneyPresenterScript = moneyObject.GetComponent<UIStaticItemPresenterScript>();
            _moneyPresenterScript.SetItemToShow(ItemSystem.Instance.ReturnItemOfType(ItemType.Money));
        }
    }

    private void HideBagAndMoneyInfo()
    {
        if (_bagAmountPresenterScript == null)
        {
            Debug.Log("ShowBag() - error - no bag");
            return;
        }

        _bagAmountPresenterScript.UITransparencyScript.IsShowed = false;

        if (_moneyPresenterScript == null)
        {
            Debug.Log("ShowBag() - error - no money");
            return;
        }

        _moneyPresenterScript.UITransparencyScript.IsShowed = false;
    }

    public void ProvideAccessToIllegalZone()
    {
        _accessToIllegalZoneProvided = true;
    }

    public void RegisterProductableAsTaken(IProductable productable)
    {
        _takenProductables.Add(productable);
        TryUpdateBagData();
    }

    private void TryUpdateBagData()
    {
        if (_bagAmountPresenterScript == null)
        {
            return;
        }

        _paymentPriceOverall = 0;

        foreach (IProductable productable in _takenProductables)
        {
            _paymentPriceOverall += productable.Price;
        }

        _bagAmountPresenterScript.SetTextData(new TextData(_paymentPriceOverall.ToString()));

        ItemCell moneyItemCell = ItemSystem.Instance.ReturnItemCellWithName(ItemType.Money);

        if (_paymentPriceOverall > moneyItemCell.CurrentAmount)
        {
            _bagAmountPresenterScript.Background.color = _bagOverLimitBackgroundColor;
            _bagAmountPresenterScript.Border.color = _bagOverLimitTextAndBorderColor;
            _bagAmountPresenterScript.SetTextColor(_bagOverLimitTextAndBorderColor);
        }
        else
        {
            _bagAmountPresenterScript.Background.color = _originalBagBackgroundColor;
            _bagAmountPresenterScript.Border.color = _originalBagTextAndBorderColor;
            _bagAmountPresenterScript.SetTextColor(_originalBagTextAndBorderColor);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<PlayerScript>(out var _))
        {
            if (_isStoreBeingLooted)
            {
                return;
            }

            ShowBagAndMoneyInfo();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<PlayerScript>(out var _))
        {
            HideBagAndMoneyInfo();
        }
    }

    public virtual void TriggerSpaceHasFired(StoreTriggerSpaceScript storeTriggerSpaceScript, HumanoidScript humanoidScript, BotScript botScriptToTrigger)
    {
        if (_isStoreBeingLooted)
        {
            return;
        }

        if (humanoidScript.humanoidType != HumanoidType.Player)
        {
            Debug.Log("StoreScript - TriggerSpaceHasFired() - error - player type expected");
            return;
        }

        if (_paymentPriceOverall <= 0)
        {
            return;
        }

        _lastTriggeredStoreTriggerSpaceScript = storeTriggerSpaceScript;

        if (botScriptToTrigger.IsExecutingBaseAction())
        {
            storeTriggerSpaceScript.DialogueStarter.Execute(botScriptToTrigger.DialogueableNpcScript);
        }
    }

    private void DialogueWillExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
    {
        DialogueStarter sellerDialogueStarter = _sellerScript.DialogueableNpcScript.TalkToLinePack.DialogueStarter;

        if (sellerDialogueStarter == null)
        {
            return;
        }

        if (dialogueStarter == sellerDialogueStarter)
        {
            bool hasProductsToPayFor = _takenProductables.Count > 0 && _isStoreBeingLooted == false;

            dialogueStarter.GetPlayerResponseWithName(_proceedWithPaymentResponseName).SetHidden(!hasProductsToPayFor);
            dialogueStarter.GetPlayerResponseWithName(_leaveProductsResponseName).SetHidden(!hasProductsToPayFor);
        }
    }

    private void DialogueHasExited(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
    {
        if (dialogueStarter == _playerPressedAlarmDialogueStarter)
        {
            DeactivateAlarm();
            return;
        }

        // Check if lastNode is from leaving the store dialogues

        if (_lastTriggeredStoreTriggerSpaceScript == null ||
            _lastTriggeredStoreTriggerSpaceScript.StoreLeavingTurnAround == null)
        {
            return;
        }

        string lastNodeName;

        if (lastNode is NpcResponse npcResponse)
        {
            lastNodeName = npcResponse.NpcResponseName;
        }
        else if (lastNode is PlayerResponse playerResponse)
        {
            lastNodeName = playerResponse.PlayerResponseName;
        }
        else
        {
            Debug.LogError("StoreScript - DialogueHasExited() - error - unexpected last node type for: " + lastNode.name + " in dialogue starter: " + dialogueStarter.name);
            return;
        }

        if (_lastTriggeredStoreTriggerSpaceScript.StoreLeavingTurnAround.LastNodeName == lastNodeName)
        {
            EffectsScript.Instance.BlackScreenTransition.Play();
            PlayerScript.Instance.Teleport(_lastTriggeredStoreTriggerSpaceScript.StoreLeavingTurnAround.Position,
                shouldOpenAndCloseOriginTeleporter: false, shouldOpenAndCloseTargetTeleporter: false);
            PlayerScript.Instance.SetIsFlipped(_lastTriggeredStoreTriggerSpaceScript.StoreLeavingTurnAround.IsFlipped);
        }

        if (_lastTriggeredStoreTriggerSpaceScript.AttackResponseName != null &&
            _lastTriggeredStoreTriggerSpaceScript.AttackResponseName == lastNodeName)
        {
            Alarm();
            MakeHostileTowards(PlayerScript.Instance);

            foreach (StoreTriggerSpaceScript storeTriggerSpaceScript in _storeTriggerSpaceScripts)
            {
                storeTriggerSpaceScript.SetIsAbleToFire(false);
            }
        }
    }

    private void PlayerResponseHasBeenHasBeenChosen(PlayerResponse playerResponse)
    {
        if (playerResponse.PlayerResponseName == _proceedWithPaymentResponseName)
        {
            ProceedWithPayment();
        }
        else if (playerResponse.PlayerResponseName == _leaveProductsResponseName)
        {
            ReturnProducts();
        }
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("StoreIsBeingLooted", _isStoreBeingLooted, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("StoreIsAlarmOn", _isAlarmOn, sceneSensitive: true);
        SaveSystem.SavePrefs.SetInt("StoreTimesAlarmButtonPressed", _timesAlarmButtonPressed, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("StoreAccessToIllegalZoneProvided", _accessToIllegalZoneProvided, sceneSensitive: true);

        for (int i = 0; i < _takenProductables.Count; i++)
        {
            if (_takenProductables[i] is ItemProductScript itemProductScript)
            {
                SaveSystem.SavePrefs.SetBool("StoreTakenProductable" + itemProductScript.ItemAdderTag + "Taken", true, sceneSensitive: true);
            }
            else if (_takenProductables[i] is WeaponProductScript weaponProductScript)
            {
                SaveSystem.SavePrefs.SetBool("StoreTakenProductable" + weaponProductScript.WeaponAdderTag + "Taken", true, sceneSensitive: true);
            }
        }
    }

    public void Load()
    {
        _isStoreBeingLooted = SaveSystem.SavePrefs.GetBool("StoreIsBeingLooted", sceneSensitive: true);
        _isAlarmOn = SaveSystem.SavePrefs.GetBool("StoreIsAlarmOn", sceneSensitive: true);
        _timesAlarmButtonPressed = SaveSystem.SavePrefs.GetInt("StoreTimesAlarmButtonPressed", sceneSensitive: true);
        _accessToIllegalZoneProvided = SaveSystem.SavePrefs.GetBool("StoreAccessToIllegalZoneProvided", sceneSensitive: true);

        foreach (IProductable productable in _productables)
        {
            if (productable is ItemProductScript itemProductScript)
            {
                if (SaveSystem.SavePrefs.GetBool("StoreTakenProductable" + itemProductScript.ItemAdderTag + "Taken", sceneSensitive: true))
                {
                    _takenProductables.Add(itemProductScript);
                }
            }
            else if (productable is WeaponProductScript weaponProductScript)
            {
                if (SaveSystem.SavePrefs.GetBool("StoreTakenProductable" + weaponProductScript.WeaponAdderTag + "Taken", sceneSensitive: true))
                {
                    _takenProductables.Add(weaponProductScript);
                }
            }
        }

        TryUpdateBagData();

        if (_isAlarmOn)
        {
            Alarm();
        }

        if (_isStoreBeingLooted && _bagAmountPresenterScript != null)
        {
            HideBagAndMoneyInfo();
        }
    }
}
