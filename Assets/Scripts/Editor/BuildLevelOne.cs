using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public static class BuildLevelOne
{
    [MenuItem("EcoQuest/Build Main Menu")]
    public static void BuildMainMenu()
    {
        const string outputPath = "Assets/Scenes/MainMenu.unity";
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        var menu = new GameObject("Main Menu");
        SceneManager.MoveGameObjectToScene(menu, scene);
        menu.AddComponent<MainMenuController>();
        EditorSceneManager.SaveScene(scene, outputPath);
        EditorSceneManager.CloseScene(scene, true);
        AssetDatabase.Refresh();
        Debug.Log("Built Main Menu scene with Level 1 and Level 2 navigation.");
    }

    [MenuItem("EcoQuest/Build Level 2 - Recycling Town")]
    public static void BuildLevelTwo()
    {
        const string outputPath = "Assets/Scenes/Level2_RecyclingTown.unity";
        var scene = EditorSceneManager.OpenScene("Assets/EcoQuest_Main.unity", OpenSceneMode.Single);

        var oldManager = GameObject.Find("Garbage Collection Manager");
        if (oldManager) Object.DestroyImmediate(oldManager);

        var litterRoot = GameObject.Find("Town Litter");
        if (!litterRoot)
        {
            Debug.LogError("Town Litter was not found. Open EcoQuest_Main and add the town litter first.");
            return;
        }

        int wasteCount = 0;
        foreach (Transform item in litterRoot.transform)
        {
            var oldPickup = item.GetComponent<LitterPickup>();
            if (oldPickup) Object.DestroyImmediate(oldPickup);
            var waste = item.GetComponent<WasteItem>();
            if (!waste) waste = item.gameObject.AddComponent<WasteItem>();
            waste.displayName = item.name;
            string itemName = item.name.ToLowerInvariant();
            if (itemName.Contains("paper") || itemName.Contains("cardboard"))
                waste.category = WasteCategory.Paper;
            else if (itemName.Contains("metal can"))
                waste.category = WasteCategory.Metal;
            else
                waste.category = WasteCategory.Plastic;
            wasteCount++;
        }

        CreateRecyclingBin("Plastic Recycling Bin", WasteCategory.Plastic, new Vector3(-4f, 0f, 32f), new Color(0.08f, 0.38f, 0.86f));
        CreateRecyclingBin("Paper Recycling Bin", WasteCategory.Paper, new Vector3(0f, 0f, 32f), new Color(0.18f, 0.62f, 0.30f));
        CreateRecyclingBin("Metal Recycling Bin", WasteCategory.Metal, new Vector3(4f, 0f, 32f), new Color(0.38f, 0.43f, 0.48f));

        var managerObject = new GameObject("Level 2 Sorting Manager");
        var manager = managerObject.AddComponent<LevelTwoSortingController>();
        manager.requiredSortedItems = wasteCount;
        manager.pointsPerCorrectSort = 20;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, outputPath);

        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        bool alreadyIncluded = false;
        foreach (var buildScene in scenes)
            if (buildScene.path == outputPath) alreadyIncluded = true;
        if (!alreadyIncluded)
            scenes.Add(new EditorBuildSettingsScene(outputPath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
        Debug.Log($"Built Level 2 with {wasteCount} items, three recycling bins, and a {wasteCount}-item sorting target.");
    }

    static void CreateRecyclingBin(string name, WasteCategory category, Vector3 position, Color color)
    {
        var bin = new GameObject(name);
        bin.transform.position = position;
        var sortingBin = bin.AddComponent<SortingBin>();
        sortingBin.category = category;
        sortingBin.displayName = name;

        var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Bin Body";
        body.transform.SetParent(bin.transform, false);
        body.transform.localPosition = new Vector3(0f, 0.78f, 0f);
        body.transform.localScale = new Vector3(1.35f, 1.5f, 1.2f);
        body.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial(color);
        Object.DestroyImmediate(body.GetComponent<BoxCollider>());

        var lid = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lid.name = "Bin Lid";
        lid.transform.SetParent(bin.transform, false);
        lid.transform.localPosition = new Vector3(0f, 1.58f, 0f);
        lid.transform.localScale = new Vector3(1.48f, 0.14f, 1.3f);
        lid.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial(Color.Lerp(color, Color.black, 0.28f));
        Object.DestroyImmediate(lid.GetComponent<BoxCollider>());

        var slot = GameObject.CreatePrimitive(PrimitiveType.Cube);
        slot.name = "Sorting Slot";
        slot.transform.SetParent(bin.transform, false);
        slot.transform.localPosition = new Vector3(0f, 1.67f, 0f);
        slot.transform.localScale = new Vector3(0.58f, 0.04f, 0.62f);
        slot.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial(new Color(0.035f, 0.045f, 0.05f));
        Object.DestroyImmediate(slot.GetComponent<BoxCollider>());

        var sign = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sign.name = "Bin Label Plate";
        sign.transform.SetParent(bin.transform, false);
        sign.transform.localPosition = new Vector3(0f, 1.0f, -0.607f);
        sign.transform.localScale = new Vector3(0.94f, 0.40f, 0.035f);
        sign.GetComponent<Renderer>().sharedMaterial = CreateColorMaterial(Color.white);
        Object.DestroyImmediate(sign.GetComponent<BoxCollider>());

        var label = new GameObject("Bin Label").AddComponent<TextMesh>();
        label.transform.SetParent(bin.transform, false);
        label.transform.localPosition = new Vector3(0f, 0.98f, -0.63f);
        label.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        label.transform.localScale = new Vector3(-1f, 1f, 1f);
        label.text = category.ToString().ToUpperInvariant();
        label.color = new Color(0.08f, 0.10f, 0.12f);
        label.fontSize = 36;
        label.characterSize = 0.022f;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
    }

    static Material CreateColorMaterial(Color color)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        var material = new Material(shader);
        material.color = color;
        return material;
    }

    [MenuItem("EcoQuest/Setup Garbage Collection in Open Scene")]
    public static void SetupGarbageCollectionInOpenScene()
    {
        var litterRoot = GameObject.Find("Town Litter");
        if (!litterRoot)
        {
            Debug.LogWarning("No Town Litter group found in the open scene.");
            return;
        }

        var manager = Object.FindFirstObjectByType<LevelOneController>();
        if (!manager)
            manager = new GameObject("Garbage Collection Manager").AddComponent<LevelOneController>();

        int itemCount = 0;
        foreach (Transform item in litterRoot.transform)
        {
            var pickup = item.GetComponent<LitterPickup>();
            if (!pickup) pickup = item.gameObject.AddComponent<LitterPickup>();
            pickup.displayName = item.name;
            itemCount++;
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        Debug.Log($"Configured E-to-collect interaction for {itemCount} litter objects.");
    }

    [MenuItem("EcoQuest/Scatter Litter in Open Town Scene")]
    public static void ScatterLitterInOpenScene()
    {
        var existing = GameObject.Find("Town Litter");
        if (existing) Object.DestroyImmediate(existing);
        var parent = new GameObject("Town Litter").transform;
        var positions = new Vector3[] {
            new Vector3(-7.1f, 0.22f, -22), new Vector3(7.0f, 0.22f, -18),
            new Vector3(-7.0f, 0.22f, -8), new Vector3(7.1f, 0.22f, -2),
            new Vector3(-7.0f, 0.22f, 8), new Vector3(7.0f, 0.22f, 14),
            new Vector3(-4.8f, 0.20f, 4), new Vector3(4.6f, 0.20f, -13),
            new Vector3(-5.2f, 0.20f, 25), new Vector3(5.0f, 0.20f, 28),
            new Vector3(-6.8f, 0.20f, 19), new Vector3(6.8f, 0.20f, 3),
            new Vector3(-4.2f, 0.20f, -25), new Vector3(4.3f, 0.20f, 22)
        };
        string[] labels = { "Plastic Bottle", "Crumpled Paper", "Plastic Bag", "Metal Can", "Cardboard Waste", "Plastic Bottle", "Paper Sheet", "Plastic Bag", "Metal Can", "Food Wrapper", "Plastic Bottle", "Crumpled Paper", "Other Waste", "Metal Can" };
        for (int i = 0; i < positions.Length; i++)
        {
            var item = new GameObject(labels[i] + " " + (i + 1));
            item.transform.SetParent(parent, true);
            item.transform.position = positions[i];
            item.transform.rotation = Quaternion.Euler(0, i * 41f, 0);

            switch (labels[i])
            {
                case "Plastic Bottle":
                    AddPiece(item.transform, PrimitiveType.Cylinder, "Bottle Body", Vector3.zero, new Vector3(0.18f, 0.28f, 0.18f), new Color(0.16f, 0.62f, 0.43f), Quaternion.Euler(90, 0, 24));
                    AddPiece(item.transform, PrimitiveType.Cylinder, "Bottle Neck", new Vector3(0, 0.04f, 0.18f), new Vector3(0.075f, 0.10f, 0.075f), new Color(0.18f, 0.68f, 0.49f), Quaternion.Euler(90, 0, 24));
                    AddPiece(item.transform, PrimitiveType.Cylinder, "Bottle Cap", new Vector3(0, 0.04f, 0.29f), new Vector3(0.08f, 0.035f, 0.08f), new Color(0.9f, 0.78f, 0.15f), Quaternion.Euler(90, 0, 24));
                    break;
                case "Metal Can":
                    AddPiece(item.transform, PrimitiveType.Cylinder, "Can", Vector3.zero, new Vector3(0.13f, 0.23f, 0.13f), new Color(0.68f, 0.22f, 0.12f), Quaternion.Euler(90, 0, 18));
                    AddPiece(item.transform, PrimitiveType.Cylinder, "Can Rim", new Vector3(0, 0, 0.23f), new Vector3(0.13f, 0.025f, 0.13f), new Color(0.72f, 0.75f, 0.76f), Quaternion.Euler(90, 0, 18));
                    break;
                case "Plastic Bag":
                    AddPiece(item.transform, PrimitiveType.Sphere, "Bag", Vector3.zero, new Vector3(0.38f, 0.10f, 0.28f), new Color(0.78f, 0.82f, 0.70f), Quaternion.Euler(0, 0, 16));
                    AddPiece(item.transform, PrimitiveType.Cube, "Bag Handle", new Vector3(0, 0.08f, 0.15f), new Vector3(0.10f, 0.13f, 0.10f), new Color(0.78f, 0.82f, 0.70f), Quaternion.Euler(0, 0, 24));
                    break;
                case "Paper Sheet":
                    AddPiece(item.transform, PrimitiveType.Cube, "Paper", Vector3.zero, new Vector3(0.38f, 0.018f, 0.28f), new Color(0.88f, 0.84f, 0.68f), Quaternion.Euler(0, 0, 8));
                    break;
                case "Crumpled Paper":
                    AddPiece(item.transform, PrimitiveType.Sphere, "Crumpled Paper", Vector3.zero, new Vector3(0.22f, 0.13f, 0.18f), new Color(0.86f, 0.80f, 0.63f), Quaternion.Euler(10, 0, 10));
                    break;
                case "Cardboard Waste":
                    AddPiece(item.transform, PrimitiveType.Cube, "Cardboard", Vector3.zero, new Vector3(0.34f, 0.08f, 0.27f), new Color(0.48f, 0.29f, 0.14f), Quaternion.Euler(0, 0, -12));
                    break;
                case "Food Wrapper":
                    AddPiece(item.transform, PrimitiveType.Cube, "Wrapper", Vector3.zero, new Vector3(0.31f, 0.035f, 0.22f), new Color(0.18f, 0.31f, 0.78f), Quaternion.Euler(0, 0, 13));
                    break;
                default:
                    AddPiece(item.transform, PrimitiveType.Cube, "Other Waste", Vector3.zero, new Vector3(0.28f, 0.18f, 0.22f), new Color(0.40f, 0.42f, 0.34f), Quaternion.Euler(0, 0, -9));
                    break;
            }
        }
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        Debug.Log("Added 10 litter props to the open town scene.");
    }

    static void AddPiece(Transform parent, PrimitiveType shape, string name, Vector3 localPosition, Vector3 scale, Color color, Quaternion rotation)
    {
        var piece = GameObject.CreatePrimitive(shape);
        piece.name = name;
        piece.transform.SetParent(parent, false);
        piece.transform.localPosition = localPosition;
        piece.transform.localScale = scale;
        piece.transform.localRotation = rotation;
        var collider = piece.GetComponent<Collider>();
        if (collider) Object.DestroyImmediate(collider);
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        var material = new Material(shader);
        material.color = color;
        piece.GetComponent<Renderer>().sharedMaterial = material;
    }

    [MenuItem("EcoQuest/Build Level 1 - Polluted Town")]
    public static void Build()
    {
        var scene = EditorSceneManager.OpenScene("Assets/EcoQuest_Main.unity", OpenSceneMode.Single);
        scene.name = "Level1_PollutedTown";
        var ground = GameObject.Find("Ground");
        if (ground) ground.name = "Town Ground";
        var controller = new GameObject("Level 1 Objectives");
        controller.AddComponent<LevelOneController>();

        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0, 1, -18);
        player.GetComponent<Renderer>().material.color = new Color(0.15f, 0.48f, 0.86f);
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        var characterController = player.AddComponent<CharacterController>();
        characterController.height = 2f;
        characterController.radius = 0.42f;
        characterController.center = new Vector3(0, 0, 0);
        player.AddComponent<PlayerMovement>();

        var camera = Camera.main;
        if (!camera) camera = Object.FindFirstObjectByType<Camera>();
        if (camera)
        {
            camera.tag = "MainCamera";
            var follow = camera.GetComponent<ThirdPersonCamera>();
            if (!follow) follow = camera.gameObject.AddComponent<ThirdPersonCamera>();
            follow.target = player.transform;
            var movement = player.GetComponent<PlayerMovement>();
            movement.cameraTransform = camera.transform;
        }

        Vector3[] spots = {
            new Vector3(-4, 0.45f, -12), new Vector3(4, 0.45f, -7),
            new Vector3(-3, 0.45f, 0), new Vector3(3, 0.45f, 6),
            new Vector3(-4, 0.45f, 13), new Vector3(4, 0.45f, 19)
        };
        for (int i = 0; i < spots.Length; i++)
        {
            var litter = GameObject.CreatePrimitive(PrimitiveType.Cube);
            litter.name = "Litter " + (i + 1);
            litter.transform.position = spots[i];
            litter.transform.localScale = new Vector3(0.55f, 0.7f, 0.55f);
            litter.transform.rotation = Quaternion.Euler(0, i * 37f, 18f);
            litter.GetComponent<Renderer>().material.color = i % 2 == 0 ? new Color(0.32f, 0.22f, 0.12f) : new Color(0.72f, 0.66f, 0.42f);
            var collider = litter.GetComponent<BoxCollider>();
            collider.isTrigger = true;
            litter.AddComponent<LitterPickup>();
        }

        var exit = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        exit.name = "Town Cleanup Exit";
        exit.transform.position = new Vector3(0, 0.15f, 32);
        exit.transform.localScale = new Vector3(1.3f, 0.15f, 1.3f);
        exit.GetComponent<Renderer>().material.color = new Color(0.2f, 0.8f, 0.3f);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Level1_PollutedTown.unity");

        var settings = EditorBuildSettings.scenes;
        var newScenes = new EditorBuildSettingsScene[settings.Length + 1];
        settings.CopyTo(newScenes, 0);
        newScenes[settings.Length] = new EditorBuildSettingsScene("Assets/Scenes/Level1_PollutedTown.unity", true);
        EditorBuildSettings.scenes = newScenes;
        Debug.Log("Built and added Level 1: Polluted Town");
    }
}
