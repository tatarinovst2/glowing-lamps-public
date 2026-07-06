using System;
using System.Collections.Generic;
using Kit.Saving;
using Kit.UI;
using UnityEngine;

namespace Kit.Weapons
{
    public class WeaponsSystem : MonoBehaviour, ISaveable
    {
        private static WeaponsSystem _instance;
        public static WeaponsSystem Instance => _instance;

        private Weapon[] _allWeapons = Array.Empty<Weapon>();
        public Weapon[] AllWeapons => _allWeapons;

        private List<Weapon> _weapons = new();
        public List<Weapon> Weapons => _weapons;
        private List<WeaponScript> _weaponScripts = new();
        public List<WeaponScript> WeaponScripts => _weaponScripts;

        [SerializeField]
        private Weapon _defaultWeapon;
        public Weapon DefaultWeapon => _defaultWeapon;

        [SerializeField]
        private List<Weapon> _weaponsToLoad = new();
        public List<Weapon> WeaponsToLoad => _weaponsToLoad;

        private WeaponScript _defaultWeaponScript;
        public WeaponScript DefaultWeaponScript => _defaultWeaponScript;

        private Weapon _currentWeapon;
        public Weapon CurrentWeapon => _currentWeapon;

        private WeaponScript _currentWeaponScript;
        public WeaponScript CurrentWeaponScript => _currentWeaponScript;

        private Weapon _weaponToReturnTo; // TODO: Do I need "private List<Weapon> _weaponsToReturnTo;" ?

        public delegate void OnWeaponChange();
        public static event OnWeaponChange OnWeaponChangeEvent;

        public delegate void OnWeaponAddedDelegate(Weapon weapon, bool wasWeaponPresent, int amount);
        public static event OnWeaponAddedDelegate OnWeaponAddedEvent;

        private void Awake()
        {
            LoadAllWeapons();

            _instance = this;

            if (_allWeapons.Length > 0)
            {
                TryAddWeapon(_defaultWeapon, hideEffects: true);
                _defaultWeaponScript = _weaponScripts.Find(x => x.Weapon.WeaponName == _defaultWeapon.WeaponName);
            }
            else
            {
                Debug.LogError("Awake() - error - no weapons found in the Weapons folders in Resources!");
            }
        }

        private void Start()
        {
            foreach (Weapon weapon in _weaponsToLoad)
            {
                TryAddWeapon(weapon, hideEffects: true);
            }
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }

        private void LoadAllWeapons()
        {
            _allWeapons = Resources.LoadAll<Weapon>("Kit/Weapons");

            if (_allWeapons.Length == 0)
            {
                Debug.LogError("LoadAllWeapons() - error - no weapons found in the Weapons folders in Resources!");
            }
        }

        public void SetWeapon(Weapon weaponToSet, bool canReturnToCurrent = true)
        {
            if (CurrentWeaponScript && canReturnToCurrent)
            {
                _weaponToReturnTo = CurrentWeapon.CanBeReturnedTo ? CurrentWeapon : _defaultWeapon;
            }
            else
            {
                _weaponToReturnTo = _defaultWeapon;
            }

            if (_currentWeapon != weaponToSet && _currentWeaponScript != null)
            {
                _currentWeaponScript.OnSetCurrent(false);
            }

            _currentWeapon = weaponToSet;
            _currentWeaponScript = _weaponScripts.Find(x => x.Weapon.WeaponName == weaponToSet.WeaponName);

            if (_currentWeaponScript != null)
            {
                _currentWeaponScript.OnSetCurrent(true);
                _currentWeaponScript.gameObject.SetActive(true);
            }
            else if (weaponToSet.WeaponName != _defaultWeapon.WeaponName &&
                     weaponToSet.WeaponName.ToLower() != "None" &&
                     weaponToSet.WeaponName.ToLower() != "No weapon")
            {
                Debug.LogError($"SetWeapon() - error - weapon script not found for {weaponToSet.WeaponName}!");
            }

            OnWeaponChangeEvent?.Invoke();
        }

        public Weapon GetWeaponWithName(string weaponName)
        {
            foreach (Weapon weapon in _allWeapons)
            {
                if (string.Equals(weapon.WeaponName, weaponName, StringComparison.CurrentCultureIgnoreCase))
                {
                    return weapon;
                }
            }

            Debug.LogError($"No weapon with name {weaponName} found in all loaded weapons");
            return null;
        }
        
        public WeaponScript GetWeaponScriptWithName(string weaponName)
        {
            foreach (WeaponScript weaponScript in _weaponScripts)
            {
                if (string.Equals(weaponScript.Weapon.WeaponName, weaponName, StringComparison.CurrentCultureIgnoreCase))
                {
                    return weaponScript;
                }
            }

            Debug.LogError($"No weaponScript with name {weaponName} found in all loaded weaponScripts");
            return null;
        }

        public bool HasWeaponScript(Weapon weapon)
        {
            return _weaponScripts.Exists(x => x.Weapon == weapon);
        }

