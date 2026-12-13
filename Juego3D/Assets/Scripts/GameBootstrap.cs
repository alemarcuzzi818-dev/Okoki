using UnityEngine;
using UnityEngine.UI;

public class GameBootstrap : MonoBehaviour
{
    Material groundMat, concreteMat, darkMat, metalMat, glassMat, accentMat, treeMat, leafMat, targetMat;
    Transform playerTransform;
    GameObject hudCanvasObject;
    MainMenuUI mainMenu;
    MatchModeManager matchManager;

    void Start()
    {
        Application.targetFrameRate = 60;
        if (Application.isMobilePlatform) Screen.orientation = ScreenOrientation.LandscapeLeft;
        CreateMaterials();
        BuildWorld();
        BuildPlayer();
        BuildMotorcycles();
        BuildTargets();
        BuildUI();
    }

    void CreateMaterials()
    {
        groundMat = MakeMaterial("Ground", new Color(0.19f, 0.28f, 0.24f));
        concreteMat = MakeMaterial("Concrete", new Color(0.33f, 0.39f, 0.44f), 0.18f);
        darkMat = MakeMaterial("Graphite", new Color(0.055f, 0.09f, 0.13f), 0.55f);
        metalMat = MakeMaterial("Brushed Metal", new Color(0.34f, 0.48f, 0.55f), 0.72f);
        glassMat = MakeMaterial("Blue Glass", new Color(0.08f, 0.38f, 0.5f), 0.35f, 0.25f);
        accentMat = MakeMaterial("Cyan Accent", new Color(0.08f, 0.78f, 0.92f), 0.25f, 1.1f);
        treeMat = MakeMaterial("Tree Bark", new Color(0.22f, 0.14f, 0.09f));
        leafMat = MakeMaterial("Foliage", new Color(0.12f, 0.31f, 0.19f));
        targetMat = MakeMaterial("Practice Target", new Color(1f, 0.48f, 0.08f), 0.15f, 0.35f);
    }

