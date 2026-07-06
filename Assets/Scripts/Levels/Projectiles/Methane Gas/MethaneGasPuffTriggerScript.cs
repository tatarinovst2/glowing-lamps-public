using System;
using Kit.Dialogue;
using Kit.Lines;
using UnityEngine;

public class MethaneGasPuffTriggerScript : MonoBehaviour
{
    [SerializeField]
    private GameObject _explosionPuffPrefab;
    [SerializeField]
    private Line _itSmellsOfGasLine;

    private bool _exploded;

    private static float _lastTimeOfLine;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<ShotScript>(out var shotScript))
        {
            Explode();
        }
        else if (collision.gameObject.TryGetComponent<SparkScript>(out var sparkScript))
        {
            Explode();
        }
        else if (collision.gameObject.TryGetComponent<PlayerScript>(out var playerScript))
        {
            if (_lastTimeOfLine + 30f < Time.time)
            {
                PlayerDialogueableScript.Instance.SayLinesWrapper(_itSmellsOfGasLine);
                _lastTimeOfLine = Time.time;
            }
        }
    }

    private void Explode()
    {
        if (_exploded)
        {
            return;
        }

        _exploded = true;

        GameObject explosionPuff = Instantiate(_explosionPuffPrefab, transform.position, Quaternion.identity);

        SmokePuffScript smokePuffScript = explosionPuff.GetComponent<SmokePuffScript>();
        smokePuffScript.Configure(0f, 1f);

        Destroy(transform.parent.gameObject);
    }
}
