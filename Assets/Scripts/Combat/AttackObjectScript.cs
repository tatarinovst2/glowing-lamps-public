using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Kit.Camera;

public class AttackObjectScript : MonoBehaviour
{
    [Header("Main variables")]
    [SerializeField]
    private float _lifeTime;
    [SerializeField]
    private float _speed;
    [SerializeField]
    private Vector2 _offset = new Vector2(0.5f, 0f);

    private AttackProfile _attackProfile;
    public AttackProfile AttackProfile => _attackProfile;
    private HumanoidScript _attackerScript;
    private Vector2 _direction;

    private float _timeSinceSpawn = 0f;
    private bool _willDestroy = false;

    private Transform _transform;
    private AudioSource _audioSource;
    private Collider2D _collider2D;
    public Collider2D Collider2D => _collider2D;

    private float _soundDurationLeft;

    // [SerializeField]
    // private AudioClip[] _missAudioClips;

    [SerializeField]
    private AudioClip[] _punchClips;
    [SerializeField]
    private AudioClip[] _blockedClips;
    [SerializeField]
    private GameObject[] _successfulAttackSignPrefabs;
    [SerializeField]
    private GameObject[] _blockedAttackSignPrefabs;

    public delegate void OnAttackUsed(Vector2 attackPosition, AttackObjectScript attackObjectScript);
    public static event OnAttackUsed OnAttackUsedEvent;

    private void Awake()
    {
        _transform = GetComponent<Transform>();
        _audioSource = GetComponent<AudioSource>();
        _collider2D = GetComponent<Collider2D>();
    }

    public void Configure(AttackProfile attackProfile, HumanoidScript attackerScript, Vector2 direction, bool isFlipped)
    {
        _attackProfile = attackProfile;
        _attackerScript = attackerScript;
        _direction = direction;

        if (isFlipped)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Checks

        if (collision.gameObject.TryGetComponent<HumanoidScript>(out var humanoidScript))
        {
            if (humanoidScript == _attackerScript)
            {
                return;
            }

            if (_attackerScript is BotScript)
            {
                EntityRelationship hostileTarget = ((BotScript)_attackerScript).HostileTarget;

                if (hostileTarget != null)
                {
                    if (hostileTarget.HumanoidScript != humanoidScript)
                    {
                        return;
                    }
                }
            }
        }

        // Action

        if (collision.gameObject.TryGetComponent<PlayerScript>(out var playerScript))
        {
            playerScript.GetPunched(this, _attackerScript, out AttackResult attackResult);
            ShowAttackSign(attackResult, collision);
            PlayPunchClip(attackResult);
            OnAttackUsedEvent?.Invoke(transform.position, this);
        }
        else if (collision.gameObject.TryGetComponent<BotScript>(out var botScript))
        {
            // Checks

            if (botScript.Attackable == false)
            {
                return;
            }

            if (botScript.State is State.Dead or State.Unconscious)
            {
                return;
            }
            
            if (_attackerScript is BotScript)
            {
                if (CheckForBeingInTheSameGroup(botScript, (BotScript)_attackerScript))
                {
                    return;
                }
            }

            // If bot to attack itself is close to attacking // TODO: Let's not have this thing for ease

            // if (botScript is CombatBotScript)
            // {
            //     CombatBotScript combatBotScriptToAttack = (CombatBotScript)botScript;
            //
            //     if ((combatBotScriptToAttack.State == State.Combat) &&
            //         (combatBotScriptToAttack.CloseCombatState == CloseCombatState.PrepareAttack))
            //     {
            //         if (_attackerScript is not PlayerScript ||
            //             EnhancerSystem.Instance == null || EnhancerSystem.Instance.ActiveEnhancer == null ||
            //             EnhancerSystem.Instance.ActiveEnhancer is not Jupiter)
            //         {
            //             if (_attackerScript.TimeSinceLastStunned > 5f)
            //             {
            //                 combatBotScriptToAttack.SetIsStunned(true, 1f);
            //             }
            //
            //             _attackerScript.SetIsStunned(true, 1f);
            //             PlayPunchClip(AttackResult.Blocked);
            //             OnAttackUsedEvent?.Invoke(transform.position, this);
            //             return;
            //         }
            //     }
            // }

            // Damage

            botScript.GetPunched(this, _attackerScript, out AttackResult attackResult);
            ShowAttackSign(attackResult, collision);
            PlayPunchClip(attackResult);
            MainScript.Instance.MakeSound(botScript.Position(), new Vector2(4f, 2f), 10f, perpetratorScript: PlayerScript.Instance);

            // Antagonize if the target is neutral

            botScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight, ViewTowardsUpdateRule.ActiveOnly);

            // Screenshake of player

            if (_attackerScript is PlayerScript)
            {
                CameraScript.Main.TriggerScreenShake(0.2f, 0.25f);
            }

            // Event

            OnAttackUsedEvent?.Invoke(transform.position, this);
        }
        else if (collision.gameObject.TryGetComponent<CarScript>(out CarScript carScript))
        {
            if (carScript.Exploded || carScript.CarAlarmScript == null)
            {
                return;
            }

            if (_attackerScript is BotScript attackerBotScript)
            {
                if (carScript.CarAlarmScript.BotScriptsToAlert.Contains(attackerBotScript))
                {
                    return;
                }
            }

            carScript.GetHit(_attackProfile.Damage, _attackerScript);
            PlayPunchClip();
        }
        else if (collision.gameObject.TryGetComponent<IDamageable>(out IDamageable damageable)) // Everything other than humanoids
        {
            damageable.GetHit(_attackProfile.Damage, _attackerScript);
        }

