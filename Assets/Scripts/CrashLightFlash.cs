using System.Collections;
using UnityEngine;

public class CrashLightFlash : MonoBehaviour
{
    [SerializeField] private float peakIntensity = 12f;
    [SerializeField] private float range = 18f;
    [SerializeField] private float fadeDuration = 0.7f;
    [SerializeField] private Color lightColor = new Color(1f, 0.55f, 0.15f);

    private Light flashLight;

    public static void Spawn(Vector3 position, Color color, float intensity, float lightRange, float duration)
    {
        GameObject flashObject = new GameObject("CrashLightFlash");
        flashObject.transform.position = position;

        CrashLightFlash flash = flashObject.AddComponent<CrashLightFlash>();
        flash.lightColor = color;
        flash.peakIntensity = intensity;
        flash.range = lightRange;
        flash.fadeDuration = duration;
        flash.Initialize();
    }

    void Initialize()
    {
        flashLight = gameObject.AddComponent<Light>();
        flashLight.type = LightType.Point;
        flashLight.color = lightColor;
        flashLight.intensity = peakIntensity;
        flashLight.range = range;
        flashLight.shadows = LightShadows.None;

        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / fadeDuration;
            flashLight.intensity = Mathf.Lerp(peakIntensity, 0f, t * t);
            yield return null;
        }

        Destroy(gameObject);
    }
}
