using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CoinVisual : MonoBehaviour
{
    private static Material edgeMaterial;
    private static Material faceMaterial;
    private static Material rimMaterial;
    private static Texture2D faceTexture;

    [SerializeField] private float coinRadius = 0.38f;
    [SerializeField] private float coinThickness = 0.11f;
    [SerializeField] private float glowIntensity = 2.2f;

    void Awake()
    {
        BuildCoinVisual();
    }

    void BuildCoinVisual()
    {
        // Cylinder default is flat on the ground; rotate so the coin stands vertical like a wheel.
        transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        transform.localScale = new Vector3(coinRadius * 2f, coinThickness, coinRadius * 2f);

        MeshRenderer bodyRenderer = GetComponent<MeshRenderer>();
        if (bodyRenderer != null)
        {
            bodyRenderer.sharedMaterial = GetEdgeMaterial();
        }

        CreateRim("CoinRim");
        CreateFace("CoinFaceTop", 1.03f);
        CreateFace("CoinFaceBottom", -1.03f);
        CreateGlow();
    }

    void CreateRim(string rimName)
    {
        if (transform.Find(rimName) != null)
        {
            return;
        }

        GameObject rim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        rim.name = rimName;
        Destroy(rim.GetComponent<Collider>());
        rim.transform.SetParent(transform, false);
        rim.transform.localPosition = Vector3.zero;
        rim.transform.localRotation = Quaternion.identity;
        rim.transform.localScale = new Vector3(1.04f, 0.92f, 1.04f);
        rim.GetComponent<MeshRenderer>().sharedMaterial = GetRimMaterial();
    }

    void CreateFace(string faceName, float yOffset)
    {
        if (transform.Find(faceName) != null)
        {
            return;
        }

        GameObject face = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        face.name = faceName;
        Destroy(face.GetComponent<Collider>());
        face.transform.SetParent(transform, false);
        face.transform.localPosition = new Vector3(0f, yOffset, 0f);
        face.transform.localRotation = Quaternion.identity;
        face.transform.localScale = new Vector3(0.9f, 0.06f, 0.9f);
        face.GetComponent<MeshRenderer>().sharedMaterial = GetFaceMaterial();
    }

    void CreateGlow()
    {
        if (transform.Find("CoinGlow") != null)
        {
            return;
        }

        GameObject glowObject = new GameObject("CoinGlow");
        glowObject.transform.SetParent(transform, false);
        glowObject.transform.localPosition = Vector3.zero;

        Light glow = glowObject.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = new Color(1f, 0.88f, 0.35f);
        glow.intensity = glowIntensity;
        glow.range = 4.5f;
        glow.shadows = LightShadows.None;
    }

    static Material GetEdgeMaterial()
    {
        if (edgeMaterial != null)
        {
            return edgeMaterial;
        }

        edgeMaterial = new Material(Shader.Find("Standard"));
        edgeMaterial.name = "CoinEdgeRuntime";
        edgeMaterial.color = new Color(0.7f, 0.48f, 0.03f, 1f);
        edgeMaterial.SetFloat("_Metallic", 1f);
        edgeMaterial.SetFloat("_Glossiness", 0.92f);
        edgeMaterial.EnableKeyword("_EMISSION");
        edgeMaterial.SetColor("_EmissionColor", new Color(0.55f, 0.38f, 0.02f) * 0.25f);
        return edgeMaterial;
    }

    static Material GetRimMaterial()
    {
        if (rimMaterial != null)
        {
            return rimMaterial;
        }

        rimMaterial = new Material(Shader.Find("Standard"));
        rimMaterial.name = "CoinRimRuntime";
        rimMaterial.color = new Color(0.58f, 0.38f, 0.01f, 1f);
        rimMaterial.SetFloat("_Metallic", 1f);
        rimMaterial.SetFloat("_Glossiness", 0.95f);
        return rimMaterial;
    }

    static Material GetFaceMaterial()
    {
        if (faceMaterial != null)
        {
            return faceMaterial;
        }

        faceMaterial = new Material(Shader.Find("Standard"));
        faceMaterial.name = "CoinFaceRuntime";
        faceMaterial.mainTexture = GetFaceTexture();
        faceMaterial.color = Color.white;
        faceMaterial.SetFloat("_Metallic", 0.9f);
        faceMaterial.SetFloat("_Glossiness", 0.96f);
        faceMaterial.EnableKeyword("_EMISSION");
        faceMaterial.SetColor("_EmissionColor", new Color(0.75f, 0.58f, 0.08f) * 0.45f);
        return faceMaterial;
    }

    static Texture2D GetFaceTexture()
    {
        if (faceTexture != null)
        {
            return faceTexture;
        }

        const int size = 512;
        faceTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        faceTexture.wrapMode = TextureWrapMode.Clamp;
        faceTexture.filterMode = FilterMode.Bilinear;
        Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
        float outerRadius = size * 0.49f;
        float rimInner = size * 0.43f;
        float faceInner = size * 0.37f;
        float starInner = size * 0.2f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                Color pixel;

                if (distance > outerRadius)
                {
                    pixel = Color.clear;
                }
                else if (distance > rimInner)
                {
                    pixel = new Color(0.62f, 0.42f, 0.02f, 1f);
                }
                else if (distance > faceInner)
                {
                    pixel = new Color(0.92f, 0.72f, 0.08f, 1f);
                }
                else
                {
                    pixel = new Color(1f, 0.9f, 0.28f, 1f);
                }

                if (distance < starInner && IsStarPixel(x, y, center, starInner))
                {
                    pixel = new Color(0.58f, 0.38f, 0.01f, 1f);
                }

                faceTexture.SetPixel(x, y, pixel);
            }
        }

        faceTexture.Apply();
        return faceTexture;
    }

    static bool IsStarPixel(int x, int y, Vector2 center, float radius)
    {
        float nx = (x - center.x) / radius;
        float ny = (y - center.y) / radius;
        float angle = Mathf.Atan2(ny, nx);
        float dist = Mathf.Sqrt(nx * nx + ny * ny);
        float starRadius = 0.45f + 0.28f * Mathf.Cos(5f * angle);
        return dist < starRadius;
    }
}
