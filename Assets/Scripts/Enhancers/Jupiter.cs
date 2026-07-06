using UnityEngine;

[System.Serializable]
[CreateAssetMenu(menuName = "GL/Enhancers/Jupiter")]
public class Jupiter : Enhancer
{
    [SerializeField]
    private float _playerSize = 1.2f;
    public float PlayerSize => _playerSize;
    [SerializeField]
    private float _playerDamageMultiplier = 3f;
    public float PlayerDamageMultiplier => _playerDamageMultiplier;
    [SerializeField]
    private float _playerHealthMultiplier = 3f;
    public float PlayerHealthMultiplier => _playerHealthMultiplier;
    [SerializeField]
    private float _playerSpeedMultiplier = 0.8f;
    public float PlayerSpeedMultiplier => _playerSpeedMultiplier;
}