        bool CheckForBeingInTheSameGroup(BotScript botScript1, BotScript botScript2)
        {
            if (botScript1.DoesBelongToGroup == false)
            {
                return false;
            }

            if (botScript2.DoesBelongToGroup == false)
            {
                return false;
            }

            if (botScript1.Group == botScript2.Group)
            {
                return true;
            }

            return false;
        }
    }

    private void PlayPunchClip(AttackResult attackResult)
    {
        AudioClip audioClip;

        if (attackResult == AttackResult.Blocked)
        {
            if (_blockedClips.Length == 0)
            {
                Debug.LogError("No blockedClips found!");
                return;
            }

            audioClip = _blockedClips[Random.Range(0, _blockedClips.Length)];
        }
        else
        {
            if (_punchClips.Length == 0)
            {
                Debug.LogError("No punchClips found!");
                return;
            }

            audioClip = _punchClips[Random.Range(0, _punchClips.Length)];
        }

        _audioSource.clip = audioClip;
        _audioSource.Play();
        _soundDurationLeft = audioClip.length;
    }

    private void PlayPunchClip()
    {
        if (_punchClips.Length == 0)
        {
            Debug.LogError("No punchClips found!");
            return;
        }

        AudioClip audioClip = _punchClips[Random.Range(0, _punchClips.Length)];

        _audioSource.clip = audioClip;
        _audioSource.Play();
        _soundDurationLeft = audioClip.length;
    }

    private void ShowAttackSign(AttackResult attackResult, Collider2D collision)
    {
        Vector2 collisionPosition = collision.ClosestPoint(_transform.position);

        GameObject attackSignPrefab;

        if (attackResult is AttackResult.Successful)
        {
            if (_successfulAttackSignPrefabs.Length == 0)
            {
                Debug.LogError("No successfulAttackSignPrefab found!");
                return;
            }

            attackSignPrefab = 
                Instantiate(_successfulAttackSignPrefabs[Random.Range(0, _successfulAttackSignPrefabs.Length)]);
        }
        else
        {
            if (_blockedAttackSignPrefabs.Length == 0)
            {
                Debug.LogError("No blockedAttackSignPrefab found!");
                return;
            }

            attackSignPrefab =
                Instantiate(_blockedAttackSignPrefabs[Random.Range(0, _blockedAttackSignPrefabs.Length)]);
        }

        attackSignPrefab.transform.position = new Vector3(collisionPosition.x, collisionPosition.y, attackSignPrefab.transform.position.z);
    }

    public Vector2 GetOffset(bool isFlipped)
    {
        float multipler = 1f;

        if (_attackerScript is PlayerScript)
        {
            if (EnhancerSystem.Instance != null)
            {
                if (EnhancerSystem.Instance.ActiveEnhancer != null && EnhancerSystem.Instance.ActiveEnhancer is Jupiter)
                {
                    multipler = ((Jupiter)EnhancerSystem.Instance.ActiveEnhancer).PlayerSize;
                }
            }
        }

        if (isFlipped == false)
        {
            return _offset * multipler;
        }

        return new Vector2(-_offset.x, _offset.y) * multipler;
    }

    private void UpdateMovement()
    {
        _transform.position += (Vector3)(_direction * _speed) * Time.deltaTime;
    }

    private void Update()
    {
        UpdateMovement();

        if (_willDestroy)
        {
            return;
        }

        _timeSinceSpawn += PlayerScript.Instance.DeltaTime();

        if (_soundDurationLeft > 0f)
        {
            _soundDurationLeft -= PlayerScript.Instance.DeltaTime();
        }

        if (_timeSinceSpawn >= _lifeTime)
        {
            if (_soundDurationLeft > 0f)
            {
                _collider2D.enabled = false;
                return;
            }

            _willDestroy = true;

            if (TryGetComponent<AttackTransparencyScript>(out var transparencyScript))
            {
                StartCoroutine(transparencyScript.FadeOutWithDestoryCoroutine());
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
