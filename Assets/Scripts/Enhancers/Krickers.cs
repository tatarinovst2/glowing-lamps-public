using UnityEngine;

[System.Serializable]
[CreateAssetMenu(menuName = "GL/Enhancers/Krickers")]
public class Krickers : Enhancer
{
    [SerializeField]
    private float _gameTimeScale = 1f;
    public float GameTimeScale => _gameTimeScale;
    // [SerializeField]
    // private float _playerHealthMultiplier = 1f;
    // public float PlayerHealthMultiplier => _playerHealthMultiplier;
    // [SerializeField]
    // private float _playerSpeedMultiplier = 1f;
    // public float PlayerSpeedMultiplier => _playerSpeedMultiplier;
}
