using System.Collections.Generic;
using Kit.UI;
using Kit.Utility;
using Kit.RNG;
using Tayx.Graphy.Utils.NumString;
using UnityEngine;

public class BloodParticlesSystem : MonoBehaviour
{
    private static BloodParticlesSystem _instance;
    public static BloodParticlesSystem Instance => _instance;

    [SerializeField]
    private GameObject _bloodParticlePrefab;
    private List<GameObject> _bloodParticlesPool = new();
    private List<GameObject> _bloodParticlesInUse = new();

    [SerializeField]
    private List<GameObject> _bloodSplatterOnCanvasPrefabs = new();
    private Generator<GameObject> _bloodSplatterOnCanvasPrefabsGenerator;
    private List<GameObject> _bloodSplatterOnCanvasInUse = new();

    [SerializeField]
    private List<GameObject> _bloodSplatterInWorldPrefabs = new();
    private Generator<GameObject> _bloodSplatterInWorldPrefabsGenerator;

    [SerializeField]
    private List<OptimizationZoneScript> _buildingsForWhichSplatterInWorldGenerated = new();

    private GameObject _bloodParticlesParent;

    private void Awake()
    {
        _instance = this;

        _bloodSplatterOnCanvasPrefabsGenerator = new Generator<GameObject>(_bloodSplatterOnCanvasPrefabs);
        _bloodSplatterInWorldPrefabsGenerator = new Generator<GameObject>(_bloodSplatterInWorldPrefabs);
    }

    private void Start()
    {
        HumanoidScript.OnGotPunchedStaticEvent += OnHumanoidGotPunched;
        HumanoidScript.OnGotShotStaticEvent += OnHumanoidGotShot;
        PlayerScript.Instance.OnPlayerDidRespawnEvent += OnPlayerDidRespawn;

        _bloodParticlesParent = new GameObject("BloodParticlesParent");

        CreatePool();
    }

    private void OnDestroy()
    {
        _instance = null;

        HumanoidScript.OnGotPunchedStaticEvent -= OnHumanoidGotPunched;
        HumanoidScript.OnGotShotStaticEvent -= OnHumanoidGotShot;

        if (PlayerScript.Instance != null)
        {
            PlayerScript.Instance.OnPlayerDidRespawnEvent -= OnPlayerDidRespawn;
        }
    }

    // Pool

    private void CreatePool()
    {
        for (int i = 0; i < 20; i++)
        {
            GameObject bloodParticle = Instantiate(_bloodParticlePrefab, _bloodParticlesParent.transform);
            bloodParticle.SetActive(false);
            _bloodParticlesPool.Add(bloodParticle);

            if (bloodParticle.TryGetComponent(out RemoveOnTimeScript removeOnTimeScript))
            {
                removeOnTimeScript.OnRemoveOnTimeEvent += OnBloodParticleDestroyed;
            }
        }
    }

    private GameObject GetBloodParticleFromPool()
    {
        if (_bloodParticlesPool.Count > 0)
        {
            GameObject obj = _bloodParticlesPool[0];
            _bloodParticlesPool.RemoveAt(0);
            _bloodParticlesInUse.Add(obj);
            return obj;
        }

        GameObject newObj = Instantiate(_bloodParticlePrefab, _bloodParticlesParent.transform);
        _bloodParticlesInUse.Add(newObj);
        return newObj;
    }

    private void OnBloodParticleDestroyed(GameObject obj)
    {
        _bloodParticlesInUse.Remove(obj);
        _bloodParticlesPool.Add(obj);

        obj.SetActive(false);

        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1f);

        if (obj.TryGetComponent(out RemoveOnTimeScript removeOnTimeScript))
        {
            removeOnTimeScript.Restart();
        }

