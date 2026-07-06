using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public abstract class LivingBotScript : BotScript
{
    private List<LightScript> _neighboringLightScripts = new();
    public List<LightScript> NeighboringLightScripts => _neighboringLightScripts;

    // Carbomorphine

    [FormerlySerializedAs("isUsingCarbomorphine")] 
    [SerializeField]
    private bool _isUsingCarbomorphine;
    public bool IsUsingCarbomorphine => _isUsingCarbomorphine;

    private float _timeSinceLastBubbleProduced;
    private float _timeToWaitBeforeProducingBubble;

    protected void TryUpdateBubbleProducing()
    {
        if (IsUsingCarbomorphine == false)
        {
            return;
        }

        _timeSinceLastBubbleProduced += UnbiasedDeltaTime;

        if (_timeSinceLastBubbleProduced >= _timeToWaitBeforeProducingBubble)
        {
            float timeToWaitBeforeProducingBubble = Random.Range(1f, 2f);
            _timeToWaitBeforeProducingBubble = timeToWaitBeforeProducingBubble;
            _timeSinceLastBubbleProduced = 0f;

            GameObject bubblePrefab = Resources.Load<GameObject>("Goo Bubbles/DarkOne_Bubble " + Random.Range(1, 5));
            GameObject bubble = Instantiate(bubblePrefab);
            bubble.transform.position = (Vector3)Position() + new Vector3(Random.Range(-0.2f, 0.2f), 0f, 5f);
        }
    }

    //

    public void BecomePossessed()
    {
        if (IsUsingCarbomorphine == false)
        {
            Debug.LogError("BecomePossessed called, but this bot: " + BotTag + " does not use carbomorphine");
            return;
        }

        SetState(State.Possessed);

        GameObject darkOnePrefab = Resources.Load<GameObject>("DarkOne/DarkOneBot");

        GameObject darkOne = Instantiate<GameObject>(darkOnePrefab);
        darkOne.transform.position = Transform.position + new Vector3(RigidBody.velocity.x * 0.1f, 0f, 0f);

        DarkOneScript darkOneScript = darkOne.GetComponent<DarkOneScript>();
        darkOneScript.HostBotScript = this;
        darkOneScript.ConfigureDarkOnesHostiles();

        darkOneScript.SetIsFlipped(IsFlipped);
        darkOneScript.transform.localScale = new Vector3(Transform.localScale.x, darkOneScript.transform.localScale.y, darkOneScript.transform.localScale.z);

        SetActive(false);
    }

    public void LeavePossessed()
    {
        SetActive(true);
        Die();
        //SetState(State.Dead);
        //ForceChangeAnimationName("Bot_Dies", 0.6f);
    }

    protected override void UpdateIsInsideLight()
    {
        IsInsideLight previousIsInsideLight = IsInsideLight;

        base.UpdateIsInsideLight();

        if (IsUsingCarbomorphine == false)
        {
            return;
        }

        if (previousIsInsideLight != IsInsideLight)
        {
            if (IsInsideLight == IsInsideLight.No)
            {
                BecomePossessed();
            }
        }
    }

    protected override void Update()
    {
        base.Update();

        TryUpdateBubbleProducing();
    }
}
