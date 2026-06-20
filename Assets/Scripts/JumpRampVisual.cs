using UnityEngine;

public class JumpRampVisual : MonoBehaviour
{
    private static Material stripeDarkMaterial;
    private static Material stripeBrightMaterial;
    private static Material rampSideMaterial;

    [SerializeField] private float rampWidth = 3.6f;
    [SerializeField] private float rampLength = 5.2f;
    [SerializeField] private float rampHeight = 0.65f;

    void Awake()
    {
        BuildRampVisual();
    }

    void BuildRampVisual()
    {
        if (transform.Find("RampBase") != null)
        {
            return;
        }

        Material dark = GetStripeDarkMaterial();
        Material bright = GetStripeBrightMaterial();
        Material side = GetRampSideMaterial();

        CreatePart(
            "RampBase",
            new Vector3(0f, 0.03f, 0f),
            new Vector3(rampWidth, 0.06f, rampLength),
            side
        );

        GameObject rampTop = CreatePart(
            "RampTop",
            new Vector3(0f, rampHeight * 0.45f, -rampLength * 0.08f),
            new Vector3(rampWidth * 0.92f, 0.12f, rampLength * 0.82f),
            side
        );
        rampTop.transform.localRotation = Quaternion.Euler(-18f, 0f, 0f);

        for (int i = 0; i < 5; i++)
        {
            bool brightStripe = i % 2 == 0;
            float z = -rampLength * 0.32f + i * (rampLength * 0.16f);
            CreatePart(
                $"RampStripe_{i}",
                new Vector3(0f, rampHeight * 0.52f, z),
                new Vector3(rampWidth * 0.78f, 0.05f, rampLength * 0.11f),
                brightStripe ? bright : dark
            ).transform.localRotation = Quaternion.Euler(-18f, 0f, 0f);
        }

        CreatePart(
            "RampGlow",
            new Vector3(0f, 0.18f, rampLength * 0.18f),
            new Vector3(rampWidth * 0.7f, 0.04f, rampLength * 0.55f),
            bright
        );
    }

    GameObject CreatePart(string objectName, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = objectName;
        Destroy(part.GetComponent<Collider>());
        part.transform.SetParent(transform, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        part.GetComponent<MeshRenderer>().sharedMaterial = material;
        return part;
    }

    static Material GetStripeDarkMaterial()
    {
        if (stripeDarkMaterial != null)
        {
            return stripeDarkMaterial;
        }

        stripeDarkMaterial = new Material(Shader.Find("Standard"));
        stripeDarkMaterial.color = new Color(0.08f, 0.08f, 0.08f);
        stripeDarkMaterial.SetFloat("_Metallic", 0.2f);
        stripeDarkMaterial.SetFloat("_Glossiness", 0.35f);
        return stripeDarkMaterial;
    }

    static Material GetStripeBrightMaterial()
    {
        if (stripeBrightMaterial != null)
        {
            return stripeBrightMaterial;
        }

        stripeBrightMaterial = new Material(Shader.Find("Standard"));
        stripeBrightMaterial.color = new Color(1f, 0.82f, 0.1f);
        stripeBrightMaterial.SetFloat("_Metallic", 0.15f);
        stripeBrightMaterial.SetFloat("_Glossiness", 0.7f);
        stripeBrightMaterial.EnableKeyword("_EMISSION");
        stripeBrightMaterial.SetColor("_EmissionColor", new Color(0.45f, 0.32f, 0.02f));
        return stripeBrightMaterial;
    }

    static Material GetRampSideMaterial()
    {
        if (rampSideMaterial != null)
        {
            return rampSideMaterial;
        }

        rampSideMaterial = new Material(Shader.Find("Standard"));
        rampSideMaterial.color = new Color(0.45f, 0.45f, 0.48f);
        rampSideMaterial.SetFloat("_Metallic", 0.35f);
        rampSideMaterial.SetFloat("_Glossiness", 0.55f);
        return rampSideMaterial;
    }
}