        if (obj.TryGetComponent(out BloodParticleScript bloodParticleScript))
        {
            bloodParticleScript.Reset();
        }
    }

    // Core Spawn Methods

    private void SpawnBloodParticles(Vector2 position, int count, float directionSign)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject particle = GetBloodParticleFromPool();

            Vector2 offset = UnityEngine.Random.insideUnitCircle * 0.2f;
            particle.transform.position = position + offset;
            particle.SetActive(true);

            float xVelocity = UnityEngine.Random.Range(2f, 5f) * directionSign;
            float yVelocity = UnityEngine.Random.Range(-0.2f, 0.5f);

            particle.GetComponent<Rigidbody2D>().velocity = new Vector2(xVelocity, yVelocity);
        }
    }

    private void SpawnBloodSplatterOnCanvas(int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject prefab = _bloodSplatterOnCanvasPrefabsGenerator.Next();
            Vector2 positionCloseToEdge = RandomEdgeScreenPosition();

            GameObject bloodSplatterOnCanvas = UICanvasScript.CreateElement(prefab, positionCloseToEdge, 1f);
            _bloodSplatterOnCanvasInUse.Add(bloodSplatterOnCanvas);

            if (bloodSplatterOnCanvas.TryGetComponent(out RemoveOnTimeScript removeOnTimeScript))
            {
                removeOnTimeScript.OnRemoveOnTimeEvent += OnBloodSplatterOnCanvasDestroyed;
            }
        }
    }

    private void SpawnBloodSplatterInWorld(Vector2 position, float directionSign, int count)
    {
        OptimizationZoneScript zone = GetPlayerZone();

        if (zone == null)
        {
            return;
        }

        for (int i = 0; i < count; i++)
        {
            GameObject prefab = _bloodSplatterInWorldPrefabsGenerator.Next();

            Vector2 offset = new Vector2(0.2f * directionSign, 0.3f) + UnityEngine.Random.insideUnitCircle * 0.2f;
            Vector3 spawnPosition = position + offset;

            spawnPosition.z = prefab.transform.position.z;

            GameObject bloodSplatterInWorld = Instantiate(prefab, spawnPosition, Quaternion.identity);
            bloodSplatterInWorld.transform.SetParent(zone.transform);
        }
    }

    private OptimizationZoneScript GetPlayerZone()
    {
        foreach (var zone in _buildingsForWhichSplatterInWorldGenerated)
        {
            if (zone.IsPlayerInside)
            {
                return zone;
            }
        }

        return null;
    }

    // Events

    private void OnHumanoidGotPunched(HumanoidScript humanoid, AttackObjectScript attack, HumanoidScript attacked, AttackResult result)
    {
        if (result == AttackResult.Blocked) return;

        Vector2 hitPos = attack.Collider2D.ClosestPoint(humanoid.transform.position + Vector3.up * 0.3f);
        float dir = attacked.transform.position.x < attack.transform.position.x ? 1f : -1f;

        int damage = attack.AttackProfile.Damage.ToInt();

        if (humanoid is PlayerScript)
        {
            SpawnBloodSplatterOnCanvas(1);
        }

        SpawnBloodParticles(hitPos, damage * 5, dir);
        SpawnBloodSplatterInWorld(hitPos, dir, 1);
    }

    private void OnHumanoidGotShot(HumanoidScript humanoid, ShotScript shot, HumanoidScript attacker, bool lethal)
    {
        Vector2 hitPos = shot.transform.position;
        float dir = humanoid.transform.position.x < attacker.transform.position.x ? -1f : 1f;

        int particleCount = UnityEngine.Random.Range(10, 16);
        int worldSplatterCount = UnityEngine.Random.Range(2, 4);

        if (humanoid is PlayerScript)
        {
            SpawnBloodSplatterOnCanvas(UnityEngine.Random.Range(2, 4));
        }

        SpawnBloodParticles(hitPos, particleCount, dir);
        SpawnBloodSplatterInWorld(hitPos, dir, worldSplatterCount);
    }

    private void OnPlayerDidRespawn()
    {
        for (int i = _bloodSplatterOnCanvasInUse.Count - 1; i >= 0; i--)
        {
            if (_bloodSplatterOnCanvasInUse[i] != null)
            {
                Destroy(_bloodSplatterOnCanvasInUse[i]);
            }
        }

        _bloodSplatterOnCanvasInUse.Clear();
    }

    private void OnBloodSplatterOnCanvasDestroyed(GameObject obj)
    {
        _bloodSplatterOnCanvasInUse.Remove(obj);

        if (obj.TryGetComponent(out RemoveOnTimeScript rot))
        {
            rot.OnRemoveOnTimeEvent -= OnBloodSplatterOnCanvasDestroyed;
        }
    }

    // Helpers

    private Vector2 RandomEdgeScreenPosition()
    {
        int edge = UnityEngine.Random.Range(0, 4);

        float canvasWidth = UICanvasScript.Canvas.GetComponent<RectTransform>().rect.width / 2;
        float canvasHeight = UICanvasScript.Canvas.GetComponent<RectTransform>().rect.height / 2;

        float margin;

        switch (edge)
        {
            case 0:
                margin = UnityEngine.Random.Range(canvasHeight * 0.05f, canvasHeight * 0.2f);
                return new Vector2(UnityEngine.Random.Range(-(canvasWidth - margin), canvasWidth - margin), canvasHeight - margin);

            case 1:
                margin = UnityEngine.Random.Range(canvasHeight * 0.05f, canvasHeight * 0.2f);
                return new Vector2(UnityEngine.Random.Range(-(canvasWidth - margin), canvasWidth - margin), -canvasHeight + margin);

            case 2:
                margin = UnityEngine.Random.Range(canvasWidth * 0.05f, canvasWidth * 0.2f);
                return new Vector2(-canvasWidth + margin, UnityEngine.Random.Range(-(canvasHeight - margin), canvasHeight - margin));

            case 3:
                margin = UnityEngine.Random.Range(canvasWidth * 0.05f, canvasWidth * 0.2f);
                return new Vector2(canvasWidth - margin, UnityEngine.Random.Range(-(canvasHeight - margin), canvasHeight - margin));
        }

        return Vector2.zero;
    }
}
