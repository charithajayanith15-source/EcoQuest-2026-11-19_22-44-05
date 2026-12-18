using UnityEngine;

/// <summary>Creates a few low-poly decorative cars beside the town's main lane.</summary>
public class TownVehicles : MonoBehaviour
{
    public float carWidth = 1.8f;
    public float roadEdgeClearance = 0.25f;

    void Start()
    {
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
        float[] roadZPositions = { -34f, -10f, 15f };
        float[] roadSides = { 1f, -1f, 1f };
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
                SetCarPaint(car, bodyColors[i]);
            }
            else
            {
                CreateCar(vehicleRoot, i, worldPosition, worldRotation, paint[i], glass, rubber, hub, headlight, tailLight);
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
