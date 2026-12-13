using UnityEngine;
using UnityEngine.UI;

public class GameBootstrap : MonoBehaviour
{
    void Start()
    {
        Application.targetFrameRate = 60;
        BuildWorld();
        BuildPlayer();
        BuildTargets();
        BuildUI();
    }

    void BuildWorld()
    {
        RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.64f);
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "TrainingGround";
        ground.transform.localScale = new Vector3(8, 1, 8);
        ground.GetComponent<Renderer>().material.color = new Color(0.22f, 0.29f, 0.24f);

        var light = new GameObject("Sun").AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        light.transform.rotation = Quaternion.Euler(48, -32, 0);

        for (int i = 0; i < 8; i++)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "TrainingCover";
            wall.transform.position = new Vector3((i % 4) * 7 - 10, 1, 12 + (i / 4) * 9);
            wall.transform.localScale = new Vector3(3, 2, 1);
            wall.GetComponent<Renderer>().material.color = new Color(0.35f, 0.38f, 0.42f);
        }
    }

    void BuildPlayer()
    {
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0, 1, -5);
        player.GetComponent<Collider>().enabled = false;
        var controller = player.AddComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.42f;
        player.AddComponent<PlayerMotor>();

        var cameraObject = new GameObject("ThirdPersonCamera");
        var cam = cameraObject.AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.fieldOfView = 68;
        cameraObject.AddComponent<AudioListener>();
        var follow = cameraObject.AddComponent<ThirdPersonCamera>();
        follow.target = player.transform;
        player.AddComponent<ArcadeBlaster>();
    }

    void BuildTargets()
    {
        for (int i = 0; i < 6; i++)
        {
            var target = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            target.name = "TrainingTarget";
            target.transform.position = new Vector3(-9 + i * 3.6f, 1.1f, 13 + (i % 2) * 4);
            target.transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
            target.GetComponent<Renderer>().material.color = new Color(0.9f, 0.55f, 0.12f);
            target.AddComponent<TargetDummy>();
        }
    }

    void BuildUI()
    {
        var canvasObject = new GameObject("GameHUD");
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.AddComponent<GraphicRaycaster>();

        var labelObject = new GameObject("TrainingLabel");
        labelObject.transform.SetParent(canvasObject.transform, false);
        var label = labelObject.AddComponent<Text>();
        label.text = "ZONA DE ENTRENAMIENTO  •  DEMO JUGABLE";
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.fontSize = 22;
        label.color = Color.white;
        label.alignment = TextAnchor.UpperCenter;
        var rect = label.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(0.5f, 1);
        rect.anchoredPosition = new Vector2(0, -18);
        rect.sizeDelta = new Vector2(0, 40);

        var hintObject = new GameObject("ControlsHint");
        hintObject.transform.SetParent(canvasObject.transform, false);
        var hint = hintObject.AddComponent<Text>();
        hint.text = "PC: WASD + mouse • Espacio: saltar • Shift: correr • Click: pulso de energía";
        hint.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        hint.fontSize = 16;
        hint.color = Color.white;
        hint.alignment = TextAnchor.LowerCenter;
        var hintRect = hint.GetComponent<RectTransform>();
        hintRect.anchorMin = new Vector2(0, 0);
        hintRect.anchorMax = new Vector2(1, 0);
        hintRect.pivot = new Vector2(0.5f, 0);
        hintRect.anchoredPosition = new Vector2(0, 18);
        hintRect.sizeDelta = new Vector2(0, 36);
    }
}
