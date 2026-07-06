using UnityEngine;

public class ExplosionPuffScript : SmokePuffScript
{
    private static int _activeExplosionPuffCount = 0;
    public static int ActiveExplosionPuffCount => _activeExplosionPuffCount;

    [SerializeField]
    private GameObject _explosionAudioSource;

    private void OnEnable()
    {
        _activeExplosionPuffCount++;

        if (_activeExplosionPuffCount > 3)
        {
            int chance = Random.Range(0, 100 + _activeExplosionPuffCount * 10);

            if (chance < 20)
            {
                _explosionAudioSource.SetActive(true);
            }
        }
        else
        {
            _explosionAudioSource.SetActive(true);
        }
    }

    private void OnDisable()
    {
        _activeExplosionPuffCount--;
    }
}
