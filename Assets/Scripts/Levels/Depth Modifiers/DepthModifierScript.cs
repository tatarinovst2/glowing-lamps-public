using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DepthModifierScript : MonoBehaviour
{
    [Header("Main variables")]
    
    public float depth;
    public List<HumanoidScript> humanoidScripts = new List<HumanoidScript>();

    private bool isDisabled = false;
    private List<HumanoidScript> currentlyCollidingHumanoidScripts = new List<HumanoidScript>();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<HumanoidScript>(out var humanoidScript))
        {
            for (int i = 0; i < humanoidScripts.Count; i++)
            {
                if (humanoidScript == humanoidScripts[i])
                {
                    if (isDisabled == false)
                    {
                        humanoidScripts[i].OnEnterDepthModifier(depth);
                    }

                    currentlyCollidingHumanoidScripts.Add(humanoidScript);
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<HumanoidScript>(out var humanoidScript))
        {
            for (int i = 0; i < humanoidScripts.Count; i++)
            {
                if (humanoidScript == humanoidScripts[i])
                {
                    humanoidScripts[i].OnExitDepthModifier();
                    currentlyCollidingHumanoidScripts.Remove(humanoidScript);
                }
            }
        }
    }

    public void Disable()
    {
        for (int i = 0; i < currentlyCollidingHumanoidScripts.Count; i++)
        {
            currentlyCollidingHumanoidScripts[i].OnExitDepthModifier();
        }
    }

    public void Enable()
    {
        for (int i = 0; i < currentlyCollidingHumanoidScripts.Count; i++)
        {
            currentlyCollidingHumanoidScripts[i].OnEnterDepthModifier(depth);
        }
    }
}
