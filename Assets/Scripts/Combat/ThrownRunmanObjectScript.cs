using System.Collections;
using UnityEngine;

public class ThrownRunmanObjectScript : ThrownObjectScript
{
    [SerializeField]
    private float _gameSoundIntensity = 10f;
    [SerializeField]
    private AudioSource _audioSource;

    private bool _isPlaying;

    protected override void OnCollisionEnter2D(Collision2D other)
    {
        base.OnCollisionEnter2D(other);
        
        StartCoroutine(PlayCoroutine());
    }

    private IEnumerator PlayCoroutine()
    {
        if (_audioSource.isPlaying == false)
        {
            _audioSource.Play();
            _isPlaying = true;
            
            MainScript.Instance.MakeSound(transform.position, new Vector2(10f, 7f), _gameSoundIntensity, PlayerScript.Instance, disturbanceReason: DisturbanceReason.Runman);
        }

        yield return new WaitForSeconds(5f);

        _audioSource.Stop();
    }
}
