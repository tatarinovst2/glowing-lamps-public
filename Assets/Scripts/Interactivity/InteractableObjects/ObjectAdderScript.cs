using UnityEngine;
using Kit.Interaction;
using Kit.Saving;
using Kit.Weapons;

public class ObjectAdderScript : GLKeyInteractableObjectScript, ISaveable
{
    [SerializeField]
    private Weapon _weapon;
    [SerializeField]
    private int _objectTag;
    public int ObjectTag => _objectTag;
    [SerializeField]
    private bool _stayStaticUntilFirstTaken = true;

    private bool _isTaken;
    private bool _wasTaken;

    private bool _isCopy;
    private bool _hasCloned;
    private ObjectAdderScript _cloneScript;

    private static ObjectAdderScript _current;
    public static ObjectAdderScript Current => _current;

    public delegate void OnObjectAdderTaken();
    public OnObjectAdderTaken OnObjectAdderTakenEvent;

    public delegate void OnObjectAdderDropped();
    public OnObjectAdderDropped OnObjectAdderDroppedEvent;

    private Rigidbody2D _rigidbody2D;

    protected override void Awake()
    {
        base.Awake();

        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    protected override void Start()
    {
        base.Start();

        if (_stayStaticUntilFirstTaken && _current != this &&
            _isTaken == false)
        {
            if (_rigidbody2D == null)
            {
                Debug.LogError("ObjectAdderScript - Start() - no Rigidbody2D found on " + name +
                               ". Either add a Rigidbody2D component or disable 'Stay Static Until First Taken' option.");
                return;
            }

            _rigidbody2D.bodyType = RigidbodyType2D.Static;
        }
    }

    private void ObjectTaken()
    {
        // if (_current != null && WeaponsSystem.Instance.CurrentWeapon == _current._weapon)
        if (_current != null)
        {
            WeaponsSystem.Instance.TryRemoveWeapon(_current._weapon);
        }

        WeaponsSystem.Instance.TryAddWeapon(_weapon, hideEffects: true);
        WeaponsSystem.Instance.SetWeapon(_weapon);

        HelperScript.ForceSetOpacity(0f);

        if (_rigidbody2D != null)
        {
            _rigidbody2D.bodyType = RigidbodyType2D.Dynamic;
        }
        gameObject.SetActive(false);

        _current = this;
        _isTaken = true;
        _wasTaken = true;
        OnObjectAdderTakenEvent?.Invoke();

        if (_isCopy == false && _hasCloned == false &&
            ArtifactSystem.Instance.IsArtifactEquipped(ArtifactNames.MarketDuplicator))
        {
            Clone();
        }
    }

    private void Clone()
    {
        GameObject clone = Instantiate(gameObject, transform.position, transform.rotation);
        clone.SetActive(true);
        ObjectAdderScript cloneScript = clone.GetComponent<ObjectAdderScript>();
        cloneScript._isCopy = true;
        cloneScript.Configure();
        _hasCloned = true;
        _cloneScript = cloneScript;
    }

    public void DropObject()
    {
        if (_current == null)
        {
            return;
        }

        if (_rigidbody2D != null)
        {
            _rigidbody2D.bodyType = RigidbodyType2D.Dynamic;
        }
        _current.gameObject.SetActive(true);
        _current.gameObject.transform.position = new Vector3(PlayerScript.Instance.Position().x,
            PlayerScript.Instance.Position().y, _current.gameObject.transform.position.z);
        _current._isTaken = false;

        _current = null;
        OnObjectAdderDroppedEvent?.Invoke();
    }

    public void RetireObject()
    {
        if (_current == null)
        {
            return;
        }

        _current.gameObject.SetActive(false);
        _current._isTaken = false;

        _current = null;
    }

    public static void ForgetAboutObject()
    {
        _current = null;
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        ObjectTaken();
    }

    private string GetObjectAdderKey()
    {
        string objectAdderKey = "ObjectAdder" + _objectTag;

        if (_isCopy)
        {
            objectAdderKey += "Copy";
        }

        return objectAdderKey;
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool(GetObjectAdderKey() + "IsTaken", _isTaken, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool(GetObjectAdderKey() + "IsCurrent", _current == this, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool(GetObjectAdderKey() + "WasTaken", _wasTaken, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool(GetObjectAdderKey() + "HasCloned", _hasCloned, sceneSensitive: true);

        if ((_wasTaken && _isTaken == false) || _isCopy)
        {
            SaveSystem.SavePrefs.SetVector2(GetObjectAdderKey() + "Position", transform.position, sceneSensitive: true);
        }

        if (_hasCloned && _cloneScript != null)
        {
            _cloneScript.Save();
        }
    }

    public void Load()
    {
        _isTaken = SaveSystem.SavePrefs.GetBool(GetObjectAdderKey() + "IsTaken", sceneSensitive: true);

        if (_isTaken)
        {
            _current.gameObject.SetActive(false);
        }

        bool isCurrent = SaveSystem.SavePrefs.GetBool(GetObjectAdderKey() + "IsCurrent", sceneSensitive: true);

        if (isCurrent)
        {
            _current.gameObject.SetActive(false);
            _current = this;
        }

        _wasTaken = SaveSystem.SavePrefs.GetBool(GetObjectAdderKey() + "WasTaken", sceneSensitive: true);
        _hasCloned = SaveSystem.SavePrefs.GetBool(GetObjectAdderKey() + "HasCloned", sceneSensitive: true);

        if ((_wasTaken && _isTaken == false) || _isCopy)
        {
            Vector2 position = SaveSystem.SavePrefs.GetVector2(GetObjectAdderKey() + "Position", sceneSensitive: true);
            transform.position = new Vector3(position.x, position.y, transform.position.z);
        }

        if (_hasCloned)
        {
            Clone();
            _cloneScript.Load();
        }
    }
}
