using System.Collections.Generic;
using UnityEngine;

namespace Kit.UI
{
    public abstract class UIPresenterController<T> : MonoBehaviour where T : MonoBehaviour, IStackable
    {
        private readonly List<T> _presenters = new();
        protected List<T> Presenters => _presenters;

        private UIStack _uiStackScript;

        protected virtual void Awake()
        {
            _uiStackScript = GetComponent<UIStack>();

            if (_uiStackScript is null)
            {
                Debug.LogError($"{typeof(T).Name} requires UIStack component");
            }
        }

        protected void AddPresenter(IStackable presenter)
        {
            _presenters.Add((T)presenter);

            if (presenter.GameObject.TryGetComponent(out UIFromStackRemovalScript uiTextFromStackRemovalScript))
            {
                uiTextFromStackRemovalScript.RemoveFromStackEvent += RemovePresenter;
            }

            _uiStackScript.AddStackable(presenter.GameObject);
        }

        private void RemovePresenter(GameObject presenter)
        {
            _presenters.Remove(presenter.GetComponent<T>());
        }
    }
}
