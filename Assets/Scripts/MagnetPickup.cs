using UnityEngine;

public class MagnetPickup : MonoBehaviour
{
    [SerializeField] private float magnetDuration = 15f;
    [SerializeField] private float collectRadius = 2f;

    private Transform playerTransform;
    private bool collected;

    public void Initialize(Transform player)
    {
        playerTransform = player;
    }

    void Update()
    {
        if (collected || playerTransform == null)
        {
            return;
        }

        float distance = Vector3.Distance(transform.position, playerTransform.position);
        if (distance < collectRadius)
        {
            CollectMagnet(playerTransform);
        }

        if (transform.position.z < playerTransform.position.z - 40f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        CarController car = other.GetComponentInParent<CarController>();
        if (car != null)
        {
            CollectMagnet(car.transform);
        }
    }

    void CollectMagnet(Transform player)
    {
        if (collected)
        {
            return;
        }

        collected = true;
        playerTransform = player;

        MagnetCollector collector = player.GetComponent<MagnetCollector>();
        if (collector == null)
        {
            collector = player.gameObject.AddComponent<MagnetCollector>();
        }

        collector.Activate(magnetDuration);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMagnetPickup();
        }

        HitEffectSpawner.PlayCoinCollect(transform.position);
        Destroy(gameObject);
    }
}
