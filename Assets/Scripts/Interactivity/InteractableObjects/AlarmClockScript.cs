using System.Collections;
using Kit.Interaction;
using UnityEngine;

public class AlarmClockScript : GLKeyInteractableObjectScript
{
    [SerializeField]
    private float _countdownTime = 5f;
    [SerializeField]
    private AudioSource _audioSource;
    [SerializeField]
    private AudioClip _countdownClip;
    [SerializeField]
    private AudioClip _ringingClip;

    private Coroutine _alarmClockCoroutine;

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        if (_alarmClockCoroutine != null)
        {
            StopCoroutine(_alarmClockCoroutine);
        }

        _alarmClockCoroutine = StartCoroutine(AlarmClockCoroutine());
    }

    private IEnumerator AlarmClockCoroutine()
    {
        _audioSource.clip = _countdownClip;
        _audioSource.loop = true;
        _audioSource.Play();

        yield return new WaitForSeconds(_countdownTime);

        _audioSource.clip = _ringingClip;
        _audioSource.loop = false;
        _audioSource.Play();

        MainScript.Instance.MakeSound(transform.position, new Vector2(6f, 4f), 80f,
            perpetratorScript: PlayerScript.Instance, disturbanceReason: DisturbanceReason.Noise);
    }
}
