using System.Collections;
using UnityEngine;

public class JumpRamp : MonoBehaviour
{
    [SerializeField] private float minSpeedMph = 10f;
    [SerializeField] private float upwardBoost = 7.5f;
    [SerializeField] private float forwardBoost = 3.5f;
    [SerializeField] private float airDuration = 0.9f;

    private Transform playerTransform;
    private bool triggered;

    public void Initialize(Transform player)
    {
        playerTransform = player;
    }

    void Update()
    {
        if (playerTransform == null)
        {
            return;
        }

        if (!triggered)
        {
            TryLaunchFromProximity();
        }

        if (transform.position.z < playerTransform.position.z - 45f)
        {
            Destroy(gameObject);
        }
    }

    void TryLaunchFromProximity()
    {
        CarController car = playerTransform.GetComponent<CarController>();
        if (car == null || car.HasCrashed || car.IsAirborne || car.CarSpeed() < minSpeedMph)
        {
            return;
        }

        Vector3 playerPos = playerTransform.position;
        Vector3 rampPos = transform.position;
        float forwardDistance = playerPos.z - rampPos.z;
        float horizontalDistance = Mathf.Abs(playerPos.x - rampPos.x);

        if (forwardDistance >= -1.5f && forwardDistance <= 4.5f && horizontalDistance <= 2.2f)
        {
            triggered = true;
            car.LaunchSmoothJump(upwardBoost, forwardBoost, airDuration);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (triggered)
        {
            return;
        }

        CarController car = other.GetComponentInParent<CarController>();
        if (car == null || car.HasCrashed || car.IsAirborne)
        {
            return;
        }

        if (car.CarSpeed() < minSpeedMph)
        {
            return;
        }

        triggered = true;
        car.LaunchSmoothJump(upwardBoost, forwardBoost, airDuration);
    }
}
