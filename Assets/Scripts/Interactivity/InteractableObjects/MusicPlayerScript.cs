using Kit.Interaction;
using UnityEngine;

public class MusicPlayerScript : GLKeyInteractableObjectScript
{
    [SerializeField]
    private AudioSource _audioSource;

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        if (_audioSource.isPlaying)
        {
            _audioSource.Pause();
        }
        else
        {
            _audioSource.Play();
        }
    }
}
