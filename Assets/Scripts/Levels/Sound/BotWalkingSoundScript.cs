using UnityEngine;

public class BotWalkingSoundScript : WalkingSoundScript
{
    [SerializeField]
    private AudioClip _bodyFallClip;
    [SerializeField]
    private AudioClip _bodyFallHardClip;

    private BotScript _botScript;

    protected override void Awake()
    {
        base.Awake();

        _botScript = HumanoidScript as BotScript;
    }

    protected override void Start()
    {
        base.Start();

        BodyPickUpKeyInteractableScript bodyPickUpKeyInteractableScript =
            _botScript.GetComponent<BodyPickUpKeyInteractableScript>();

        if (bodyPickUpKeyInteractableScript != null)
        {
            bodyPickUpKeyInteractableScript.OnBodyDropEvent += OnBodyDrop;
            bodyPickUpKeyInteractableScript.OnBodyPickUpEvent += OnBodyPickUp;
        }

        _botScript.OnDeathOrUnconsiuousEvent += OnDeathOrUnconsiuous;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        BodyPickUpKeyInteractableScript bodyPickUpKeyInteractableScript =
            _botScript.GetComponent<BodyPickUpKeyInteractableScript>();

        if (bodyPickUpKeyInteractableScript != null)
        {
            bodyPickUpKeyInteractableScript.OnBodyDropEvent -= OnBodyDrop;
            bodyPickUpKeyInteractableScript.OnBodyPickUpEvent -= OnBodyPickUp;
        }

        _botScript.OnDeathOrUnconsiuousEvent -= OnDeathOrUnconsiuous;
    }

    private void OnBodyDrop(BotScript botScript)
    {
        PlayOneShot(_bodyFallClip, 0.5f);
    }

    private void OnDeathOrUnconsiuous()
    {
        PlayOneShot(_bodyFallHardClip, 0.8f);
    }

    private void OnBodyPickUp(BotScript botScript)
    {
        if (botScript == null)
        {
            return;
        }

        if (AudioSource.clip == _bodyFallClip || AudioSource.clip == _bodyFallHardClip)
        {
            AudioSource.Stop();
        }
    }
}
