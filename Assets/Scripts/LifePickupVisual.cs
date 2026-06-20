using UnityEngine;

public class LifePickupVisual : MonoBehaviour
{
    private static Material heartMaterial;
    private static Material glowMaterial;

    [SerializeField] private float heartScale = 0.42f;

    void Awake()
    {
        BuildHeartVisual();
    }

    void BuildHeartVisual()
    {
        if (transform.Find("HeartLeft") != null)
        {
            return;
        }

        Material heart = GetHeartMaterial();
        Material glow = GetGlowMaterial();

        CreateSphere("HeartLeft", new Vector3(-0.18f, 0.18f, 0f), new Vector3(0.42f, 0.42f, 0.28f), heart);
        CreateSphere("HeartRight", new Vector3(0.18f, 0.18f, 0f), new Vector3(0.42f, 0.42f, 0.28f), heart);

        GameObject bottom = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bottom.name = "HeartBottom";
        Destroy(bottom.GetComponent<Collider>());
        bottom.transform.SetParent(transform, false);
        bottom.transform.localPosition = new Vector3(0f, -0.02f, 0f);
        bottom.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
        bottom.transform.localScale = new Vector3(0.34f, 0.34f, 0.22f);
        bottom.GetComponent<MeshRenderer>().sharedMaterial = heart;

        GameObject glowObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        glowObject.name = "HeartGlow";
        Destroy(glowObject.GetComponent<Collider>());
        glowObject.transform.SetParent(transform, false);
        glowObject.transform.localPosition = new Vector3(0f, 0.08f, 0f);
        glowObject.transform.localScale = Vector3.one * 1.35f;
        glowObject.GetComponent<MeshRenderer>().sharedMaterial = glow;

        transform.localScale = Vector3.one * heartScale;
    }

    void CreateSphere(string objectName, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.name = objectName;
        Destroy(sphere.GetComponent<Collider>());
        sphere.transform.SetParent(transform, false);
        sphere.transform.localPosition = localPosition;
        sphere.transform.localScale = localScale;
        sphere.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    static Material GetHeartMaterial()
    {
        if (heartMaterial != null)
        {
            return heartMaterial;
        }

        heartMaterial = new Material(Shader.Find("Standard"));
        heartMaterial.color = new Color(0.95f, 0.15f, 0.22f);
        heartMaterial.SetFloat("_Metallic", 0.25f);
        heartMaterial.SetFloat("_Glossiness", 0.8f);
        heartMaterial.EnableKeyword("_EMISSION");
        heartMaterial.SetColor("_EmissionColor", new Color(0.35f, 0.03f, 0.05f));
        return heartMaterial;
    }

    static Material GetGlowMaterial()
    {
        if (glowMaterial != null)
        {
            return glowMaterial;
        }

        glowMaterial = new Material(Shader.Find("Sprites/Default"));
        glowMaterial.color = new Color(1f, 0.25f, 0.35f, 0.22f);
        return glowMaterial;
    }
}
