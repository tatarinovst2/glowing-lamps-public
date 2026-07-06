using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Kit.Dialogue
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Lines/Chooser")]
    public class Chooser : ScriptableObject
    {
        [FormerlySerializedAs("playerResponses")] [FormerlySerializedAs("choices")] [SerializeField]
        private List<PlayerResponse> _playerResponses = new();

        public List<PlayerResponse> PlayerResponses => _playerResponses;

        [SerializeField] private string _chooserName;
        public string ChooserName => _chooserName;

        public PlayerResponse GetPlayerResponseWithName(string playerResponseName)
        {
            foreach (PlayerResponse playerResponse in _playerResponses)
            {
                if (playerResponse.PlayerResponseName == playerResponseName)
                {
                    return playerResponse;
                }
            }

            return null;
        }

        public void InitializeBase(ChooserYamlData chooserYamlData)
        {
            _chooserName = chooserYamlData.ChooserName;
        }

        public void InitializeMain(List<PlayerResponse> playerResponses)
        {
            _playerResponses = playerResponses;
        }

        public void InitializeMain(PlayerResponse[] playerResponses) // This is wrong, but I don't want to change it now
        {
            _playerResponses = new List<PlayerResponse>(playerResponses);
        }

        public void Load()
        {
            foreach (PlayerResponse playerResponse in _playerResponses)
            {
                playerResponse.Load();
            }
        }
    }
}