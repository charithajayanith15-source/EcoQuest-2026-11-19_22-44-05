using UnityEngine;

/// <summary>Builds a row of street lights along both sides of a road.</summary>
public class RoadStreetLights : MonoBehaviour
{
    public int lightsPerSide = 4;
    public float sideOffset = 1.1f;
    public float endOffset = 8f;
    public float poleHeight = 4.5f;

    static readonly Color PoleColor = new Color(0.12f, 0.19f, 0.17f);
    static readonly Color LampColor = new Color(1f, 0.69f, 0.32f);

    void Start()
    {
        var roadCollider = GetComponent<BoxCollider>();
        if (roadCollider == null || lightsPerSide < 1)
            return;

        Vector3 roadScale = transform.lossyScale;
        float roadLength = roadCollider.size.z * Mathf.Abs(roadScale.z);
        float sideDistanceLocal = roadCollider.center.x + roadCollider.size.x * 0.5f
            + sideOffset / Mathf.Abs(roadScale.x);
        float roadTop = roadCollider.center.y + roadCollider.size.y * 0.5f;
        if (roadLength <= endOffset * 2f || roadScale.z == 0f)
            return;

        Shader surfaceShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Shader glowShader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
        if (surfaceShader == null || glowShader == null)
            return;

        var poleMaterial = new Material(surfaceShader) { color = PoleColor };
        var glowMaterial = new Material(glowShader) { color = LampColor };
        glowMaterial.EnableKeyword("_EMISSION");
        glowMaterial.SetColor("_EmissionColor", LampColor * 2f);

        var lightsRoot = new GameObject("Roadside Street Lights").transform;
        for (int i = 0; i < lightsPerSide; i++)
        {
            float fraction = lightsPerSide == 1 ? 0.5f : (float)i / (lightsPerSide - 1);
            float worldZ = -roadLength * 0.5f + endOffset + fraction * (roadLength - endOffset * 2f);
            float localZ = worldZ / Mathf.Abs(roadScale.z);

            CreateLight(lightsRoot, poleMaterial, glowMaterial, roadTop, sideDistanceLocal, localZ, 1f);
            CreateLight(lightsRoot, poleMaterial, glowMaterial, roadTop, sideDistanceLocal, localZ, -1f);
        }
    }

    void CreateLight(Transform root, Material poleMaterial, Material glowMaterial, float roadTop, float sideDistance, float localZ, float side)
    {
        Vector3 basePosition = transform.TransformPoint(new Vector3(side * sideDistance, roadTop, localZ));
        Vector3 inward = transform.right * -side;

        CreatePart(root, "Street Light Base", PrimitiveType.Cylinder, basePosition + Vector3.up * 0.16f,
            Quaternion.identity, new Vector3(0.34f, 0.16f, 0.34f), poleMaterial);
        CreatePart(root, "Street Light Pole", PrimitiveType.Cylinder, basePosition + Vector3.up * (poleHeight * 0.5f),
            Quaternion.identity, new Vector3(0.11f, poleHeight * 0.5f, 0.11f), poleMaterial);

        Vector3 armDirection = inward.normalized;
        Vector3 armPosition = basePosition + Vector3.up * (poleHeight - 0.3f) + armDirection * 0.58f;
        Quaternion armRotation = Quaternion.FromToRotation(Vector3.up, armDirection);
        CreatePart(root, "Street Light Arm", PrimitiveType.Cylinder, armPosition,
            armRotation, new Vector3(0.07f, 0.62f, 0.07f), poleMaterial);

        Vector3 headPosition = basePosition + Vector3.up * (poleHeight - 0.45f) + armDirection * 1.2f;
        CreatePart(root, "Street Light Head", PrimitiveType.Cube, headPosition,
            transform.rotation, new Vector3(0.58f, 0.16f, 0.3f), poleMaterial);
        CreatePart(root, "Warm Light Lens", PrimitiveType.Cube, headPosition - Vector3.up * 0.1f,
            transform.rotation, new Vector3(0.42f, 0.035f, 0.21f), glowMaterial);

        var lightObject = new GameObject("Warm Street Light");
        lightObject.transform.SetParent(root, false);
        lightObject.transform.position = headPosition - Vector3.up * 0.12f;
        var pointLight = lightObject.AddComponent<Light>();
        pointLight.type = LightType.Point;
        pointLight.color = LampColor;
        pointLight.intensity = 1.5f;
        pointLight.range = 8f;
        pointLight.shadows = LightShadows.None;
    }

    static void CreatePart(Transform root, string partName, PrimitiveType type, Vector3 position,
        Quaternion rotation, Vector3 size, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = partName;
        part.transform.SetParent(root, false);
        part.transform.position = position;
        part.transform.rotation = rotation;
        part.transform.localScale = size;

        var collider = part.GetComponent<Collider>();
        if (collider != null)
            Destroy(collider);

        var renderer = part.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
    }
}
