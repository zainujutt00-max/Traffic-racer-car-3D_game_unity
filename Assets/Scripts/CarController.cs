using System.Collections;
using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    [SerializeField] private WheelCollider Frontleftwheelcollider; 
    [SerializeField] private WheelCollider FrontRightWheelCollider; 
    [SerializeField] private WheelCollider backleftwheelCollider; 
    [SerializeField] private WheelCollider backRightwheelCollider; 

    [Header("Wheel Transforms")]
    [SerializeField] private Transform FrontleftwheelTransform; 
    [SerializeField] private Transform FrontRightWheelTransform;  
    [SerializeField] private Transform backleftwheelTransform; 
    [SerializeField] private Transform backRightwheelTransform; 

    [Header("Car Settings")]
    [SerializeField] private Transform carCenterOfMassTransform;
    [SerializeField] private float motorForce = 120f;
    [SerializeField] private float accelerationRate = 2.5f;
    [SerializeField] private float steeringAngle = 30f;
    [SerializeField] private float brakeForce = 3000f;

    [Header("Accident Settings")]
    [SerializeField] private float impactForce = 12000f;
    [SerializeField] private float impactUpForce = 2500f;
    [SerializeField] private float impactTorque = 8000f;
    [SerializeField] private float slowMotionScale = 0.35f;
    [SerializeField] private float slowMotionDuration = 0.8f;

    [SerializeField] private UiManager uIManager;
    [SerializeField] private Followcar followCar;

    private Rigidbody rb;
    private float verticalInput;
    private float horizontalInput;
    private float smoothedThrottle;
    private bool hasCrashed;
    private bool isBraking;
    private bool isAirborne;
    private float defaultFixedDeltaTime;
    private Coroutine jumpRoutine;

    public bool HasCrashed => hasCrashed;
    public bool IsAirborne => isAirborne;

    public bool IsApplyingBrake()
    {
        return isBraking;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        defaultFixedDeltaTime = Time.fixedDeltaTime;

        if (carCenterOfMassTransform != null)
        {
            rb.centerOfMass = carCenterOfMassTransform.localPosition;
        }

        if (followCar == null)
        {
            followCar = Camera.main != null ? Camera.main.GetComponent<Followcar>() : null;
        }

        RoadBoundaryDetector boundaryDetector = GetComponent<RoadBoundaryDetector>();
        if (boundaryDetector == null)
        {
            boundaryDetector = gameObject.AddComponent<RoadBoundaryDetector>();
        }
        boundaryDetector.Initialize(uIManager, this);
        EnsureRoadScratchTrail();
        EnsureMagnetCollector();
    }

    void EnsureMagnetCollector()
    {
        if (GetComponent<MagnetCollector>() == null)
        {
            gameObject.AddComponent<MagnetCollector>();
        }
    }

    void EnsureRoadScratchTrail()
    {
        RoadScratchTrail scratchTrail = GetComponent<RoadScratchTrail>();
        if (scratchTrail == null)
        {
            scratchTrail = gameObject.AddComponent<RoadScratchTrail>();
        }

        scratchTrail.Initialize(this, backleftwheelCollider, backRightwheelCollider);
    }

    public void SetUiManager(UiManager manager)
    {
        uIManager = manager;

        RoadBoundaryDetector boundaryDetector = GetComponent<RoadBoundaryDetector>();
        if (boundaryDetector != null)
        {
            boundaryDetector.Initialize(uIManager, this);
        }
    }

    void FixedUpdate()
    {
        if (hasCrashed)
        {
            updateWheels();
            return;
        }

        GetInput();
        MotorForce();
        steering();
        ApplyBrakes();
        updateWheels();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.UpdateEngine(CarSpeed());
        }
    } 

    void GetInput()
    {
        verticalInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");
    }

    void ApplyBrakes()
    {
        isBraking = Input.GetKey(KeyCode.Space);

        if (isBraking)
        {
            FrontRightWheelCollider.brakeTorque = brakeForce;
            Frontleftwheelcollider.brakeTorque = brakeForce;
            backRightwheelCollider.brakeTorque = brakeForce;
            backleftwheelCollider.brakeTorque = brakeForce;
            rb.linearDamping = 1f;
        }
        else 
        {
            FrontRightWheelCollider.brakeTorque = 0f;
            Frontleftwheelcollider.brakeTorque = 0f;
            backRightwheelCollider.brakeTorque = 0f;
            backleftwheelCollider.brakeTorque = 0f;
            rb.linearDamping = 0f;
        }
    }

    void MotorForce() 
    {
        float targetThrottle = Mathf.Max(0f, verticalInput);
        smoothedThrottle = Mathf.MoveTowards(
            smoothedThrottle,
            targetThrottle,
            accelerationRate * Time.fixedDeltaTime
        );

        float torque = motorForce * smoothedThrottle;
        if (verticalInput < 0f)
        {
            torque = motorForce * verticalInput;
        }

        FrontRightWheelCollider.motorTorque = torque;
        Frontleftwheelcollider.motorTorque = torque;
        backRightwheelCollider.motorTorque = torque;
        backleftwheelCollider.motorTorque = torque;
    }

    void steering()
    {
        float targetAngle = steeringAngle * horizontalInput;

        FrontRightWheelCollider.steerAngle = targetAngle;
        Frontleftwheelcollider.steerAngle = targetAngle;
    }

    void updateWheels()
    {
        RotateWheel(Frontleftwheelcollider, FrontleftwheelTransform);
        RotateWheel(FrontRightWheelCollider, FrontRightWheelTransform);
        RotateWheel(backleftwheelCollider, backleftwheelTransform);
        RotateWheel(backRightwheelCollider, backRightwheelTransform);
    }

    void RotateWheel(WheelCollider wheelCollider, Transform transformWheel)
    {
        Vector3 pos; 
        Quaternion rot; 
        wheelCollider.GetWorldPose(out pos, out rot);
        transformWheel.position = pos;
        transformWheel.rotation = rot;
    }

    public float CarSpeed()
    {
        if (rb != null)
        {
            return rb.linearVelocity.magnitude * 2.23693629f;
        }
        return 0f;
    }

    public void LaunchSmoothJump(float upwardBoost, float forwardBoost, float airDuration)
    {
        if (hasCrashed || isAirborne || rb == null)
        {
            return;
        }

        if (jumpRoutine != null)
        {
            StopCoroutine(jumpRoutine);
        }

        jumpRoutine = StartCoroutine(SmoothJumpRoutine(upwardBoost, forwardBoost, airDuration));
    }

    IEnumerator SmoothJumpRoutine(float upwardBoost, float forwardBoost, float airDuration)
    {
        isAirborne = true;

        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        float speedFactor = Mathf.Clamp(horizontalVelocity.magnitude / 14f, 0.75f, 1.35f);
        float targetUpVelocity = upwardBoost * speedFactor;
        float targetForwardVelocity = forwardBoost * speedFactor;

        Vector3 launchVelocity = horizontalVelocity + transform.forward * targetForwardVelocity;
        launchVelocity.y = Mathf.Max(rb.linearVelocity.y, targetUpVelocity * 0.35f);
        rb.linearVelocity = launchVelocity;
        rb.angularVelocity *= 0.35f;

        float boostTime = 0.22f;
        float elapsed = 0f;
        while (elapsed < boostTime && !hasCrashed)
        {
            float curve = 1f - Mathf.Pow(elapsed / boostTime, 2f);
            rb.AddForce(
                Vector3.up * targetUpVelocity * 1.8f * curve
                + transform.forward * targetForwardVelocity * 0.8f * curve,
                ForceMode.Acceleration
            );
            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        elapsed = 0f;
        while (elapsed < airDuration && !hasCrashed)
        {
            if (rb.linearVelocity.y < -1f)
            {
                break;
            }

            float hangCurve = 1f - (elapsed / airDuration);
            rb.AddForce(Vector3.up * targetUpVelocity * 0.45f * hangCurve, ForceMode.Acceleration);
            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        while (!hasCrashed && rb.linearVelocity.y > 0.35f)
        {
            yield return new WaitForFixedUpdate();
        }

        isAirborne = false;
        jumpRoutine = null;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (hasCrashed)
        {
            return;
        }

        if (RoadBoundaryDetector.IsBorderObject(collision.gameObject))
        {
            RoadBoundaryDetector boundaryDetector = GetComponent<RoadBoundaryDetector>();
            if (boundaryDetector != null)
            {
                boundaryDetector.RegisterBorderHit(collision);
            }
            return;
        }

        if (!collision.gameObject.CompareTag("TrafficVehicle"))
        {
            return;
        }

        StartCoroutine(HandleAccident(collision));
    }

    IEnumerator HandleAccident(Collision collision)
    {
        hasCrashed = true;

        FrontRightWheelCollider.motorTorque = 0f;
        Frontleftwheelcollider.motorTorque = 0f;
        backRightwheelCollider.motorTorque = 0f;
        backleftwheelCollider.motorTorque = 0f;
        FrontRightWheelCollider.brakeTorque = brakeForce;
        Frontleftwheelcollider.brakeTorque = brakeForce;
        backRightwheelCollider.brakeTorque = brakeForce;
        backleftwheelCollider.brakeTorque = brakeForce;

        Vector3 impactDirection = -transform.forward;
        Vector3 impactPoint = transform.position + Vector3.up;
        if (collision.contactCount > 0)
        {
            ContactPoint contact = collision.GetContact(0);
            impactDirection = -contact.normal;
            impactPoint = contact.point;
        }

        HitEffectSpawner.PlayCrashHit(impactPoint);

        float speedFactor = Mathf.Clamp(rb.linearVelocity.magnitude / 20f, 0.5f, 2f);
        rb.AddForce(impactDirection * impactForce * speedFactor + Vector3.up * impactUpForce, ForceMode.Impulse);
        rb.AddTorque(
            new Vector3(
                Random.Range(-impactTorque, impactTorque),
                Random.Range(-impactTorque * 0.5f, impactTorque * 0.5f),
                Random.Range(-impactTorque, impactTorque)
            ) * speedFactor,
            ForceMode.Impulse
        );

        Rigidbody otherRb = collision.rigidbody;
        if (otherRb != null)
        {
            otherRb.AddForce(-impactDirection * impactForce * 0.35f, ForceMode.Impulse);
        }

        if (followCar != null)
        {
            followCar.TriggerAccidentShake(0.9f, 0.45f);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCrash();
        }

        Time.timeScale = slowMotionScale;
        Time.fixedDeltaTime = defaultFixedDeltaTime * slowMotionScale;

        yield return new WaitForSecondsRealtime(slowMotionDuration);

        Time.timeScale = 0f;

        if (uIManager != null)
        {
            uIManager.gameOver();
        }
    }
}
