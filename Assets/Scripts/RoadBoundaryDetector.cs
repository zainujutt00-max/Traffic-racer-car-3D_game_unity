using UnityEngine;

public class RoadBoundaryDetector : MonoBehaviour
{
    [SerializeField] private float leftRoadEdge = -7.5f;
    [SerializeField] private float rightRoadEdge = 7.5f;
    [SerializeField] private float hitCooldown = 1.2f;
    [SerializeField] private float pushBackForce = 8000f;

    private UiManager uiManager;
    private Rigidbody rb;
    private Followcar followCar;
    private float lastHitTime = -999f;

    public void Initialize(UiManager manager, CarController controller)
    {
        uiManager = manager;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (uiManager == null)
        {
            uiManager = FindObjectOfType<UiManager>();
        }

        if (followCar == null && Camera.main != null)
        {
            followCar = Camera.main.GetComponent<Followcar>();
        }
    }

    void FixedUpdate()
    {
        if (uiManager == null || rb == null || Time.time - lastHitTime < hitCooldown)
        {
            return;
        }

        float x = transform.position.x;
        Vector3 hitPosition = transform.position + Vector3.up;
        if (x < leftRoadEdge)
        {
            ProcessBorderHit(Vector3.right, hitPosition);
        }
        else if (x > rightRoadEdge)
        {
            ProcessBorderHit(Vector3.left, hitPosition);
        }
    }

    public void RegisterBorderHit(Collision collision)
    {
        if (collision == null || Time.time - lastHitTime < hitCooldown)
        {
            return;
        }

        Vector3 pushDirection = Vector3.zero;
        if (collision.contactCount > 0)
        {
            pushDirection = collision.GetContact(0).normal;
        }

        if (pushDirection.sqrMagnitude < 0.01f)
        {
            pushDirection = collision.transform.position.x < transform.position.x
                ? Vector3.right
                : Vector3.left;
        }

        Vector3 hitPosition = collision.contactCount > 0
            ? collision.GetContact(0).point
            : transform.position + Vector3.up;

        ProcessBorderHit(pushDirection, hitPosition);
    }

    public void RegisterBorderHit(Collider other)
    {
        if (other == null || Time.time - lastHitTime < hitCooldown)
        {
            return;
        }

        Vector3 pushDirection = other.transform.position.x < transform.position.x
            ? Vector3.right
            : Vector3.left;

        ProcessBorderHit(pushDirection, transform.position + Vector3.up);
    }

    public static bool IsBorderObject(GameObject target)
    {
        if (target == null)
        {
            return false;
        }

        if (target.CompareTag("RoadBorder"))
        {
            return true;
        }

        string objectName = target.name.ToLower();
        return objectName.Contains("railingcollider")
            || objectName.Contains("railing")
            || objectName.Contains("roadborder")
            || objectName.Contains("border");
    }

    void ProcessBorderHit(Vector3 pushDirection, Vector3 hitPosition)
    {
        if (uiManager == null || rb == null || Time.time - lastHitTime < hitCooldown)
        {
            return;
        }

        lastHitTime = Time.time;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBorderHit();
        }

        HitEffectSpawner.PlayBorderHit(hitPosition);

        if (followCar != null)
        {
            followCar.TriggerAccidentShake(0.35f, 0.2f);
        }

        Vector3 flatPush = new Vector3(pushDirection.x, 0f, pushDirection.z);
        if (flatPush.sqrMagnitude < 0.01f)
        {
            flatPush = transform.position.x < 0f ? Vector3.right : Vector3.left;
        }

        rb.AddForce(flatPush.normalized * pushBackForce, ForceMode.Impulse);

        bool hasLivesLeft = uiManager.LoseLife();
        if (!hasLivesLeft)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopEngine();
            }

            Time.timeScale = 0f;
            uiManager.gameOver();
        }
    }
}
