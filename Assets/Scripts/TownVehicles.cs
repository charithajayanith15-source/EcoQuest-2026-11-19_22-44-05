using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Creates a few low-poly decorative cars beside the town's main lane.</summary>
public class TownVehicles : MonoBehaviour
{
    public float carWidth = 1.8f;
    public float roadEdgeClearance = 0.25f;

    void Start()
    {
        TownExpansion.BuildForLoadedScene();
        var road = GetComponent<BoxCollider>();
        if (road == null)
            return;

        Vector3 roadScale = transform.lossyScale;
        if (Mathf.Approximately(roadScale.x, 0f) || Mathf.Approximately(roadScale.z, 0f))
            return;

        Shader carShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        if (carShader == null)
            return;

        Color[] bodyColors =
        {
            new Color(0.78f, 0.16f, 0.12f),
            new Color(0.12f, 0.38f, 0.78f),
            new Color(0.92f, 0.65f, 0.12f)
        };
        Material[] paint =
        {
            MakeMaterial(carShader, bodyColors[0]),
            MakeMaterial(carShader, bodyColors[1]),
            MakeMaterial(carShader, bodyColors[2])
        };
        Material glass = MakeMaterial(carShader, new Color(0.16f, 0.37f, 0.46f));
        Material rubber = MakeMaterial(carShader, new Color(0.055f, 0.065f, 0.07f));
        Material hub = MakeMaterial(carShader, new Color(0.55f, 0.59f, 0.58f));
        Material headlight = MakeMaterial(carShader, new Color(1f, 0.88f, 0.56f));
        Material tailLight = MakeMaterial(carShader, new Color(0.85f, 0.08f, 0.055f));

        float localXDistance = road.size.x * 0.5f - (carWidth * 0.5f + roadEdgeClearance) / Mathf.Abs(roadScale.x);
        float roadTop = road.center.y + road.size.y * 0.5f;
        float[] roadZPositions = { -48f, -24f, 0f, 24f, 48f };
        float[] roadSides = { 1f, -1f, 1f, -1f, 1f };
        Color[] expandedBodyColors =
        {
            new Color(0.78f, 0.16f, 0.12f),
            new Color(0.12f, 0.38f, 0.78f),
            new Color(0.92f, 0.65f, 0.12f),
            new Color(0.18f, 0.58f, 0.38f),
            new Color(0.72f, 0.28f, 0.58f)
        };
        GameObject carModel = Resources.Load<GameObject>("EcoQuestCar");

        var vehicleRoot = new GameObject("Town Parked Cars").transform;
        for (int i = 0; i < roadZPositions.Length; i++)
        {
            float localX = road.center.x + roadSides[i] * localXDistance;
            float localZ = road.center.z + roadZPositions[i] / Mathf.Abs(roadScale.z);
            Vector3 worldPosition = transform.TransformPoint(new Vector3(localX, roadTop, localZ));
            Quaternion worldRotation = transform.rotation * Quaternion.Euler(0f, i % 2 == 0 ? 0f : 180f, 0f);
            if (carModel != null)
            {
                GameObject car = Instantiate(carModel, worldPosition, worldRotation, vehicleRoot);
                car.name = $"Town Hatchback {i + 1}";
                SetCarPaint(car, expandedBodyColors[i]);
            }
            else
            {
                CreateCar(vehicleRoot, i, worldPosition, worldRotation,
                    i < paint.Length ? paint[i] : MakeMaterial(carShader, expandedBodyColors[i]), glass, rubber, hub, headlight, tailLight);
            }
        }
    }

