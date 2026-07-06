using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Camera;

public class DepricatedGrenadeScript : MonoBehaviour
{
    [Header("Main variables")]
    
    public float friction;

    public float explosionTime = 2f;

    [System.NonSerialized]
    public float timeSinceCreation = 0f;
    [System.NonSerialized]
    public float radiusOfSplash = 3.5f;

    private Rigidbody2D rigidBody;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Rigidbody2D rigidBody = GetComponent<Rigidbody2D>();
        rigidBody.velocity = new Vector2(rigidBody.velocity.x * (1f - (friction * Time.deltaTime)), rigidBody.velocity.y);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        Rigidbody2D rigidBody = GetComponent<Rigidbody2D>();
        rigidBody.velocity = new Vector2(rigidBody.velocity.x * (1f - (friction * Time.deltaTime)), rigidBody.velocity.y);
    }

    private void Explode()
    {
        for (int i = 0; i < HumanoidScript.ActiveHumanoidScripts.Count; i++)
        {
            HumanoidScript humanoidScript = HumanoidScript.ActiveHumanoidScripts[i];
            Vector2 humanoidPosition = humanoidScript.Position();

            if (((CustomPhysics.IsVisibilityBlocked(new Vector2(humanoidPosition.x, humanoidPosition.y + 0.3f), transform.position) == false) ||
                (CustomPhysics.IsVisibilityBlocked(new Vector2(humanoidPosition.x, humanoidPosition.y - 0.3f), transform.position) == false) ||
                (CustomPhysics.IsVisibilityBlocked(humanoidPosition, transform.position) == false)) &&
                (Vector2.Distance(humanoidPosition + new Vector2(0f, 0.3f), gameObject.transform.position) < radiusOfSplash))
            {
                humanoidScript.Die();
            }
        }

        if (Vector2.Distance(transform.position, CameraScript.Main.Camera.transform.position) < 7f)
        {
            CameraScript.Main.TriggerScreenShake(0.55f, 0.5f);
        }

        Vector2 soundPosition = new Vector2(transform.position.x, transform.position.y + 0.35f);

        MainScript.Instance.MakeSound(soundPosition, new Vector2(5f, 4f), 100f, false, null, DisturbanceReason.Explosion);

        //MainScript.Instance.MakeCircularSound(soundPosition, 100f, true, DisturbanceReason.Explosion);

        Destroy(gameObject);
    }

    private void Update()
    {
        timeSinceCreation += Time.deltaTime;

        if (explosionTime < timeSinceCreation)
        {
            Explode();
        }
    }
}
