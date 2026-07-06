using Kit.Localization;
using UnityEngine;

namespace Kit.UI
{
    public interface IAdderPresenterable
    {
        public Sprite AdderPresenterSprite { get; }
        public TextData TextData { get; }
    }
}
