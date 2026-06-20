using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class MagnetCollector : MonoBehaviour
{
    public static MagnetCollector ActiveInstance { get; private set; }

    [SerializeField] private float magnetDuration = 15f;
    [SerializeField] private float magnetRadius = 24f;
    [SerializeField] private float basePullSpeed = 14f;
    [SerializeField] private float maxPullSpeed = 38f;
    [SerializeField] private int maxPullLines = 6;

    private float timeRemaining;
    private Transform auraRoot;
    private Renderer auraRenderer;
    private readonly List<LineRenderer> pullLines = new List<LineRenderer>();
    private Material auraMaterial;
    private Material lineMaterial;
    private float pulseTime;

    public bool IsActive => timeRemaining > 0f;
    public float Radius => magnetRadius;

    void OnEnable()
    {
        ActiveInstance = this;
        EnsureVisuals();
        SetAuraVisible(false);
    }

    void OnDisable()
    {
        if (ActiveInstance == this)
        {
            ActiveInstance = null;
        }
    }

    public Vector3 GetCollectPoint()
    {
        return transform.position + Vector3.up * 1.15f;
    }

    public float GetPullSpeed(float distance)
    {
        float strength = 1f - Mathf.Clamp01(distance / magnetRadius);
        return Mathf.Lerp(basePullSpeed, maxPullSpeed, strength * strength);
    }

    public void Activate(float duration = -1f)
    {
        timeRemaining = duration > 0f ? duration : magnetDuration;
        EnsureVisuals();
        SetAuraVisible(true);
        pulseTime = 0f;
    }

    void Update()
    {
        if (timeRemaining <= 0f)
        {
            SetAuraVisible(false);
            ClearPullLines();
            return;
        }

        timeRemaining -= Time.deltaTime;
        pulseTime += Time.deltaTime;
        UpdateAura();
        UpdatePullLines();
    }

    void EnsureVisuals()
    {
        if (auraRoot != null)
        {
            return;
        }

        auraMaterial = CreateAuraMaterial();
        lineMaterial = CreateLineMaterial();

        GameObject auraObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        auraObject.name = "MagnetAura";
        Destroy(auraObject.GetComponent<Collider>());
        auraRoot = auraObject.transform;
        auraRoot.SetParent(transform, false);
        auraRoot.localPosition = new Vector3(0f, 0.9f, 0f);
        auraRoot.localScale = Vector3.one * magnetRadius * 2.1f;
        auraRenderer = auraObject.GetComponent<MeshRenderer>();
        auraRenderer.sharedMaterial = auraMaterial;
        auraRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        auraRenderer.receiveShadows = false;

        for (int i = 0; i < maxPullLines; i++)
        {
            GameObject lineObject = new GameObject($"MagnetPullLine_{i}");
            lineObject.transform.SetParent(transform, false);
            LineRenderer line = lineObject.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.startWidth = 0.08f;
            line.endWidth = 0.02f;
            line.numCapVertices = 4;
            line.material = lineMaterial;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.enabled = false;
            pullLines.Add(line);
        }
    }

    void SetAuraVisible(bool visible)
    {
        if (auraRoot != null)
        {
            auraRoot.gameObject.SetActive(visible);
        }

        if (!visible)
        {
            ClearPullLines();
        }
    }

    void UpdateAura()
    {
        if (auraRoot == null)
        {
            return;
        }

        float pulse = 0.5f + Mathf.Sin(pulseTime * 8f) * 0.08f;
        auraRoot.localScale = Vector3.one * magnetRadius * 2.1f * pulse;

        if (auraMaterial != null)
        {
            Color color = new Color(0.35f, 0.55f, 1f, 0.14f + Mathf.Sin(pulseTime * 10f) * 0.04f);
            auraMaterial.color = color;
        }
    }

    void UpdatePullLines()
    {
        Coin[] coins = FindObjectsByType<Coin>(FindObjectsSortMode.None);
        List<Coin> nearbyCoins = new List<Coin>();

        Vector3 collectPoint = GetCollectPoint();
        for (int i = 0; i < coins.Length; i++)
        {
            Coin coin = coins[i];
            if (coin == null || !coin.CanBeMagnetized())
            {
                continue;
            }

            float distance = Vector3.Distance(coin.transform.position, collectPoint);
            if (distance <= magnetRadius)
            {
                nearbyCoins.Add(coin);
            }
        }

        nearbyCoins.Sort((a, b) =>
        {
            float distA = Vector3.Distance(a.transform.position, collectPoint);
            float distB = Vector3.Distance(b.transform.position, collectPoint);
            return distA.CompareTo(distB);
        });

        for (int i = 0; i < pullLines.Count; i++)
        {
            LineRenderer line = pullLines[i];
            if (i >= nearbyCoins.Count)
            {
                line.enabled = false;
                continue;
            }

            Vector3 coinPos = nearbyCoins[i].transform.position;
            line.enabled = true;
            line.SetPosition(0, collectPoint);
            line.SetPosition(1, coinPos);

            float distance = Vector3.Distance(collectPoint, coinPos);
            float strength = 1f - Mathf.Clamp01(distance / magnetRadius);
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0.5f, 0.75f, 1f), 0f),
                    new GradientColorKey(new Color(1f, 0.85f, 0.2f), 1f)
                },
                new[]
                {
                    new GradientAlphaKey(0.85f * strength, 0f),
                    new GradientAlphaKey(0.25f * strength, 1f)
                }
            );
            line.colorGradient = gradient;
            line.startWidth = 0.05f + strength * 0.08f;
            line.endWidth = 0.015f;
        }
    }

    void ClearPullLines()
    {
        for (int i = 0; i < pullLines.Count; i++)
        {
            if (pullLines[i] != null)
            {
                pullLines[i].enabled = false;
            }
        }
    }

    static Material CreateAuraMaterial()
    {
        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null)
        {
            shader = Shader.Find("Unlit/Transparent");
        }

        Material material = new Material(shader);
        material.color = new Color(0.35f, 0.55f, 1f, 0.16f);
        material.renderQueue = 2999;
        return material;
    }

    static Material CreateLineMaterial()
    {
        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null)
        {
            shader = Shader.Find("Unlit/Color");
        }

        Material material = new Material(shader);
        material.color = new Color(0.55f, 0.8f, 1f, 0.8f);
        return material;
    }
}
