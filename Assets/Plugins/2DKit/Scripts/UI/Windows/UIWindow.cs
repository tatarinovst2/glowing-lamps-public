using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Controls;
using UnityEngine.Serialization;

namespace Kit.UI
{
    public enum ControlsFreezeType
    {
        None,
        ExceptMouse,
        All
    }
    
    public class UIWindow : MonoBehaviour
    {
        [Header("Main variables")]
        [Space(10f)]
        [SerializeField]
        protected UISmallMenuType _smallMenuType;

        [SerializeField]
        protected bool _usesWestButtonToQuit;
        [SerializeField]
        protected bool _usesEastButtonForAction;
        [SerializeField]
        protected bool _allowMouseClickOutOfBoundsToQuit;

        [FormerlySerializedAs("_blurScript")]
        [Header("Optional")]
        [Space(10f)]
        [SerializeField]
        protected UIBlurScript _uiBlurScript;

        [SerializeField]
        protected UIBackgroundScript _UIBackgroundScript;
        [SerializeField]
        private float _holdMovementSpeed = 20f;
        [SerializeField]
        private float _delayToAllowHold = 0.5f;

        private float _timeSinceLastMoveUp;
        private float _timeSinceLastMoveDown;
        
        private ControlsFreezeType _controlsFreezeType;
        public ControlsFreezeType ControlsFreezeType => _controlsFreezeType;

        private UIWindow _parentWindowScript;

        public UIWindow ParentMenuScript
        {
            get => _parentWindowScript;
            set => _parentWindowScript = value;
        }

        private UIWindow _childWindowScript;

        public UIWindow ChildMenuScript
        {
            get => _childWindowScript;
            set => _childWindowScript = value;
        }

        protected virtual void Start()
        {
            if (_uiBlurScript)
            {
                _uiBlurScript.SetActive(true);
            }
        }

        public void SetControlsAreFrozen(ControlsFreezeType controlsAreFrozen)
        {
            _controlsFreezeType = controlsAreFrozen;

            if (_controlsFreezeType == ControlsFreezeType.All)
            {
                enabled = false;
            }
            else
            {
                enabled = true;
            }
        }

        protected virtual void TryAction()
        {

        }

        protected bool MoveUp()
        {
            if (_controlsFreezeType != ControlsFreezeType.None)
            {
                return false;
            }

            if (_smallMenuType is UISmallMenuType.Horizontal or UISmallMenuType.Slider)
            {
                if ((ControlsScript.UIControls.StickWithName("Movement").West.Down) ||
                    (ControlsScript.UIControls.StickWithName("Movement 2").West.Down))
                {
                    _timeSinceLastMoveUp = -_delayToAllowHold;
                    return true;
                }
            }
            else if (_smallMenuType is UISmallMenuType.Vertical or UISmallMenuType.Tiled)
            {
                if ((ControlsScript.UIControls.StickWithName("Movement").North.Down) ||
                    (ControlsScript.UIControls.StickWithName("Movement 2").North.Down))
                {
                    return true;
                }
            }
            else if (_smallMenuType == UISmallMenuType.PagedOnly)
            {
                if ((ControlsScript.UIControls.StickWithName("Movement").West.Down) ||
                    (ControlsScript.UIControls.StickWithName("Movement 2").West.Down))
                {
                    return true;
                }

                if ((ControlsScript.UIControls.StickWithName("Movement").North.Down) ||
                    (ControlsScript.UIControls.StickWithName("Movement 2").North.Down))
                {
                    return true;
                }
            }

            return false;
        }

        protected bool MoveDown()
        {
            if (_controlsFreezeType != ControlsFreezeType.None)
            {
                return false;
            }

            if (_smallMenuType is UISmallMenuType.Horizontal or UISmallMenuType.Slider)
            {
                if ((ControlsScript.UIControls.StickWithName("Movement").East.Down) ||
                    (ControlsScript.UIControls.StickWithName("Movement 2").East.Down))
                {
                    _timeSinceLastMoveDown = -_delayToAllowHold;
                    return true;
                }
            }
            else if (_smallMenuType is UISmallMenuType.Vertical or UISmallMenuType.Tiled)
            {
                if ((ControlsScript.UIControls.StickWithName("Movement").South.Down) ||
                    (ControlsScript.UIControls.StickWithName("Movement 2").South.Down))
                {
                    return true;
                }
            }
            else if (_smallMenuType == UISmallMenuType.PagedOnly)
            {
                if ((ControlsScript.UIControls.StickWithName("Movement").East.Down) ||
                    (ControlsScript.UIControls.StickWithName("Movement 2").East.Down))
                {
                    return true;
                }

                if ((ControlsScript.UIControls.StickWithName("Movement").South.Down) ||
                    (ControlsScript.UIControls.StickWithName("Movement 2").South.Down))
                {
                    return true;
                }
            }

            return false;
        }

        protected void UpdateTimeSinceLastMove()
        {
            if (_smallMenuType != UISmallMenuType.Slider)
            {
                return;
            }

            if ((ControlsScript.UIControls.StickWithName("Movement").West.Hold) ||
                (ControlsScript.UIControls.StickWithName("Movement 2").West.Hold) ||
                (ControlsScript.UIControls.StickWithName("Movement").West.Down) ||
                (ControlsScript.UIControls.StickWithName("Movement 2").West.Down))
            {
                _timeSinceLastMoveUp += Time.unscaledDeltaTime;
            }
            else
            {
                _timeSinceLastMoveUp = 0f;
            }

            if ((ControlsScript.UIControls.StickWithName("Movement").East.Hold) ||
                (ControlsScript.UIControls.StickWithName("Movement 2").East.Hold) ||
                (ControlsScript.UIControls.StickWithName("Movement").East.Down) ||
                (ControlsScript.UIControls.StickWithName("Movement 2").East.Down))
            {
                _timeSinceLastMoveDown += Time.unscaledDeltaTime;
            }
            else
            {
                _timeSinceLastMoveDown = 0f;
            }
        }

