using System.Collections;
using UnityEngine;

public class JumpRampSpawner : MonoBehaviour
{
    [SerializeField] private Transform[] lanes;
    [SerializeField] private GameObject jumpRampPrefab;
    [SerializeField] private CarController carController;
    [SerializeField] private float minSpawnTime = 14f;
    [SerializeField] private float maxSpawnTime = 22f;
    [SerializeField] private float spawnDistanceAhead = 55f;
    [SerializeField] private float rampGroundOffset = 0.06f;

    void Start()
    {
        StartCoroutine(SpawnRamps());
    }

    IEnumerator SpawnRamps()
    {
        yield return new WaitForSeconds(2f);

        while (carController == null)
        {
            carController = FindObjectOfType<CarController>();
            yield return new WaitForSeconds(0.25f);
        }

        SpawnRamp();
        yield return new WaitForSeconds(10f);

        while (true)
        {
            if (carController == null)
            {
                carController = FindObjectOfType<CarController>();
            }

            if (carController != null && !carController.HasCrashed)
            {
                SpawnRamp();
            }

            yield return new WaitForSeconds(Random.Range(minSpawnTime, maxSpawnTime));
        }
    }

    void SpawnRamp()
    {
        if (lanes == null || lanes.Length == 0 || jumpRampPrefab == null || carController == null)
        {
            return;
        }

        int laneIndex = Random.Range(0, lanes.Length);
        Vector3 spawnPos = lanes[laneIndex].position;
        spawnPos.z = carController.transform.position.z + spawnDistanceAhead;
        spawnPos = SnapToRoad(spawnPos);

        GameObject ramp = Instantiate(jumpRampPrefab, spawnPos, Quaternion.identity);
        JumpRamp rampScript = ramp.GetComponent<JumpRamp>();
        if (rampScript != null)
        {
            rampScript.Initialize(carController.transform);
        }
    }

    Vector3 SnapToRoad(Vector3 position)
    {
        if (Physics.Raycast(position + Vector3.up * 10f, Vector3.down, out RaycastHit hit, 25f, ~0, QueryTriggerInteraction.Ignore))
        {
            position.y = hit.point.y + rampGroundOffset;
        }
        else
        {
            position.y += rampGroundOffset;
        }

        return position;
    }

    public void SetCarController(CarController controller)
    {
        carController = controller;
    }
}
