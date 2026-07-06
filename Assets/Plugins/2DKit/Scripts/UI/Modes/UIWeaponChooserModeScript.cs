using System;
using UnityEngine;
using Kit.Controls;

namespace Kit.UI
{
    public class UIWeaponChooserModeScript : UIModeScript
    {
        [SerializeField]
        private UIWeaponChooserScript _uiWeaponChooserScript;

        private Bind _weaponChooserBind;
        private Bind _weaponChooser2Bind;

        private void Start()
        {
            _weaponChooserBind = ControlsScript.UIControls.BindWithName("Weapon Chooser");
            _weaponChooser2Bind = ControlsScript.UIControls.BindWithName("Weapon Chooser 2");

            if (_weaponChooserBind == null)
            {
                Debug.LogError("UIWeaponChooserModeScript - Start() - Weapon Chooser bind not found");
            }

            if (_weaponChooser2Bind == null)
            {
                Debug.LogError("UIWeaponChooserModeScript - Start() - Weapon Chooser 2 bind not found");
            }
        }

        public override void OnActivate()
        {
            _uiWeaponChooserScript.gameObject.SetActive(true);

            Vector2 mousePosition = new Vector2(Screen.width / 2f, Screen.height / 2f);
            ControlsScript.SetMousePosition(mousePosition);
        }

        public override void OnDeactivate()
        {
            _uiWeaponChooserScript.gameObject.SetActive(false);
        }

        public override void OnCache()
        {
            _uiWeaponChooserScript.gameObject.SetActive(false);
        }

        public override void OnUseCached()
        {
            _uiWeaponChooserScript.gameObject.SetActive(true);
        }

        private void Update()
        {
            if (_weaponChooserBind.Down || _weaponChooser2Bind.Down)
            {
                UIScript.Instance.ActivateUIMode(this);
            }
            else if (_weaponChooserBind.Hold == false && _weaponChooser2Bind.Hold == false &&
                     UIScript.Instance.CurrentUIModeScript == this)
            {
                UIScript.Instance.DeactivateUIMode(this);
            }
        }
    }
}