        protected bool MoveUpHold()
        {
            if (_controlsFreezeType != ControlsFreezeType.None)
            {
                return false;
            }

            if (_smallMenuType == UISmallMenuType.Slider)
            {
                if ((ControlsScript.UIControls.StickWithName("Movement").West.Hold) ||
                    (ControlsScript.UIControls.StickWithName("Movement 2").West.Hold))
                {
                    if (_timeSinceLastMoveUp > (1f / _holdMovementSpeed))
                    {
                        _timeSinceLastMoveUp = 0f;
                        return true;
                    }
                }
            }

            return false;
        }

        protected bool MoveDownHold()
        {
            if (_controlsFreezeType != ControlsFreezeType.None)
            {
                return false;
            }

            if (_smallMenuType == UISmallMenuType.Slider)
            {
                if ((ControlsScript.UIControls.StickWithName("Movement").East.Hold) ||
                    (ControlsScript.UIControls.StickWithName("Movement 2").East.Hold))
                {
                    if (_timeSinceLastMoveDown > (1f / _holdMovementSpeed))
                    {
                        _timeSinceLastMoveDown = 0f;
                        return true;
                    }
                }
            }

            return false;
        }

        protected void UpdateBaseChoosing()
        {
            if (_controlsFreezeType == ControlsFreezeType.None)
            {
                if (_usesWestButtonToQuit && (ControlsScript.UIControls.StickWithName("Movement").West.Down))
                {
                    Quit();
                    return;
                }

                if (_usesEastButtonForAction && ((ControlsScript.UIControls.StickWithName("Movement").East.Down) ||
                                                 (ControlsScript.UIControls.StickWithName("Movement 2").East.Down)))
                {
                    TryAction();
                    return;
                }
            }

            if (_controlsFreezeType != ControlsFreezeType.All)
            {
                if ((_UIBackgroundScript) && _allowMouseClickOutOfBoundsToQuit)
                {
                    if ((_UIBackgroundScript.IsMousePositionInside() == false) &&
                        (ControlsScript.UIControls.BindWithName("Mouse Left").Down))
                    {
                        Quit();
                    }
                }
            }
        }

        protected virtual void Update()
        {
            UpdateBaseChoosing();
        }

        protected List<UIWindow> ReturnAllParents()
        {
            List<UIWindow> resultList = new List<UIWindow>();

            if (ParentMenuScript)
            {
                resultList.Add(ParentMenuScript);

                resultList.AddRange(ParentMenuScript.ReturnAllParents());
            }

            return resultList;
        }

        protected List<UIWindow> ReturnAllChildren()
        {
            List<UIWindow> resultList = new List<UIWindow>();

            if (ChildMenuScript)
            {
                resultList.Add(ChildMenuScript);

                resultList.AddRange(ChildMenuScript.ReturnAllChildren());
            }

            return resultList;
        }

        protected void CollapseAllChildren()
        {
            List<UIWindow> childrenScripts = ReturnAllChildren();

            for (int i = 0; i < childrenScripts.Count; i++)
            {
                childrenScripts[i].Quit();
            }

            ChildMenuScript = null;
        }

        public virtual void Quit()
        {
            // Disable controls for this script & enable it for parents

            if (ParentMenuScript)
            {
                ParentMenuScript.SetControlsAreFrozen(ControlsFreezeType.None);
                ParentMenuScript.ChildMenuScript = null;
            }

            SetControlsAreFrozen(ControlsFreezeType.All);

            // Disable itself

            enabled = false;

            // Hide children

            float maximumDelayForDestruction = 0f;
            bool shouldDestroy = false;

            foreach (GameObject child in AllChilds())
            {
                if (child.TryGetComponent<UITransparencyScript>(out var UITransparencyScript))
                {
                    UITransparencyScript.IsShowed = false;

                    if ((UITransparencyScript.TimeToHideItself > maximumDelayForDestruction) &&
                        UITransparencyScript.DestroyAfterBecameTransparent)
                    {
                        maximumDelayForDestruction = UITransparencyScript.TimeToHideItself;
                        shouldDestroy = true;
                    }
                }

                MonoBehaviour[] childScripts = child.GetComponents<MonoBehaviour>();

                foreach (MonoBehaviour childScript in childScripts)
                {
                    if (childScript is UITransparencyScript)
                    {
                        continue;
                    }

                    childScript.enabled = false;
                }
            }

            // Destroy if necessary

            if (shouldDestroy)
            {
                StartCoroutine(DestroyRealtimeCoroutine(gameObject, maximumDelayForDestruction));
            }

            //

            List<GameObject> AllChilds()
            {
                List<GameObject> result = new List<GameObject>();

                if (transform.childCount > 0)
                {
                    foreach (Transform childTransform in transform)
                    {
                        Searcher(result, childTransform.gameObject);
                    }
                }

                return result;
            }

            void Searcher(List<GameObject> list, GameObject root)
            {
                list.Add(root);

                if (root.transform.childCount > 0)
                {
                    foreach (Transform childTransform in root.transform)
                    {
                        Searcher(list, childTransform.gameObject);
                    }
                }
            }

            IEnumerator DestroyRealtimeCoroutine(GameObject gameObject, float time)
            {
                yield return new WaitForSecondsRealtime(time);

                Destroy(gameObject);
            }
        }
    }
}