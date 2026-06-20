using System.Collections;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private Transform[] lanes;
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private GameObject magnetPrefab;
    [SerializeField] private CarController carController;
    [SerializeField] private UiManager uiManager;
    [SerializeField] private float minSpawnTime = 4f;
    [SerializeField] private float maxSpawnTime = 8f;
    [SerializeField] private float minMagnetSpawnTime = 28f;
    [SerializeField] private float maxMagnetSpawnTime = 42f;
    [SerializeField] private GameObject jumpRampPrefab;
    [SerializeField] private float minJumpRampSpawnTime = 16f;
    [SerializeField] private float maxJumpRampSpawnTime = 24f;
    [SerializeField] private float jumpRampSpawnDistanceAhead = 55f;
    [SerializeField] private GameObject lifePickupPrefab;
    [SerializeField] private float minLifeSpawnTime = 10f;
    [SerializeField] private float maxLifeSpawnTime = 16f;
    [SerializeField] private float lifeSpawnDistanceAhead = 60f;
    [SerializeField] private float spawnDistanceAhead = 60f;
    [SerializeField] private float coinHeight = 1.2f;

    private float magnetSpawnTimer;
    private float jumpRampSpawnTimer;
    private float lifeSpawnTimer;

    void Start()
    {
        if (carController == null)
        {
            carController = FindObjectOfType<CarController>();
        }

        if (uiManager == null)
        {
            uiManager = FindObjectOfType<UiManager>();
        }

        if (magnetPrefab == null)
        {
            magnetPrefab = Resources.Load<GameObject>("Magnet");
        }

        magnetSpawnTimer = Random.Range(minMagnetSpawnTime * 0.6f, minMagnetSpawnTime);
        jumpRampSpawnTimer = Random.Range(minJumpRampSpawnTime * 0.5f, minJumpRampSpawnTime);
        lifeSpawnTimer = Random.Range(minLifeSpawnTime * 0.4f, minLifeSpawnTime);
        StartCoroutine(SpawnCoins());
    }

    IEnumerator SpawnCoins()
    {
        yield return new WaitForSeconds(2f);

        while (true)
        {
            float waitTime = Random.Range(minSpawnTime, maxSpawnTime);

            if (carController != null && carController.CarSpeed() > 5f)
            {
                magnetSpawnTimer -= waitTime;
                jumpRampSpawnTimer -= waitTime;

                if (ShouldSpawnLifePickup())
                {
                    lifeSpawnTimer -= waitTime;
                    if (lifeSpawnTimer <= 0f)
                    {
                        SpawnLifePickup();
                        lifeSpawnTimer = GetLifeSpawnInterval();
                        yield return new WaitForSeconds(waitTime);
                        continue;
                    }
                }
                else
                {
                    lifeSpawnTimer = Random.Range(minLifeSpawnTime * 0.4f, minLifeSpawnTime);
                }

                if (jumpRampPrefab != null && jumpRampSpawnTimer <= 0f)
                {
                    SpawnJumpRamp();
                    jumpRampSpawnTimer = Random.Range(minJumpRampSpawnTime, maxJumpRampSpawnTime);
                }
                else if (magnetPrefab != null && magnetSpawnTimer <= 0f)
                {
                    SpawnMagnet();
                    magnetSpawnTimer = Random.Range(minMagnetSpawnTime, maxMagnetSpawnTime);
                }
                else
                {
                    SpawnCoin();
                }
            }

            yield return new WaitForSeconds(waitTime);
        }
    }

    void SpawnCoin()
    {
        if (lanes == null || lanes.Length == 0 || coinPrefab == null || carController == null)
        {
            return;
        }

        int laneIndex = Random.Range(0, lanes.Length);
        Vector3 spawnPos = lanes[laneIndex].position;
        spawnPos.y = coinHeight;
        spawnPos.z = carController.transform.position.z + spawnDistanceAhead;

        GameObject coin = Instantiate(coinPrefab, spawnPos, Quaternion.identity);
        Coin coinScript = coin.GetComponent<Coin>();
        if (coinScript != null)
        {
            coinScript.Initialize(uiManager, carController.transform);
        }
    }

    void SpawnMagnet()
    {
        if (lanes == null || lanes.Length == 0 || magnetPrefab == null || carController == null)
        {
            return;
        }

        int laneIndex = Random.Range(0, lanes.Length);
        Vector3 spawnPos = lanes[laneIndex].position;
        spawnPos.y = coinHeight + 0.35f;
        spawnPos.z = carController.transform.position.z + spawnDistanceAhead;

        GameObject magnet = Instantiate(magnetPrefab, spawnPos, Quaternion.identity);
        MagnetPickup magnetScript = magnet.GetComponent<MagnetPickup>();
        if (magnetScript != null)
        {
            magnetScript.Initialize(carController.transform);
        }
    }

    void SpawnJumpRamp()
    {
        if (lanes == null || lanes.Length == 0 || jumpRampPrefab == null || carController == null)
        {
            return;
        }

        int laneIndex = Random.Range(0, lanes.Length);
        Vector3 spawnPos = lanes[laneIndex].position;
        spawnPos.z = carController.transform.position.z + jumpRampSpawnDistanceAhead;

        if (Physics.Raycast(spawnPos + Vector3.up * 10f, Vector3.down, out RaycastHit hit, 25f, ~0, QueryTriggerInteraction.Ignore))
        {
            spawnPos.y = hit.point.y + 0.06f;
        }
        else
        {
            spawnPos.y = 0.06f;
        }

        GameObject ramp = Instantiate(jumpRampPrefab, spawnPos, Quaternion.identity);
        JumpRamp rampScript = ramp.GetComponent<JumpRamp>();
        if (rampScript != null)
        {
            rampScript.Initialize(carController.transform);
        }
    }

    bool ShouldSpawnLifePickup()
    {
        return lifePickupPrefab != null
            && uiManager != null
            && carController != null
            && !carController.HasCrashed
            && !uiManager.IsAtMaxLives();
    }

    float GetLifeSpawnInterval()
    {
        if (uiManager != null && uiManager.GetLives() <= 1)
        {
            return Random.Range(8f, 12f);
        }

        return Random.Range(minLifeSpawnTime, maxLifeSpawnTime);
    }

    void SpawnLifePickup()
    {
        if (lanes == null || lanes.Length == 0 || lifePickupPrefab == null || carController == null)
        {
            return;
        }

        int laneIndex = Random.Range(0, lanes.Length);
        Vector3 spawnPos = lanes[laneIndex].position;
        spawnPos.y = coinHeight + 0.1f;
        spawnPos.z = carController.transform.position.z + lifeSpawnDistanceAhead;

        GameObject pickup = Instantiate(lifePickupPrefab, spawnPos, Quaternion.identity);
        LifePickup lifeScript = pickup.GetComponent<LifePickup>();
        if (lifeScript != null)
        {
            lifeScript.Initialize(uiManager, carController.transform);
        }
    }

    public void SetCarController(CarController controller)
    {
        carController = controller;
    }

    public void SetUiManager(UiManager manager)
    {
        uiManager = manager;
    }
}
