using Kit.Controls;
using Kit.Interaction;
using Kit.Items;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public enum EnhancerType
{
    Prolonged,
    Instant
}

[System.Serializable]
public class Enhancer : Item
{
    [Header("Interaction")]
    [SerializeField]
    private Binder _binder;
    public Binder Binder => _binder;

    [SerializeField]
    private EnhancerType _enhancerType;
    public EnhancerType EnhancerType => _enhancerType;

    [SerializeField]
    private AudioClip _activationSound;
    public AudioClip ActivationSound => _activationSound;

    [Header("Post Processing Effects")]
    [SerializeField]
    private PostProcessProfile _postProcessProfile;
    public PostProcessProfile PostProcessProfile => _postProcessProfile;

    [SerializeField]
    private float _enhancerDuration = 15f;
    public float EnhancerDuration => _enhancerDuration;

    public virtual void OnActivate()
    {
        if (_activationSound != null && InteractionSoundScript.Instance != null)
        {
            InteractionSoundScript.Instance.PlayActionSound(_activationSound);
        }
    }
}