    static void SetCarPaint(GameObject car, Color color)
    {
        foreach (var renderer in car.GetComponentsInChildren<Renderer>())
        {
            Material[] materials = renderer.materials;
            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] != null && materials[i].name.StartsWith("CarPaint"))
                    materials[i].color = color;
            }
            renderer.materials = materials;
        }
    }

    static Material MakeMaterial(Shader shader, Color color)
    {
        var material = new Material(shader);
        material.color = color;
        return material;
    }

    static void CreateCar(Transform parent, int index, Vector3 position, Quaternion rotation,
        Material paint, Material glass, Material rubber, Material hub, Material headlight, Material tailLight)
    {
        var car = new GameObject($"Parked Town Car {index + 1}").transform;
        car.SetParent(parent, false);
        car.position = position;
        car.rotation = rotation;

        CreatePart(car, "Car Body", PrimitiveType.Cube, new Vector3(0f, 0.57f, 0f), Quaternion.identity,
            new Vector3(1.8f, 0.54f, 3.65f), paint);
        CreatePart(car, "Car Cabin", PrimitiveType.Cube, new Vector3(0f, 1.02f, -0.12f), Quaternion.identity,
            new Vector3(1.34f, 0.52f, 1.92f), paint);

        CreatePart(car, "Front Windshield", PrimitiveType.Cube, new Vector3(0f, 1.08f, 0.68f),
            Quaternion.Euler(18f, 0f, 0f), new Vector3(1.1f, 0.36f, 0.035f), glass);
        CreatePart(car, "Rear Windshield", PrimitiveType.Cube, new Vector3(0f, 1.08f, -0.92f),
            Quaternion.Euler(-18f, 0f, 0f), new Vector3(1.1f, 0.34f, 0.035f), glass);
        for (int side = -1; side <= 1; side += 2)
        {
            CreatePart(car, "Side Window Front", PrimitiveType.Cube, new Vector3(side * 0.69f, 1.06f, 0.32f),
                Quaternion.identity, new Vector3(0.035f, 0.31f, 0.52f), glass);
            CreatePart(car, "Side Window Rear", PrimitiveType.Cube, new Vector3(side * 0.69f, 1.06f, -0.43f),
                Quaternion.identity, new Vector3(0.035f, 0.31f, 0.55f), glass);

            for (int axle = -1; axle <= 1; axle += 2)
            {
                Vector3 wheelPosition = new Vector3(side * 0.84f, 0.35f, axle * 1.13f);
                CreatePart(car, "Tire", PrimitiveType.Cylinder, wheelPosition, Quaternion.Euler(0f, 0f, 90f),
                    new Vector3(0.34f, 0.14f, 0.34f), rubber);
                CreatePart(car, "Wheel Hub", PrimitiveType.Cylinder,
                    wheelPosition + new Vector3(side * 0.145f, 0f, 0f), Quaternion.Euler(0f, 0f, 90f),
                    new Vector3(0.17f, 0.15f, 0.17f), hub);
            }

            CreatePart(car, "Headlight", PrimitiveType.Cube, new Vector3(side * 0.56f, 0.57f, 1.84f),
                Quaternion.identity, new Vector3(0.28f, 0.15f, 0.06f), headlight);
            CreatePart(car, "Tail Light", PrimitiveType.Cube, new Vector3(side * 0.56f, 0.57f, -1.84f),
                Quaternion.identity, new Vector3(0.26f, 0.16f, 0.06f), tailLight);
        }
    }

    static void CreatePart(Transform parent, string partName, PrimitiveType type, Vector3 localPosition,
        Quaternion localRotation, Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localRotation = localRotation;
        part.transform.localScale = localScale;

        var collider = part.GetComponent<Collider>();
        if (collider != null)
            Destroy(collider);

        var renderer = part.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
    }
}

