using System.Collections.Generic;
using UnityEngine;

public class StunMineObjectScript : MonoBehaviour
{
    [SerializeField]
    private int _charges = 1;

    private ExplosionScript _explosionScript;

    private List<BotScript> _stunnedBots = new();
    private float _lastStunnedBotsUpdateTime;

    private void Awake()
    {
        _explosionScript = GetComponent<ExplosionScript>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<BotScript>(out var botScript))
        {
            if (botScript.State is not State.Dead and not State.Inactive and not State.Unconscious)
            {
                if (_stunnedBots.Contains(botScript))
                {
                    return;
                }

                _explosionScript.Explode();
                _stunnedBots.Add(botScript);
                _lastStunnedBotsUpdateTime = Time.time;

                _charges -= 1;

                if (_charges <= 0)
                {
                    Destroy(gameObject);
                }
            }
        }
    }

    private void Update()
    {
        if (_stunnedBots.Count > 0 && Time.time - _lastStunnedBotsUpdateTime > 60f)
        {
            _stunnedBots.Clear();
        }
    }
}
