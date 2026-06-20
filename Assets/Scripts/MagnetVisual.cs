using UnityEngine;

public class MagnetVisual : MonoBehaviour
{
    private static Material bodyMaterial;
    private static Material tipMaterial;

    [SerializeField] private float bodyScale = 0.55f;

    void Awake()
    {
        BuildMagnetVisual();
    }

    void BuildMagnetVisual()
    {
        if (transform.Find("MagnetBody") != null)
        {
            return;
        }

        Material body = GetBodyMaterial();
        Material tip = GetTipMaterial();

        CreateBar("MagnetBody", new Vector3(0f, 0.15f, -0.22f), new Vector3(0.18f, 0.42f, 0.18f), body);
        CreateBar("MagnetBodyRight", new Vector3(0f, 0.15f, 0.22f), new Vector3(0.18f, 0.42f, 0.18f), body);
        CreateBar("MagnetBridge", new Vector3(0f, 0.42f, 0f), new Vector3(0.2f, 0.14f, 0.52f), body);

        CreateBar("MagnetTipLeft", new Vector3(0f, -0.08f, -0.22f), new Vector3(0.22f, 0.12f, 0.22f), tip);
        CreateBar("MagnetTipRight", new Vector3(0f, -0.08f, 0.22f), new Vector3(0.22f, 0.12f, 0.22f), tip);

        GameObject glow = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        glow.name = "MagnetGlow";
        Destroy(glow.GetComponent<Collider>());
        glow.transform.SetParent(transform, false);
        glow.transform.localPosition = new Vector3(0f, 0.2f, 0f);
        glow.transform.localScale = Vector3.one * bodyScale * 1.6f;
        MeshRenderer glowRenderer = glow.GetComponent<MeshRenderer>();
        Material glowMaterial = new Material(Shader.Find("Sprites/Default"));
        glowMaterial.color = new Color(0.45f, 0.7f, 1f, 0.22f);
        glowRenderer.sharedMaterial = glowMaterial;
        glowRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        transform.localScale = Vector3.one * bodyScale;
    }

    void CreateBar(string objectName, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bar.name = objectName;
        Destroy(bar.GetComponent<Collider>());
        bar.transform.SetParent(transform, false);
        bar.transform.localPosition = localPosition;
        bar.transform.localScale = localScale;
        bar.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    static Material GetBodyMaterial()
    {
        if (bodyMaterial != null)
        {
            return bodyMaterial;
        }

        bodyMaterial = new Material(Shader.Find("Standard"));
        bodyMaterial.color = new Color(0.82f, 0.12f, 0.1f);
        bodyMaterial.SetFloat("_Metallic", 0.75f);
        bodyMaterial.SetFloat("_Glossiness", 0.85f);
        return bodyMaterial;
    }

    static Material GetTipMaterial()
    {
        if (tipMaterial != null)
        {
            return tipMaterial;
        }

        tipMaterial = new Material(Shader.Find("Standard"));
        tipMaterial.color = new Color(0.9f, 0.92f, 0.95f);
        tipMaterial.SetFloat("_Metallic", 0.95f);
        tipMaterial.SetFloat("_Glossiness", 0.9f);
        return tipMaterial;
    }
}
