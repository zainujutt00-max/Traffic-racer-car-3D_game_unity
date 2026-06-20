using UnityEngine;

[DisallowMultipleComponent]
public class RoadScratchTrail : MonoBehaviour
{
    [SerializeField] private float minSpeedMph = 6f;
    [SerializeField] private float groundOffset = 0.03f;
    [SerializeField] private float markLifetime = 8f;
    [SerializeField] private float markWidth = 0.1f;
    [SerializeField] private float raycastHeight = 1.5f;
    [SerializeField] private float raycastDistance = 3f;

    private CarController carController;
    private WheelCollider leftRearWheel;
    private WheelCollider rightRearWheel;
    private TrailEmitter leftEmitter;
    private TrailEmitter rightEmitter;
    private Material scratchMaterial;

    public void Initialize(
        CarController controller,
        WheelCollider leftWheel,
        WheelCollider rightWheel)
    {
        carController = controller;
        leftRearWheel = leftWheel;
        rightRearWheel = rightWheel;
        EnsureEmitters();
    }

    void Start()
    {
        if (carController == null)
        {
            carController = GetComponent<CarController>();
        }

        if (leftEmitter == null || rightEmitter == null)
        {
            EnsureEmitters();
        }
    }

    void FixedUpdate()
    {
        if (carController == null || leftRearWheel == null || rightRearWheel == null)
        {
            return;
        }

        bool shouldEmit = carController.IsApplyingBrake()
            && carController.CarSpeed() >= minSpeedMph
            && !carController.HasCrashed;

        UpdateEmitter(leftEmitter, leftRearWheel, shouldEmit);
        UpdateEmitter(rightEmitter, rightRearWheel, shouldEmit);
    }

    void EnsureEmitters()
    {
        scratchMaterial ??= CreateScratchMaterial();

        if (leftEmitter == null)
        {
            leftEmitter = CreateEmitter("RoadScratch_Left");
        }

        if (rightEmitter == null)
        {
            rightEmitter = CreateEmitter("RoadScratch_Right");
        }
    }

    TrailEmitter CreateEmitter(string objectName)
    {
        GameObject emitterObject = new GameObject(objectName);
        emitterObject.transform.SetParent(transform, false);

        TrailRenderer trail = emitterObject.AddComponent<TrailRenderer>();
        trail.material = scratchMaterial;
        trail.time = markLifetime;
        trail.startWidth = markWidth;
        trail.endWidth = markWidth * 0.8f;
        trail.minVertexDistance = 0.12f;
        trail.numCapVertices = 4;
        trail.numCornerVertices = 4;
        trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        trail.receiveShadows = false;
        trail.autodestruct = false;
        trail.emitting = false;
        trail.alignment = LineAlignment.TransformZ;

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(new Color(0.02f, 0.02f, 0.02f), 0f),
                new GradientColorKey(new Color(0.01f, 0.01f, 0.01f), 1f)
            },
            new[]
            {
                new GradientAlphaKey(0.95f, 0f),
                new GradientAlphaKey(0.7f, 0.55f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        trail.colorGradient = gradient;

        return new TrailEmitter
        {
            Transform = emitterObject.transform,
            Trail = trail
        };
    }

    void UpdateEmitter(TrailEmitter emitter, WheelCollider wheel, bool shouldEmit)
    {
        if (emitter == null || wheel == null)
        {
            return;
        }

        Vector3 wheelPosition;
        Quaternion wheelRotation;
        wheel.GetWorldPose(out wheelPosition, out wheelRotation);

        Vector3 rayOrigin = wheelPosition + Vector3.up * raycastHeight;
        if (TryGetRoadHit(rayOrigin, out RaycastHit hit))
        {
            emitter.Transform.position = hit.point + hit.normal * groundOffset;
            emitter.Transform.rotation = Quaternion.LookRotation(transform.forward, hit.normal);
        }
        else
        {
            emitter.Transform.position = wheelPosition + Vector3.down * 0.35f;
            emitter.Transform.rotation = Quaternion.LookRotation(transform.forward, Vector3.up);
        }

        emitter.Trail.emitting = shouldEmit;
    }

    bool TryGetRoadHit(Vector3 rayOrigin, out RaycastHit hit)
    {
        RaycastHit[] hits = Physics.RaycastAll(
            rayOrigin,
            Vector3.down,
            raycastDistance,
            ~0,
            QueryTriggerInteraction.Ignore
        );

        float closestDistance = float.MaxValue;
        hit = default;

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].collider == null || hits[i].collider.isTrigger)
            {
                continue;
            }

            if (hits[i].distance < closestDistance)
            {
                closestDistance = hits[i].distance;
                hit = hits[i];
            }
        }

        return closestDistance < float.MaxValue;
    }

    static Material CreateScratchMaterial()
    {
        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null)
        {
            shader = Shader.Find("Unlit/Transparent");
        }
        if (shader == null)
        {
            shader = Shader.Find("Legacy Shaders/Particles/Alpha Blended");
        }

        Material material = new Material(shader);
        material.color = new Color(0.015f, 0.015f, 0.015f, 0.95f);
        material.renderQueue = 3000;
        return material;
    }

    class TrailEmitter
    {
        public Transform Transform;
        public TrailRenderer Trail;
    }
}
