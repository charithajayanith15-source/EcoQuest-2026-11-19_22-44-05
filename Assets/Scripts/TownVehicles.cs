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
                AddVehicleCollision(car);
            }
            else
            {
                CreateCar(vehicleRoot, i, worldPosition, worldRotation,
                    i < paint.Length ? paint[i] : MakeMaterial(carShader, expandedBodyColors[i]), glass, rubber, hub, headlight, tailLight);
                AddVehicleCollision(vehicleRoot.GetChild(vehicleRoot.childCount - 1).gameObject);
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

    static void AddVehicleCollision(GameObject car)
    {
        var collider = car.GetComponent<BoxCollider>();
        if (collider == null)
            collider = car.AddComponent<BoxCollider>();

        collider.center = new Vector3(0f, 0.72f, 0f);
        collider.size = new Vector3(1.9f, 1.45f, 3.8f);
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
    private static Material streetLightPoleMaterial;
    private static Material streetLightGlowMaterial;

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
        AlignExistingBuildings(road);
        AlignExistingTrees(road);
        ExtendExistingSidewalks();
    }

    static bool CreateMaterials(Renderer existingRoadRenderer)
    {
        if (lineMaterial != null)
            return true;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        if (shader == null) return false;

        roadMaterial = existingRoadRenderer != null && existingRoadRenderer.sharedMaterial != null
            ? existingRoadRenderer.sharedMaterial
            : MakeMaterial(shader, new Color(0.20f, 0.22f, 0.23f));
        lineMaterial = MakeMaterial(shader, Color.white);
        streetLightPoleMaterial = MakeMaterial(shader, new Color(0.12f, 0.19f, 0.17f));
        Shader glowShader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
        if (glowShader != null)
        {
            streetLightGlowMaterial = MakeMaterial(glowShader, new Color(1f, 0.69f, 0.32f));
            streetLightGlowMaterial.EnableKeyword("_EMISSION");
            streetLightGlowMaterial.SetColor("_EmissionColor", new Color(1f, 0.69f, 0.32f) * 2f);
        }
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
        CreateSideRoadLights(parent, mainRoad, center);
    }

    static void CreateSideRoadLights(Transform parent, Transform road, Vector3 roadCenter)
    {
        // Leave the middle clear where each cross street crosses MainRoad.
        float[] alongRoad = { -42f, -21f, 21f, 42f };
        foreach (float distance in alongRoad)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                Vector3 basePosition = roadCenter + road.right * distance + road.forward * (side * 4.8f);
                basePosition.y += 0.05f;
                CreateStreetLight(parent, road, basePosition, -side);
            }
        }
    }

    static void CreateStreetLight(Transform parent, Transform road, Vector3 basePosition, float inwardSide)
    {
        const float poleHeight = 4.5f;
        CreateStreetLightPart(parent, PrimitiveType.Cylinder, basePosition + Vector3.up * 0.16f,
            Quaternion.identity, new Vector3(0.34f, 0.16f, 0.34f), streetLightPoleMaterial);
        CreateStreetLightPart(parent, PrimitiveType.Cylinder, basePosition + Vector3.up * (poleHeight * 0.5f),
            Quaternion.identity, new Vector3(0.11f, poleHeight * 0.5f, 0.11f), streetLightPoleMaterial);

        Vector3 inward = road.forward * inwardSide;
        Vector3 armPosition = basePosition + Vector3.up * (poleHeight - 0.3f) + inward * 0.58f;
        CreateStreetLightPart(parent, PrimitiveType.Cylinder, armPosition,
            Quaternion.FromToRotation(Vector3.up, inward), new Vector3(0.07f, 0.62f, 0.07f), streetLightPoleMaterial);

        Vector3 headPosition = basePosition + Vector3.up * (poleHeight - 0.45f) + inward * 1.2f;
        CreateStreetLightPart(parent, PrimitiveType.Cube, headPosition, road.rotation,
            new Vector3(0.58f, 0.16f, 0.3f), streetLightPoleMaterial);
        if (streetLightGlowMaterial != null)
            CreateStreetLightPart(parent, PrimitiveType.Cube, headPosition - Vector3.up * 0.1f, road.rotation,
                new Vector3(0.42f, 0.035f, 0.21f), streetLightGlowMaterial);

        var lightObject = new GameObject("Warm Side Road Light");
        lightObject.transform.SetParent(parent, true);
        lightObject.transform.position = headPosition - Vector3.up * 0.12f;
        var pointLight = lightObject.AddComponent<Light>();
        pointLight.type = LightType.Point;
        pointLight.color = new Color(1f, 0.69f, 0.32f);
        pointLight.intensity = 1.5f;
        pointLight.range = 8f;
        pointLight.shadows = LightShadows.None;
    }

    static void CreateStreetLightPart(Transform parent, PrimitiveType type, Vector3 position,
        Quaternion rotation, Vector3 scale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = "Side Road Street Light Part";
        part.transform.SetParent(parent, true);
        part.transform.SetPositionAndRotation(position, rotation);
        part.transform.localScale = scale;
        Object.Destroy(part.GetComponent<Collider>());
        var renderer = part.GetComponent<Renderer>();
        if (material != null)
            renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
    }

    static void AlignExistingBuildings(Transform road)
    {
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (!root.name.StartsWith("building-", System.StringComparison.OrdinalIgnoreCase))
                continue;

            Vector3 offset = root.transform.position - road.position;
            float side = Mathf.Sign(Vector3.Dot(offset, road.right));
            float alongRoad = Vector3.Dot(offset, road.forward);
            if (Mathf.Approximately(side, 0f) || Mathf.Approximately(alongRoad, 0f))
                continue;

            float alignedZ = Mathf.Abs(alongRoad) >= 20f
                ? Mathf.Sign(alongRoad) * 39f
                : Mathf.Sign(alongRoad) * 12f;
            Vector3 alignedPosition = road.position + road.right * (side * 18f) + road.forward * alignedZ;
            alignedPosition.y = root.transform.position.y;
            root.transform.position = alignedPosition;
            EnsureBuildingCollision(root);
        }
    }

    static void EnsureBuildingCollision(GameObject building)
    {
        if (building.GetComponentInChildren<Collider>() != null)
            return;

        Renderer[] renderers = building.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
            return;

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        Vector3 scale = building.transform.lossyScale;
        if (Mathf.Approximately(scale.x, 0f) || Mathf.Approximately(scale.y, 0f) || Mathf.Approximately(scale.z, 0f))
            return;

        BoxCollider collider = building.AddComponent<BoxCollider>();
        collider.center = building.transform.InverseTransformPoint(bounds.center);
        collider.size = new Vector3(bounds.size.x / Mathf.Abs(scale.x),
            bounds.size.y / Mathf.Abs(scale.y), bounds.size.z / Mathf.Abs(scale.z));
    }

    static void AlignExistingTrees(Transform road)
    {
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (!root.name.StartsWith("tree_pineTallA_detailed", System.StringComparison.OrdinalIgnoreCase))
                continue;

            Vector3 offset = root.transform.position - road.position;
            float side = Mathf.Sign(Vector3.Dot(offset, road.right));
            float alongRoad = Vector3.Dot(offset, road.forward);
            if (Mathf.Approximately(side, 0f))
                continue;

            // The new cross streets extend 52 m from the main road, so move
            // only trees beside those intersections beyond the road ends.
            if (Mathf.Abs(Mathf.Abs(alongRoad) - 25f) > 3.5f)
                continue;

            Vector3 clearPosition = road.position + road.right * (side * 60f) + road.forward * alongRoad;
            clearPosition.y = root.transform.position.y;
            root.transform.position = clearPosition;
        }
    }

    static void ExtendExistingSidewalks()
    {
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (root.name != "LeftSidewalk" && root.name != "RightSidewalk")
                continue;

            Vector3 scale = root.transform.localScale;
            scale.z = Mathf.Max(scale.z, 130f);
            root.transform.localScale = scale;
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
