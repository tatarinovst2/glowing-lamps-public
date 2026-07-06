using Kit.Interaction;
using UnityEngine;

public class EmergencyShutdownButtonScript : GLKeyInteractableObjectScript
{
    [SerializeField]
    private Sprite _buttonPressedSprite;
    private SpriteRenderer _spriteRenderer;

    public delegate void OnEmergencyShutdownButtonPressed();
    public OnEmergencyShutdownButtonPressed OnEmergencyShutdownButtonPressedEvent;

    protected override void Start()
    {
        base.Start();

        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        StartCoroutine(ShutdownCoroutine());
    }

    private System.Collections.IEnumerator ShutdownCoroutine()
    {
        _spriteRenderer.sprite = _buttonPressedSprite;
        yield return new WaitForSeconds(0.5f);

        OnEmergencyShutdownButtonPressedEvent?.Invoke();
    }
}
