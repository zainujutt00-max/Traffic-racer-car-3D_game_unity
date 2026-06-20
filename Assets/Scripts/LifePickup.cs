using UnityEngine;

public class LifePickup : MonoBehaviour
{
    [SerializeField] private int lifeValue = 1;
    [SerializeField] private float collectRadius = 2f;

    private UiManager uiManager;
    private Transform playerTransform;
    private bool collected;

    public void Initialize(UiManager manager, Transform player)
    {
        uiManager = manager;
        playerTransform = player;
    }

    void Update()
    {
        if (playerTransform == null)
        {
            return;
        }

        if (!collected)
        {
            Vector3 pickupPos = transform.position;
            Vector3 playerPos = playerTransform.position;
            float horizontalDistance = Mathf.Abs(pickupPos.x - playerPos.x);
            float forwardDistance = Mathf.Abs(pickupPos.z - playerPos.z);

            if (horizontalDistance < collectRadius && forwardDistance < 3.5f)
            {
                CollectLife();
                return;
            }
        }

        if (transform.position.z < playerTransform.position.z - 40f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<CarController>() != null)
        {
            CollectLife();
        }
    }

    void CollectLife()
    {
        if (collected)
        {
            return;
        }

        if (uiManager == null)
        {
            uiManager = FindObjectOfType<UiManager>();
        }

        if (uiManager == null || !uiManager.AddLife(lifeValue))
        {
            return;
        }

        collected = true;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayLifePickup();
        }

        HitEffectSpawner.PlayLifeCollect(transform.position);
        Destroy(gameObject);
    }
}
