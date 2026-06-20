using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int coinValue = 1;
    [SerializeField] private float collectRadius = 1.8f;
    [SerializeField] private float magnetCollectDistance = 1.4f;

    private UiManager uiManager;
    private Transform playerTransform;
    private bool collected;
    private bool isMagnetPulled;
    private float magnetSpinSpeed = 360f;

    public bool CanBeMagnetized()
    {
        return !collected;
    }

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
            if (TryMagnetPull())
            {
                return;
            }

            Vector3 coinPos = transform.position;
            Vector3 playerPos = playerTransform.position;
            float horizontalDistance = Mathf.Abs(coinPos.x - playerPos.x);
            float forwardDistance = Mathf.Abs(coinPos.z - playerPos.z);

            if (horizontalDistance < collectRadius && forwardDistance < 3f)
            {
                CollectCoin();
                return;
            }
        }

        if (transform.position.z < playerTransform.position.z - 40f)
        {
            Destroy(gameObject);
        }
    }

    bool TryMagnetPull()
    {
        MagnetCollector magnet = MagnetCollector.ActiveInstance;
        if (magnet == null || !magnet.IsActive)
        {
            isMagnetPulled = false;
            return false;
        }

        Vector3 collectPoint = magnet.GetCollectPoint();
        float distance = Vector3.Distance(transform.position, collectPoint);
        if (distance > magnet.Radius)
        {
            isMagnetPulled = false;
            return false;
        }

        isMagnetPulled = true;
        float pullSpeed = magnet.GetPullSpeed(distance);
        Vector3 nextPosition = Vector3.MoveTowards(
            transform.position,
            collectPoint,
            pullSpeed * Time.deltaTime
        );
        transform.position = nextPosition;

        Vector3 pullDirection = (collectPoint - transform.position).normalized;
        if (pullDirection.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(pullDirection, Vector3.up),
                Time.deltaTime * 8f
            );
        }

        float spinBoost = 1f + (1f - Mathf.Clamp01(distance / magnet.Radius)) * 3f;
        transform.Rotate(Vector3.up, magnetSpinSpeed * spinBoost * Time.deltaTime, Space.World);

        if (distance <= magnetCollectDistance)
        {
            CollectCoin();
            return true;
        }

        return true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<CarController>() != null)
        {
            CollectCoin();
        }
    }

    void CollectCoin()
    {
        if (collected)
        {
            return;
        }

        collected = true;

        if (uiManager == null)
        {
            uiManager = FindObjectOfType<UiManager>();
        }

        if (uiManager != null)
        {
            uiManager.AddCoin(coinValue);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCoin();
        }

        HitEffectSpawner.PlayCoinCollect(transform.position);
        Destroy(gameObject);
    }
}