        private void ChoosePreviousWeapon()
        {
            Weapon weaponToChoose = _defaultWeapon;

            if (_weaponToReturnTo && _weapons.Contains(_weaponToReturnTo) &&
                _weaponToReturnTo.CanBeReturnedTo)
            {
                weaponToChoose = _weaponToReturnTo;
                _weaponToReturnTo = null;
            }
            
            SetWeapon(weaponToChoose, canReturnToCurrent: false);
        }

        public bool TryAddWeapon(Weapon weapon, int amount = 1, bool hideEffects = false)
        {
            WeaponScript weaponScript;

            bool weaponPresent = _weapons.Contains(weapon);

            if (weaponPresent == false)
            {
                GameObject weaponGameObject = Instantiate(weapon.WeaponPrefab, transform);
                weaponScript = weaponGameObject.GetComponent<WeaponScript>();
                weaponScript.Load();
            }
            else
            {
                weaponScript = _weaponScripts.Find(x => x.Weapon.WeaponName == weapon.WeaponName);

                if (weaponScript == null)
                {
                    Debug.LogError($"TryAddWeapon() - error - weapon script not found for {weapon.WeaponName}!\n" +
                                   $"Make sure the weapon prefab has a WeaponScript component attached!");
                    return false;
                }
            }

            if (weaponPresent == false)
            {
                _weapons.Add(weapon);
                _weaponScripts.Add(weaponScript);
            }

            if (weapon.MaxAmount > 1 ||
                (weaponPresent == false && amount == 1))
            {
                weaponScript.TryIncreaseAmount(amount);
            }
            else
            {
                Debug.LogError($"TryAddWeapon() - error - trying to add a non-stackable weapon {weapon.WeaponName} with amount == 1!");
                return false;
            }

            if (hideEffects == false)
            {
                OnWeaponAddedEvent?.Invoke(weapon, weaponPresent, amount);
                OnWeaponAdded(weapon, weaponPresent, amount);
            }

            return true;
        }

        public bool TryRemoveWeapon(Weapon weapon)
        {
            bool weaponPresent = _weapons.Contains(weapon);

            if (weaponPresent == false)
            {
                Debug.LogError("TryRemoveWeapon() - error - weapon not present in the weapons list!");
                return false;
            }

            WeaponScript weaponScript = _weaponScripts.Find(x => x.Weapon.WeaponName == weapon.WeaponName);

            if (weaponScript.InstanceAmount > 1)
            {
                weaponScript.TryDecreaseAmount();
                return true;
            }

            weaponScript.OnRemoved();

            if (CurrentWeapon.WeaponName == weapon.WeaponName)
            {
                if (weapon.ReturnToPreviousWeaponWhenFullyUsed)
                {
                    ChoosePreviousWeapon();
                }
                else
                {
                    return true;
                }
            }

            _weapons.Remove(weapon);
            _weaponScripts.Remove(weaponScript);

            Destroy(weaponScript.gameObject);
            return true;
        }

        private void OnWeaponAdded(Weapon weapon, bool wasWeaponPresent, int difference)
        {
            if (UIAdderPresenterControllerScript.Instance != null)
            {
                UIAdderPresenterControllerScript.Instance.ShowWeapon(weapon, difference);
            }
            else
            {
                Debug.Log("UIAdderPresenterControllerScript.Instance is null. You might want to add it to the scene.");
            }
        }

        private void Update()
        {
            if (_currentWeaponScript != null)
            {
                try
                {
                    _currentWeaponScript.CurrentWeaponUpdate();
                }
                catch (Exception e)
                {
                    Debug.LogError(e.ToString());
                }
            }
        }

        public void Save()
        {
            foreach (Weapon weapon in _allWeapons)
            {
                if (_weapons.Contains(weapon))
                {
                    SaveSystem.SavePrefs.SetBool(weapon.WeaponName + "Contains", true);
                }
            }

            SaveSystem.SavePrefs.SetString("CurrentWeapon", _currentWeapon.WeaponName);
        }

        public void NoLoad()
        {
            Load();
        }

        public void Load()
        {
            foreach (Weapon weapon in _allWeapons)
            {
                if (weapon == _defaultWeapon)
                {
                    continue;
                }

                if (SaveSystem.SavePrefs.GetBool(weapon.WeaponName + "Contains"))
                {
                    TryAddWeapon(weapon, hideEffects: true);
                }
            }

            string currentWeaponName = SaveSystem.SavePrefs.GetString("CurrentWeapon");

            if (currentWeaponName == "")
            {
                currentWeaponName = _defaultWeapon.WeaponName;
            }

            Weapon currentWeapon = Array.Find(_allWeapons, x => x.WeaponName == currentWeaponName);

            if (currentWeapon)
            {
                SetWeapon(currentWeapon);
            }
            else
            {
                SetWeapon(_defaultWeapon);
            }
        }
    }
}
