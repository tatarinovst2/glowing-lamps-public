using System;
using System.Collections;
using System.Collections.Generic;
using Kit.Effects;
using Kit.Items;
using Kit.Messages;
using Kit.Saving;
using UnityEngine;

public class EnhancerSystem : MonoBehaviour, ISaveable
{
    private static EnhancerSystem _instance;
    public static EnhancerSystem Instance => _instance;
    
    private Enhancer _activeEnhancer;
    public Enhancer ActiveEnhancer => _activeEnhancer;

    [SerializeField]
    private List<Enhancer> _enhancers;
    public List<Enhancer> Enhancers => _enhancers;

    public delegate void OnEnhancerActivated(Enhancer enhancer);
    public static event OnEnhancerActivated OnEnhancerActivatedEvent;

    public delegate void OnEnhancerDeactivated(Enhancer enhancer);
    public static event OnEnhancerDeactivated OnEnhancerDeactivatedEvent;

    private float _timeSinceActivation;

    private void Awake()
    {
        _instance = this;
    }

    public void ActivateEnhancer(Enhancer enhancer)
    {
        if (_activeEnhancer != null && enhancer.EnhancerType is EnhancerType.Prolonged)
        {
            Debug.LogError("_activeEnhancer is not null. Already using an enhancer!");
            return;
        }

        if (ItemSystem.Instance.ContainsActiveItemCell(enhancer.Name, out ItemCell itemCell))
        {
            if (itemCell.CurrentAmount == 0)
            {
                MessageSystem.Instance.ShowMessage(MessageSystem.Instance.GetMessage("not_enough_items"));
                return;
            }
        }
        else
        {
            MessageSystem.Instance.ShowMessage(MessageSystem.Instance.GetMessage("not_enough_items"));
            return;
        }

        ItemSystem.Instance.TryUseItem(enhancer, 1);
        enhancer.OnActivate();

        if (enhancer.EnhancerType is EnhancerType.Prolonged)
        {
            StartCoroutine(ProlongedEnhancerCoroutine(enhancer));
        }
    }

    private IEnumerator ProlongedEnhancerCoroutine(Enhancer enhancer, float startingTimeSinceActivation = 0f)
    {
        if (_activeEnhancer != null)
        {
            Debug.LogError("Enhancer already activated!");
            yield break;
        }

        _activeEnhancer = enhancer;
        OnEnhancerActivatedEvent?.Invoke(enhancer);
        _timeSinceActivation = startingTimeSinceActivation;

        if (EffectsScript.Instance is GLEffectsScript)
        {
            ((GLEffectsScript)EffectsScript.Instance).EnhancerTransition.Play();
        }

        while (_timeSinceActivation < enhancer.EnhancerDuration)
        {
            _timeSinceActivation += Time.deltaTime;
            yield return null;
        }

        _activeEnhancer = null;
        OnEnhancerDeactivatedEvent?.Invoke(enhancer);

        if (EffectsScript.Instance is GLEffectsScript)
        {
            ((GLEffectsScript)EffectsScript.Instance).EnhancerExitTransition.Play();
        }
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("EnhancerSystemIsEnhancerActive", _activeEnhancer != null);

        if (_activeEnhancer == null)
        {
            return;
        }

        SaveSystem.SavePrefs.SetString("EnhancerSystemEnhancerName", _activeEnhancer.Name);
        SaveSystem.SavePrefs.SetFloat("EnhancerSystemTimeSinceActivation", _timeSinceActivation);
    }

    public void Load()
    {
        bool isEnhancerActive = SaveSystem.SavePrefs.GetBool("EnhancerSystemIsEnhancerActive");

        if (isEnhancerActive == false)
        {
            return;
        }

        string activeEnhancerName = SaveSystem.SavePrefs.GetString("EnhancerSystemEnhancerName");
        float timeSinceActivation = SaveSystem.SavePrefs.GetFloat("EnhancerSystemTimeSinceActivation");

        foreach (Enhancer enhancer in _enhancers)
        {
            if (enhancer.Name == activeEnhancerName)
            {
                StartCoroutine(ProlongedEnhancerCoroutine(enhancer, startingTimeSinceActivation: timeSinceActivation));
                break;
            }
        }
    }
}
