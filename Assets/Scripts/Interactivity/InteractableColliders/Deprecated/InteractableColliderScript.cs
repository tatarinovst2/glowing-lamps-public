using System.Collections;
using System.Collections.Generic;
using Kit.Controls;
using UnityEngine;
using Kit.Interaction;

[RequireComponent(typeof(Collider2D))]
public class InteractableColliderScript : MonoBehaviour
{
    [SerializeField]
    private List<KeyInteractableObjectScript> _interactableObjectScripts = new();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Player"))
        {
            return;
        }

        if (TryGetComponent<PlayerScript>(out var _) == false)
        {
            return;
        }

        foreach (KeyInteractableObjectScript interactableObjectScript in _interactableObjectScripts)
        {
            interactableObjectScript.enabled = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Player"))
        {
            return;
        }

        if (TryGetComponent<PlayerScript>(out var _) == false)
        {
            return;
        }

        foreach (KeyInteractableObjectScript interactableObjectScript in _interactableObjectScripts)
        {
            interactableObjectScript.enabled = false;
        }
    }

    private void OnDisable()
    {
        foreach (KeyInteractableObjectScript interactableObjectScript in _interactableObjectScripts)
        {
            interactableObjectScript.enabled = false;
        }
    }
}