/// <summary>Extends the town layout with connected streets and low-poly buildings.</summary>
public static class TownExpansion
{
    private static Material roadMaterial;
    private static Material lineMaterial;
    private static Material sidewalkMaterial;
    private static Material[] wallMaterials;
    private static Material trimMaterial;
    private static Material windowMaterial;
    private static Material doorMaterial;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Initialize()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        BuildForLoadedScene();
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BuildForLoadedScene();
    }

    public static void BuildForLoadedScene()
    {
        GameObject mainRoad = GameObject.Find("MainRoad");
        if (mainRoad == null || GameObject.Find("Expanded Town Layout") != null)
            return;

        GameObject ground = GameObject.Find("Ground");
        if (ground != null)
        {
            Vector3 groundScale = ground.transform.localScale;
            groundScale.x = Mathf.Max(groundScale.x, 14f);
            groundScale.z = Mathf.Max(groundScale.z, 14f);
            ground.transform.localScale = groundScale;
        }

        Transform road = mainRoad.transform;
        Vector3 roadScale = road.localScale;
        roadScale.z = Mathf.Max(roadScale.z, 130f);
        road.localScale = roadScale;

        var layout = new GameObject("Expanded Town Layout").transform;
        if (!CreateMaterials(mainRoad.GetComponent<Renderer>()))
        {
            Object.Destroy(layout.gameObject);
            return;
        }
        CreateSideRoad(layout, road, -25f);
        CreateSideRoad(layout, road, 25f);
        CreateMainRoadSidewalks(layout, road);
        CreateBuildings(layout, road);
    }

    static bool CreateMaterials(Renderer existingRoadRenderer)
    {
        if (wallMaterials != null)
            return true;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        if (shader == null) return false;

        roadMaterial = existingRoadRenderer != null && existingRoadRenderer.sharedMaterial != null
            ? existingRoadRenderer.sharedMaterial
            : MakeMaterial(shader, new Color(0.20f, 0.22f, 0.23f));
        lineMaterial = MakeMaterial(shader, Color.white);
        sidewalkMaterial = MakeMaterial(shader, new Color(0.48f, 0.51f, 0.48f));
        trimMaterial = MakeMaterial(shader, new Color(0.20f, 0.28f, 0.28f));
        windowMaterial = MakeMaterial(shader, new Color(0.19f, 0.43f, 0.49f));
        doorMaterial = MakeMaterial(shader, new Color(0.22f, 0.18f, 0.14f));
        wallMaterials = new[]
        {
            MakeMaterial(shader, new Color(0.77f, 0.67f, 0.52f)),
            MakeMaterial(shader, new Color(0.56f, 0.68f, 0.64f)),
            MakeMaterial(shader, new Color(0.75f, 0.54f, 0.43f)),
            MakeMaterial(shader, new Color(0.65f, 0.68f, 0.73f))
        };
        return true;
    }

    static void CreateSideRoad(Transform parent, Transform mainRoad, float forwardOffset)
    {
        Vector3 right = mainRoad.right;
        Vector3 forward = mainRoad.forward;
        Vector3 center = mainRoad.position + forward * forwardOffset;
        center.y = mainRoad.position.y;
        CreateBox("Town Side Road", center, mainRoad.rotation,
            new Vector3(104f, 0.1f, 7f), roadMaterial, parent, true);

        const float dashLength = 2.4f;
        for (float distance = -49f; distance <= 49f; distance += 5.2f)
        {
            Vector3 dashPosition = center + right * distance;
            dashPosition.y += 0.057f;
            CreateBox("Side Road Center Mark", dashPosition, mainRoad.rotation,
                new Vector3(dashLength, 0.012f, 0.13f), lineMaterial, parent, false);
        }

        foreach (float side in new[] { -1f, 1f })
        {
            Vector3 walkPosition = center + forward * (side * 5.2f);
            walkPosition.y -= 0.005f;
            CreateBox("Side Road Walkway", walkPosition, mainRoad.rotation,
                new Vector3(104f, 0.12f, 2.2f), sidewalkMaterial, parent, false);
        }
    }

    static void CreateMainRoadSidewalks(Transform parent, Transform road)
    {
        Vector3 right = road.right;
        Vector3 center = road.position;
        center.y = road.position.y - 0.005f;
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3 position = center + right * (side * 6.2f);
            CreateBox("Main Road Walkway", position, road.rotation,
                new Vector3(2.2f, 0.12f, 128f), sidewalkMaterial, parent, false);
        }
    }

    static void CreateBuildings(Transform parent, Transform road)
    {
        float[] positionsAlongRoad = { -50f, -35f, -14f, 14f, 35f, 50f };
        for (int sideIndex = 0; sideIndex < 2; sideIndex++)
        {
            float side = sideIndex == 0 ? -1f : 1f;
            for (int i = 0; i < positionsAlongRoad.Length; i++)
            {
                float width = 8f + (i % 2) * 1.2f;
                float depth = 8.5f;
                float height = 7.5f + (i % 3) * 1.3f;
                Vector3 center = road.position + road.right * (side * 18f) + road.forward * positionsAlongRoad[i];
                center.y = height * 0.5f;
                Quaternion rotation = road.rotation;
                CreateBox("Town Building " + (sideIndex * positionsAlongRoad.Length + i + 1),
                    center, rotation, new Vector3(width, height, depth), wallMaterials[(i + sideIndex) % wallMaterials.Length], parent, true);

                Vector3 topCenter = center + Vector3.up * (height * 0.5f + 0.16f);
                CreateBox("Building Roof Trim", topCenter, rotation,
                    new Vector3(width + 0.35f, 0.32f, depth + 0.35f), trimMaterial, parent, false);

                float frontX = -side * (width * 0.5f + 0.04f);
                for (int floor = 0; floor < 2; floor++)
                {
                    float windowY = floor == 0 ? 2.5f : 5.4f;
                    for (int window = -1; window <= 1; window += 2)
                    {
                        Vector3 windowPosition = center + road.right * frontX
                            + road.forward * (window * 2f) + Vector3.up * (windowY - height * 0.5f);
                        CreateBox("Building Window", windowPosition, rotation,
                            new Vector3(0.08f, 1.35f, 1.45f), windowMaterial, parent, false);
                    }
                }

                Vector3 doorPosition = center + road.right * frontX
                    + Vector3.up * (1.15f - height * 0.5f);
                CreateBox("Building Door", doorPosition, rotation,
                    new Vector3(0.1f, 2.3f, 1.25f), doorMaterial, parent, false);

            }
        }
    }

    static GameObject CreateBox(string name, Vector3 position, Quaternion rotation, Vector3 size,
        Material material, Transform parent, bool solid)
    {
        var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(parent, true);
        box.transform.SetPositionAndRotation(position, rotation);
        box.transform.localScale = size;
        var renderer = box.GetComponent<Renderer>();
        if (material != null)
            renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        renderer.receiveShadows = true;
        if (!solid)
            Object.Destroy(box.GetComponent<Collider>());
        return box;
    }

    static Material MakeMaterial(Shader shader, Color color)
    {
        return new Material(shader) { color = color };
    }
}
