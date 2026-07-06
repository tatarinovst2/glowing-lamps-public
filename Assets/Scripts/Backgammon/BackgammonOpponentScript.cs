using UnityEngine;

namespace Backgammon
{
    public enum BackgammonAILevel
    {
        Master,
        Advanced,
        Proficient,
        Novice,
        Beginner
    }

    public class BackgammonOpponentScript : MonoBehaviour
    {
        [SerializeField]
        private Sprite _portrait;
        public Sprite Portrait => _portrait;
        [SerializeField]
        private BackgammonAILevel _backgammonAILevel;
        public BackgammonAILevel BackgammonAILevel => _backgammonAILevel;
    }
}
