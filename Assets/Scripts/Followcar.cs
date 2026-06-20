using UnityEngine;

public class Followcar : MonoBehaviour
{
    public Transform carTransform;
    public Transform cameraPointtransforn;
    private Vector3 velocity = Vector3.zero;

    private float shakeDuration;
    private float shakeIntensity;

    public void SetTarget(Transform car, Transform cameraPoint)
    {
        carTransform = car;
        cameraPointtransforn = cameraPoint;
    }

    public void TriggerAccidentShake(float duration, float intensity)
    {
        shakeDuration = duration;
        shakeIntensity = intensity;
    }

    void FixedUpdate()
    {
        if (carTransform == null || cameraPointtransforn == null)
        {
            return;
        }

        transform.LookAt(carTransform);
        transform.position = Vector3.SmoothDamp(
            transform.position,
            cameraPointtransforn.position,
            ref velocity,
            5f * Time.deltaTime
        );

        if (shakeDuration > 0f)
        {
            shakeDuration -= Time.unscaledDeltaTime;
            transform.position += new Vector3(
                Random.Range(-shakeIntensity, shakeIntensity),
                Random.Range(-shakeIntensity, shakeIntensity),
                Random.Range(-shakeIntensity * 0.5f, shakeIntensity * 0.5f)
            );
        }
    }
}
