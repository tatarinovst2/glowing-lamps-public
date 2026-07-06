using UnityEngine;
using Kit.Items;
using Kit.Weapons;

namespace Kit.UI
{
    public class UIAdderPresenterControllerScript : UIPresenterController<UIAdderPresenterScript>
    {
        private static UIAdderPresenterControllerScript _instance;
        public static UIAdderPresenterControllerScript Instance => _instance;

        protected override void Awake()
        {
            _instance = this;

            base.Awake();
        }

        public void ShowItem(ItemCell itemCell, int amountChange = 0, float timeToShow = 4f)
        {
            foreach (var uiAdderPresenterScript in Presenters)
            {
                if (uiAdderPresenterScript.AdderPresenterable != itemCell.Item as IAdderPresenterable)
                {
                    continue;
                }

                UIFromStackRemovalScript fromStackRemovalScript =
                    uiAdderPresenterScript.GetComponent<UIFromStackRemovalScript>();

                if (fromStackRemovalScript)
                {
                    fromStackRemovalScript.SetTimeToShow(timeToShow);
                }

                if (amountChange != 0)
                {
                    uiAdderPresenterScript.SetVariables(itemCell.Item,
                        showAmount: true, currentAmount: itemCell.CurrentAmount,
                        currentChange: amountChange + uiAdderPresenterScript.CurrentChange);
                }

                return;
            }

            // Create

            GameObject resourcePresenter = UICanvasScript.CreateElement("UI/Presenters/Item Presenter");

            UIAdderPresenterScript newUIAdderPresenterScript =
                resourcePresenter.GetComponent<UIAdderPresenterScript>();

            newUIAdderPresenterScript.SetVariables(itemCell.Item,
                showAmount: true, currentAmount: itemCell.CurrentAmount,
                currentChange: amountChange);

            UIFromStackRemovalScript uiFromStackRemovalScript =
                resourcePresenter.GetComponent<UIFromStackRemovalScript>();

            if (uiFromStackRemovalScript)
            {
                uiFromStackRemovalScript.SetTimeToShow(timeToShow);
            }

            AddPresenter(newUIAdderPresenterScript);
        }

        public void ShowWeapon(Weapon weapon, int amountChange, float timeToShow = 4f)
        {
            foreach (var uiAdderPresenterScript in Presenters)
            {
                if (uiAdderPresenterScript.AdderPresenterable != weapon as IAdderPresenterable)
                {
                    continue;
                }

                UIFromStackRemovalScript fromStackRemovalScript =
                    uiAdderPresenterScript.GetComponent<UIFromStackRemovalScript>();

                if (fromStackRemovalScript)
                {
                    fromStackRemovalScript.SetTimeToShow(timeToShow);
                }

                if (amountChange != 0)
                {
                    uiAdderPresenterScript.SetVariables(weapon,
                        showAmount: weapon.MaxAmount > 1,
                        currentAmount: weapon.MaxAmount > 1 ?
                            WeaponsSystem.Instance.WeaponScripts.Find(x => x.Weapon.WeaponName == weapon.WeaponName).InstanceAmount
                            : 1,
                        currentChange: amountChange + uiAdderPresenterScript.CurrentChange);
                }

                return;
            }

            // Create

            GameObject resourcePresenter = UICanvasScript.CreateElement("UI/Presenters/Weapon Presenter");

            UIAdderPresenterScript newUIAdderPresenterScript =
                resourcePresenter.GetComponent<UIAdderPresenterScript>();

            if (weapon.MaxAmount == 1)
            {
                newUIAdderPresenterScript.SetVariables(weapon,
                    showAmount: false, currentAmount: 1,
                    currentChange: amountChange);
            }
            else
            {
                WeaponScript weaponScript = WeaponsSystem.Instance.WeaponScripts.Find(x => x.Weapon.WeaponName == weapon.WeaponName);

                newUIAdderPresenterScript.SetVariables(weapon,
                    showAmount: true, currentAmount: weaponScript.InstanceAmount,
                    currentChange: amountChange);
            }

            UIFromStackRemovalScript uiFromStackRemovalScript =
                resourcePresenter.GetComponent<UIFromStackRemovalScript>();

            if (uiFromStackRemovalScript)
            {
                uiFromStackRemovalScript.SetTimeToShow(timeToShow);
            }

            AddPresenter(newUIAdderPresenterScript);
        }

        protected virtual void OnDestroy()
        {
            _instance = null;
        }
    }
}
