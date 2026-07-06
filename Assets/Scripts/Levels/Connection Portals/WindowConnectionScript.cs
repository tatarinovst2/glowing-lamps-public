using System;
using System.Collections.Generic;
using Kit.Reflections;
using UnityEngine;

public class WindowConnectionScript : MonoBehaviour
{
    [Header("Mirror effect")]
    [SerializeField]
    private Vector2 _reflectionOffset = new(0f, 0f);
    [SerializeField]
    private float _alpha = 0.5f;

    [Header("Links")]
    [SerializeField]
    private GameObject _connectedWindow;

    [Header("Debug")]
    private GameObject _mirroredObjectPrefab;
    private GameObject _projectionBotPrefab;
    private List<ReflectionScript> _reflectionScripts = new();
    private List<MirrorableObjectScript> _mirrorableObjectScripts = new();

    private Collider2D _collider2D;

    private void Awake()
    {
        _mirroredObjectPrefab = Resources.Load<GameObject>("Reflections/Reflection");
        _projectionBotPrefab = Resources.Load<GameObject>("Projection/Bot Projection");

        _collider2D = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        MirrorableObjectScript mirrorableObjectScript = collision.gameObject.GetComponent<MirrorableObjectScript>();
        BotScript botScript = collision.gameObject.GetComponent<BotScript>();

        if (mirrorableObjectScript != null)
        {
            GameObject projectionObject;

            if (botScript != null)
            {
                projectionObject = Instantiate<GameObject>(_projectionBotPrefab);

                if (botScript.WindowConnectionScripts.Contains(this) == false)
                {
                    botScript.WindowConnectionScripts.Add(this);
                }

                ProjectionBotScript projectionBotScript = projectionObject.GetComponent<ProjectionBotScript>();

                if (projectionBotScript != null)
                {
                    projectionBotScript.Configure(botScript);
                }
                else
                {
                    Debug.LogError("ProjectionBotScript not found on " + projectionObject.name);
                }
            }
            else
            {
                projectionObject = Instantiate<GameObject>(_mirroredObjectPrefab);
            }

            ReflectionScript reflectionScript = projectionObject.GetComponent<ReflectionScript>();

            reflectionScript.GetComponent<SpriteRenderer>().maskInteraction =
                SpriteMaskInteraction.VisibleInsideMask;

            Transform reflectionTransform = reflectionScript.transform;

            reflectionTransform.parent = _connectedWindow.transform;

            mirrorableObjectScript.AddReflectionScript(reflectionScript);

            reflectionScript.Configure(mirrorableObjectScript);
            reflectionScript.UpdateReflection(_reflectionOffset +
                                              (Vector2)(_connectedWindow.transform.position -
                                                        gameObject.transform.position), Vector2.one, Vector2.one,
                gameObject, alpha: _alpha);

            _reflectionScripts.Add(reflectionScript);
            _mirrorableObjectScripts.Add(mirrorableObjectScript);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<MirrorableObjectScript>(out var mirrorableObjectScript))
        {
            if (_mirrorableObjectScripts.Contains(mirrorableObjectScript))
            {
                int reflectionScriptIndex = _mirrorableObjectScripts.IndexOf(mirrorableObjectScript);
                ReflectionScript reflectionScript = _reflectionScripts[reflectionScriptIndex];

                mirrorableObjectScript.RemoveReflectionScript(reflectionScript);
                Destroy(reflectionScript.gameObject);

                _reflectionScripts.Remove(reflectionScript);
                _mirrorableObjectScripts.Remove(mirrorableObjectScript);
            }
        }

        if (collision.gameObject.TryGetComponent<BotScript>(out var botScript))
        {
            if (botScript.WindowConnectionScripts.Contains(this))
            {
                botScript.WindowConnectionScripts.Remove(this);
            }
        }
    }

    private void OnEnable()
    {
        _collider2D.enabled = true;
    }

    private void OnDisable()
    {
        _collider2D.enabled = false;

        foreach (var reflectionScript in _reflectionScripts)
        {
            Destroy(reflectionScript.gameObject);
        }

        _reflectionScripts.Clear();
        _mirrorableObjectScripts.Clear();
    }

    private void LateUpdate()
    {
        foreach (ReflectionScript reflectionScript in _reflectionScripts)
        {
            reflectionScript.UpdateReflection(_reflectionOffset +
                                              (Vector2)(_connectedWindow.transform.position -
                                                        gameObject.transform.position), Vector2.one, Vector2.one,
                gameObject, alpha: _alpha);
        }
    }
}
