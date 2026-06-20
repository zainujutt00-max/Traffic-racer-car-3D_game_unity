using System.Collections;
using UnityEngine;

public class LifeSpawner : MonoBehaviour
{
    [SerializeField] private Transform[] lanes;
    [SerializeField] private GameObject lifePickupPrefab;
    [SerializeField] private CarController carController;
    [SerializeField] private UiManager uiManager;
    [SerializeField] private float minSpawnTime = 12f;
    [SerializeField] private float maxSpawnTime = 18f;
    [SerializeField] private float spawnDistanceAhead = 60f;
    [SerializeField] private float pickupHeight = 1.25f;

    void Start()
    {
        StartCoroutine(SpawnLifePickups());
    }

    IEnumerator SpawnLifePickups()
    {
        yield return new WaitForSeconds(2f);

        while (carController == null || uiManager == null)
        {
            if (carController == null)
            {
                carController = FindObjectOfType<CarController>();
            }

            if (uiManager == null)
            {
                uiManager = FindObjectOfType<UiManager>();
            }

            yield return new WaitForSeconds(0.25f);
        }

        while (true)
        {
            if (carController == null)
            {
                carController = FindObjectOfType<CarController>();
            }

            if (uiManager == null)
            {
                uiManager = FindObjectOfType<UiManager>();
            }

            if (ShouldSpawnLifePickup())
            {
                SpawnLifePickup();
            }

            yield return new WaitForSeconds(GetSpawnDelay());
        }
    }

    float GetSpawnDelay()
    {
        if (uiManager == null)
        {
            return Random.Range(minSpawnTime, maxSpawnTime);
        }

        if (uiManager.GetLives() <= 1)
        {
            return Random.Range(8f, 12f);
        }

        return Random.Range(minSpawnTime, maxSpawnTime);
    }

    bool ShouldSpawnLifePickup()
    {
        if (carController == null || uiManager == null || lifePickupPrefab == null)
        {
            return false;
        }

        if (carController.HasCrashed)
        {
            return false;
        }

        return !uiManager.IsAtMaxLives();
    }

    void SpawnLifePickup()
    {
        if (lanes == null || lanes.Length == 0 || carController == null)
        {
            return;
        }

        int laneIndex = Random.Range(0, lanes.Length);
        Vector3 spawnPos = lanes[laneIndex].position;
        spawnPos.z = carController.transform.position.z + spawnDistanceAhead;
        spawnPos.y = pickupHeight;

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