    Material MakeMaterial(string materialName, Color color, float metallic = 0f, float emission = 0f)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        var material = new Material(shader);
        material.name = materialName;
        material.color = color;
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (emission > 0f && material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * emission);
        }
        return material;
    }

    GameObject Part(PrimitiveType type, string objectName, Transform parent, Vector3 position,
        Vector3 scale, Material material, bool collider = true, Vector3 rotation = default(Vector3))
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = objectName;
        if (parent) part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localRotation = Quaternion.Euler(rotation);
        part.transform.localScale = scale;
        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer && material) renderer.sharedMaterial = material;
        Collider col = part.GetComponent<Collider>();
        if (col && !collider) col.enabled = false;
        return part;
    }

    void BuildWorld()
    {
        RenderSettings.ambientLight = new Color(0.48f, 0.55f, 0.62f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.53f, 0.65f, 0.7f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.0045f;

        GameObject ground = Part(PrimitiveType.Plane, "TrainingGround", null, Vector3.zero,
            new Vector3(12, 1, 12), groundMat);
        ground.isStatic = true;

        Light sun = new GameObject("Warm Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.2f;
        sun.color = new Color(1f, 0.91f, 0.78f);
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(48, -32, 0);

        // Futuristic training base and cover.
        Part(PrimitiveType.Cube, "Central Platform", null, new Vector3(0, 0.12f, 15),
            new Vector3(42, 0.24f, 38), darkMat);
        for (int i = 0; i < 8; i++)
        {
            float x = -17.5f + i * 5f;
            Part(PrimitiveType.Cube, "Lane Marking", null, new Vector3(x, 0.255f, 15),
                new Vector3(0.12f, 0.025f, 30), accentMat, false);
        }

        for (int i = 0; i < 7; i++)
        {
            float x = -15f + i * 5f;
            Part(PrimitiveType.Cube, "Training Cover", null, new Vector3(x, 1.05f, 8 + (i % 2) * 7),
                new Vector3(2.8f, 2.1f, 1.2f), concreteMat);
            Part(PrimitiveType.Cube, "Cover Accent", null, new Vector3(x, 2.16f, 8 + (i % 2) * 7),
                new Vector3(2.85f, 0.08f, 1.24f), accentMat, false);
        }

        BuildBuilding(new Vector3(-24, 0, 30), new Vector3(12, 9, 12));
        BuildBuilding(new Vector3(24, 0, 32), new Vector3(14, 11, 14));
        BuildBuilding(new Vector3(0, 0, 49), new Vector3(24, 13, 10));

        for (int i = 0; i < 12; i++)
        {
            float x = -40f + (i % 6) * 16f;
            float z = 4f + (i / 6) * 58f;
            BuildTree(new Vector3(x, 0, z), 0.85f + (i % 3) * 0.2f);
        }

        for (int i = 0; i < 12; i++)
        {
            float x = (i % 4) * 8f - 12f;
            float z = 1f + (i / 4) * 17f;
            Part(PrimitiveType.Cube, "Supply Crate", null, new Vector3(x, 0.65f, z),
                new Vector3(1.25f, 1.3f, 1.25f), i % 2 == 0 ? metalMat : concreteMat);
            Part(PrimitiveType.Cube, "Crate Stripe", null, new Vector3(x, 0.67f, z - 0.64f),
                new Vector3(0.18f, 1.18f, 0.035f), accentMat, false);
        }

        // Distant low-poly hills frame the practice area.
        for (int i = 0; i < 9; i++)
        {
            float x = -65f + i * 16f;
            Part(PrimitiveType.Sphere, "Distant Hill", null, new Vector3(x, 2f, 72f),
                new Vector3(20, 12 + (i % 3) * 4, 12), leafMat, false);
        }
    }

    void BuildBuilding(Vector3 center, Vector3 size)
    {
        Part(PrimitiveType.Cube, "Training Hangar", null,
            center + new Vector3(0, size.y * 0.5f, 0), size, concreteMat);
        Part(PrimitiveType.Cube, "Hangar Roof", null,
            center + new Vector3(0, size.y + 0.25f, 0), new Vector3(size.x + 1, 0.5f, size.z + 1), darkMat);
        for (int i = -1; i <= 1; i++)
        {
            Part(PrimitiveType.Cube, "Hangar Window", null,
                center + new Vector3(i * size.x * 0.27f, size.y * 0.62f, -size.z * 0.505f),
                new Vector3(size.x * 0.18f, size.y * 0.28f, 0.12f), glassMat, false);
        }
        Part(PrimitiveType.Cube, "Hangar Door", null,
            center + new Vector3(0, size.y * 0.31f, size.z * 0.505f),
            new Vector3(size.x * 0.38f, size.y * 0.62f, 0.14f), darkMat, false);
        Part(PrimitiveType.Cube, "Hangar Light", null,
            center + new Vector3(0, size.y + 0.55f, -size.z * 0.35f),
            new Vector3(size.x * 0.42f, 0.08f, 0.08f), accentMat, false);
    }

    void BuildTree(Vector3 position, float scale)
    {
        Part(PrimitiveType.Cylinder, "Tree Trunk", null, position + Vector3.up * (1.7f * scale),
            new Vector3(0.45f * scale, 1.7f * scale, 0.45f * scale), treeMat);
        Part(PrimitiveType.Sphere, "Tree Crown", null, position + Vector3.up * (4.1f * scale),
            new Vector3(3.3f * scale, 3.6f * scale, 3.3f * scale), leafMat, false);
    }

    void BuildPlayer()
    {
        GameObject player = new GameObject("Player");
        playerTransform = player.transform;
        player.transform.position = new Vector3(0, 1.05f, -7f);
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.42f;
        controller.center = Vector3.zero;
        player.AddComponent<PlayerMotor>();

        Material suit = MakeMaterial("Explorer Suit", new Color(0.055f, 0.12f, 0.2f), 0.35f);
        Material suitLight = MakeMaterial("Armor Panels", new Color(0.28f, 0.4f, 0.48f), 0.45f);
        Material visor = MakeMaterial("Helmet Visor", new Color(0.04f, 0.72f, 0.86f), 0.5f, 0.7f);
        Material skin = MakeMaterial("Character Face", new Color(0.72f, 0.53f, 0.4f));

        Part(PrimitiveType.Capsule, "Torso Armor", player.transform, new Vector3(0, 0.02f, 0),
            new Vector3(0.64f, 0.7f, 0.38f), suit, false);
        Part(PrimitiveType.Cube, "Chest Plate", player.transform, new Vector3(0, 0.1f, 0.22f),
            new Vector3(0.46f, 0.3f, 0.08f), suitLight, false);
        Part(PrimitiveType.Sphere, "Helmet", player.transform, new Vector3(0, 0.92f, 0.02f),
            new Vector3(0.62f, 0.62f, 0.58f), suit, false);
        Part(PrimitiveType.Cube, "Visor", player.transform, new Vector3(0, 0.96f, 0.29f),
            new Vector3(0.42f, 0.18f, 0.08f), visor, false);
        Part(PrimitiveType.Cube, "Backpack", player.transform, new Vector3(0, 0.02f, -0.29f),
            new Vector3(0.52f, 0.7f, 0.28f), darkMat, false);
        Part(PrimitiveType.Cube, "Belt", player.transform, new Vector3(0, -0.36f, 0),
            new Vector3(0.58f, 0.14f, 0.42f), metalMat, false);

        GameObject leftArm = Part(PrimitiveType.Capsule, "Left Arm", player.transform,
            new Vector3(-0.43f, 0.03f, 0.02f), new Vector3(0.22f, 0.43f, 0.22f), suitLight, false);
        GameObject rightArm = Part(PrimitiveType.Capsule, "Right Arm", player.transform,
            new Vector3(0.43f, 0.03f, 0.02f), new Vector3(0.22f, 0.43f, 0.22f), suitLight, false);
        GameObject leftLeg = Part(PrimitiveType.Capsule, "Left Leg", player.transform,
            new Vector3(-0.19f, -0.63f, 0), new Vector3(0.25f, 0.45f, 0.27f), suit, false);
        GameObject rightLeg = Part(PrimitiveType.Capsule, "Right Leg", player.transform,
            new Vector3(0.19f, -0.63f, 0), new Vector3(0.25f, 0.45f, 0.27f), suit, false);
        Part(PrimitiveType.Cube, "Left Boot", player.transform, new Vector3(-0.19f, -0.91f, 0.08f),
            new Vector3(0.28f, 0.16f, 0.42f), darkMat, false);
        Part(PrimitiveType.Cube, "Right Boot", player.transform, new Vector3(0.19f, -0.91f, 0.08f),
            new Vector3(0.28f, 0.16f, 0.42f), darkMat, false);

        CharacterVisuals animation = player.AddComponent<CharacterVisuals>();
        animation.leftArm = leftArm.transform;
        animation.rightArm = rightArm.transform;
        animation.leftLeg = leftLeg.transform;
        animation.rightLeg = rightLeg.transform;

        GameObject cameraObject = new GameObject("ThirdPersonCamera");
        Camera cam = cameraObject.AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.fieldOfView = 68;
        cam.nearClipPlane = 0.08f;
        cameraObject.AddComponent<AudioListener>();
        ThirdPersonCamera follow = cameraObject.AddComponent<ThirdPersonCamera>();
        follow.target = player.transform;
        player.AddComponent<ArcadeBlaster>();
        CharacterHealth playerHealth = player.AddComponent<CharacterHealth>();
        playerHealth.Initialize(0);
    }


    void BuildMotorcycles()
    {
        Material bikePaint = MakeMaterial("Motorcycle Racing Blue", new Color(0.035f, 0.32f, 0.85f), 0.65f);
        Material bikePaint2 = MakeMaterial("Motorcycle Racing Orange", new Color(0.95f, 0.22f, 0.045f), 0.6f);
        Material rubber = MakeMaterial("Tire Rubber", new Color(0.025f, 0.03f, 0.04f));
        Material chrome = MakeMaterial("Motorcycle Chrome", new Color(0.55f, 0.66f, 0.72f), 0.85f);
        Material lamp = MakeMaterial("Headlamp", new Color(0.6f, 0.95f, 1f), 0.1f, 1.5f);

        BuildMotorcycle("Moto Azul", new Vector3(-2.3f, 0.5f, -6.5f), bikePaint, rubber, chrome, lamp, true);
        BuildMotorcycle("Moto Naranja", new Vector3(4f, 0.5f, -6.5f), bikePaint2, rubber, chrome, lamp, false);
    }

    void BuildMotorcycle(string bikeName, Vector3 position, Material paint, Material rubber,
        Material chrome, Material lamp, bool playerCanRide)
    {
        GameObject bike = new GameObject(bikeName);
        bike.transform.position = position;
        Part(PrimitiveType.Cube, "Motorcycle Frame", bike.transform, new Vector3(0, 0.18f, 0),
            new Vector3(0.42f, 0.32f, 1.65f), chrome, false);
        Part(PrimitiveType.Cube, "Fuel Tank", bike.transform, new Vector3(0, 0.48f, 0.08f),
            new Vector3(0.72f, 0.48f, 0.78f), paint, false, new Vector3(-8, 0, 0));
        Part(PrimitiveType.Cube, "Seat", bike.transform, new Vector3(0, 0.66f, -0.52f),
            new Vector3(0.55f, 0.18f, 0.72f), darkMat, false);
        Part(PrimitiveType.Cube, "Front Fairing", bike.transform, new Vector3(0, 0.63f, 0.68f),
            new Vector3(0.7f, 0.56f, 0.35f), paint, false, new Vector3(-12, 0, 0));
        Part(PrimitiveType.Sphere, "Headlight", bike.transform, new Vector3(0, 0.67f, 0.88f),
            new Vector3(0.28f, 0.22f, 0.1f), lamp, false);
        Part(PrimitiveType.Cylinder, "Front Wheel", bike.transform, new Vector3(0, -0.08f, 0.82f),
            new Vector3(0.52f, 0.16f, 0.52f), rubber, false, new Vector3(90, 0, 0));
        Part(PrimitiveType.Cylinder, "Rear Wheel", bike.transform, new Vector3(0, -0.08f, -0.78f),
            new Vector3(0.52f, 0.16f, 0.52f), rubber, false, new Vector3(90, 0, 0));
        Part(PrimitiveType.Cube, "Handlebar", bike.transform, new Vector3(0, 0.98f, 0.56f),
            new Vector3(1.05f, 0.08f, 0.12f), chrome, false);
        Part(PrimitiveType.Cube, "Exhaust", bike.transform, new Vector3(0.31f, 0.12f, -0.5f),
            new Vector3(0.16f, 0.16f, 0.85f), chrome, false, new Vector3(0, 0, 8));

        if (playerCanRide)
        {
            MotorcycleController controller = bike.AddComponent<MotorcycleController>();
            controller.rider = playerTransform;
        }
        else
        {
            // The second bike is also rideable; the same rider can mount whichever is closest.
            MotorcycleController controller = bike.AddComponent<MotorcycleController>();
            controller.rider = playerTransform;
        }
    }

    void BuildTargets()
    {
        for (int i = 0; i < 7; i++)
        {
            float x = -15f + i * 5f;
            float z = 21f + (i % 2) * 3f;
            Part(PrimitiveType.Cylinder, "Target Stand", null, new Vector3(x, 0.6f, z),
                new Vector3(0.14f, 0.6f, 0.14f), metalMat);
            GameObject target = Part(PrimitiveType.Sphere, "Training Target", null,
                new Vector3(x, 1.45f, z), new Vector3(1.05f, 1.05f, 0.35f), targetMat);
            target.AddComponent<TargetDummy>();
            Part(PrimitiveType.Cube, "Target Center", target.transform, new Vector3(0, 0, 0.52f),
                new Vector3(0.24f, 0.24f, 0.08f), accentMat, false);
        }
    }

    void BuildUI()
    {
        hudCanvasObject = new GameObject("GameHUD");
        Canvas hudCanvas = hudCanvasObject.AddComponent<Canvas>();
        hudCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        hudCanvas.sortingOrder = 10;
        CanvasScaler hudScaler = hudCanvasObject.AddComponent<CanvasScaler>();
        hudScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        hudScaler.referenceResolution = new Vector2(1920, 1080);
        hudScaler.matchWidthOrHeight = 0.5f;
        hudCanvasObject.AddComponent<GraphicRaycaster>();
        hudCanvasObject.AddComponent<MobileHUD>().Build(hudCanvas);
        hudCanvasObject.SetActive(false);

        GameObject menuCanvasObject = new GameObject("MainMenuCanvas");
        Canvas menuCanvas = menuCanvasObject.AddComponent<Canvas>();
        menuCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        menuCanvas.sortingOrder = 20;
        CanvasScaler menuScaler = menuCanvasObject.AddComponent<CanvasScaler>();
        menuScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        menuScaler.referenceResolution = new Vector2(1920, 1080);
        menuCanvasObject.AddComponent<GraphicRaycaster>();
        mainMenu = menuCanvasObject.AddComponent<MainMenuUI>();
        mainMenu.Build(menuCanvas, this);
        matchManager = gameObject.AddComponent<MatchModeManager>();
        matchManager.player = playerTransform;
    }

    public void StartTraining()
    {
        if (mainMenu) mainMenu.Close();
        if (hudCanvasObject) hudCanvasObject.SetActive(true);
        if (playerTransform)
        {
            playerTransform.position = new Vector3(0, 1.05f, -7f);
            playerTransform.rotation = Quaternion.identity;
        }
    }

    public void StartDuel()
    {
        if (mainMenu) mainMenu.Close();
        if (hudCanvasObject) hudCanvasObject.SetActive(true);
        if (matchManager) matchManager.StartDuel();
    }
}
