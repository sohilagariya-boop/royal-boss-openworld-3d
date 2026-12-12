using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class RuntimeWorldBuilder : MonoBehaviour
{
    private CharacterController playerController;
    private Transform playerTransform;
    private Transform camTransform;
    private Text cashText;
    private Text statusText;
    private Light sunLight;

    private int cash = 50000;
    private float moveSpeed = 10f;
    private float turnSpeed = 90f;
    private float verticalInput = 0f;
    private float horizontalInput = 0f;
    private bool isNight = false;
    private int spawnedCars = 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoStartWorld()
    {
        GameObject root = new GameObject("@RoyalBossRuntime");
        root.AddComponent<RuntimeWorldBuilder>();
    }

    private void Start()
    {
        BuildLighting();
        BuildEnvironment();
        BuildMansion();
        BuildPlayer();
        BuildMobileUI();
    }

    private void Update()
    {
        if (playerController == null) return;

        float h = horizontalInput != 0f ? horizontalInput : Input.GetAxis("Horizontal");
        float v = verticalInput != 0f ? verticalInput : Input.GetAxis("Vertical");

        playerTransform.Rotate(0f, h * turnSpeed * Time.deltaTime, 0f);
        Vector3 move = playerTransform.forward * (v * moveSpeed);
        move.y = -9.8f;
        playerController.Move(move * Time.deltaTime);

        if (camTransform != null)
        {
            Vector3 targetPos = playerTransform.position - playerTransform.forward * 7f + Vector3.up * 3.5f;
            camTransform.position = Vector3.Lerp(camTransform.position, targetPos, Time.deltaTime * 6f);
            camTransform.LookAt(playerTransform.position + Vector3.up * 1.5f);
        }
    }

    private void BuildLighting()
    {
        GameObject lightObj = new GameObject("SunLight");
        sunLight = lightObj.AddComponent<Light>();
        sunLight.type = LightType.Directional;
        sunLight.intensity = 1.2f;
        sunLight.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }

    private void BuildEnvironment()
    {
        // Island Ground
        CreateBox("Ground", new Vector3(0f, -0.5f, 0f), new Vector3(160f, 1f, 160f), new Color(0.2f, 0.55f, 0.25f));
        // Main Highway
        CreateBox("MainRoad", new Vector3(0f, 0.02f, 0f), new Vector3(12f, 0.05f, 140f), new Color(0.18f, 0.18f, 0.2f));
        // Cross Road
        CreateBox("CrossRoad", new Vector3(0f, 0.03f, 20f), new Vector3(140f, 0.05f, 12f), new Color(0.18f, 0.18f, 0.2f));

        // City Buildings
        CreateBox("Tower_1", new Vector3(-25f, 10f, 35f), new Vector3(12f, 20f, 12f), new Color(0.35f, 0.4f, 0.5f));
        CreateBox("Tower_2", new Vector3(25f, 14f, 40f), new Vector3(14f, 28f, 14f), new Color(0.45f, 0.45f, 0.55f));
        CreateBox("Tower_3", new Vector3(-28f, 8f, -15f), new Vector3(10f, 16f, 10f), new Color(0.5f, 0.42f, 0.35f));
    }

    private void BuildMansion()
    {
        // Royal Mansion Base
        CreateBox("RoyalMansion_Main", new Vector3(26f, 4f, -10f), new Vector3(22f, 8f, 16f), new Color(0.92f, 0.88f, 0.78f));
        CreateBox("RoyalMansion_Roof", new Vector3(26f, 8.5f, -10f), new Vector3(24f, 1f, 18f), new Color(0.75f, 0.58f, 0.15f));
        // Swimming Pool
        CreateBox("MansionPool", new Vector3(26f, 0.05f, 6f), new Vector3(14f, 0.1f, 8f), new Color(0.1f, 0.65f, 0.95f));
    }

    private void BuildPlayer()
    {
        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(0f, 1.2f, -10f);
        playerController = player.AddComponent<CharacterController>();
        playerController.height = 2f;
        playerController.radius = 0.5f;
        playerTransform = player.transform;

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.transform.SetParent(playerTransform);
        body.transform.localPosition = Vector3.zero;
        Destroy(body.GetComponent<Collider>());
        body.GetComponent<Renderer>().material.color = new Color(0.15f, 0.2f, 0.85f);

        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            mainCam = camObj.AddComponent<Camera>();
        }
        camTransform = mainCam.transform;
    }

    private void BuildMobileUI()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        GameObject canvasObj = new GameObject("HUDCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        canvasObj.AddComponent<GraphicRaycaster>();

        cashText = CreateLabel(canvasObj.transform, "CashText", "CASH: $50,000", new Vector2(20f, -20f), new Vector2(360f, 50f), new Vector2(0f, 1f), 28);
        statusText = CreateLabel(canvasObj.transform, "StatusText", "Royal Boss 3D - Sandbox", new Vector2(20f, -70f), new Vector2(450f, 40f), new Vector2(0f, 1f), 20);

        // Movement Buttons (Bottom Left)
        CreateHoldButton(canvasObj.transform, "UP", new Vector2(140f, 190f), new Vector2(90f, 70f), () => verticalInput = 1f, () => verticalInput = 0f);
        CreateHoldButton(canvasObj.transform, "DOWN", new Vector2(140f, 40f), new Vector2(90f, 70f), () => verticalInput = -1f, () => verticalInput = 0f);
        CreateHoldButton(canvasObj.transform, "LEFT", new Vector2(40f, 115f), new Vector2(90f, 70f), () => horizontalInput = -1f, () => horizontalInput = 0f);
        CreateHoldButton(canvasObj.transform, "RIGHT", new Vector2(240f, 115f), new Vector2(90f, 70f), () => horizontalInput = 1f, () => horizontalInput = 0f);

        // Action Buttons (Bottom Right)
        CreateClickButton(canvasObj.transform, "SPAWN CAR", new Vector2(-130f, 190f), new Vector2(180f, 65f), SpawnCar);
        CreateClickButton(canvasObj.transform, "DAY / NIGHT", new Vector2(-130f, 115f), new Vector2(180f, 65f), ToggleDayNight);
        CreateClickButton(canvasObj.transform, "+$10,000", new Vector2(-130f, 40f), new Vector2(180f, 65f), AddBonusCash);
    }

    private void SpawnCar()
    {
        spawnedCars++;
        Vector3 pos = playerTransform.position + playerTransform.forward * 6f + Vector3.up * 0.6f;
        GameObject car = CreateBox("SuperCar_" + spawnedCars, pos, new Vector3(2.2f, 1f, 4.5f), new Color(0.85f, 0.1f, 0.15f));
        CreateBox("CarTop_" + spawnedCars, pos + new Vector3(0f, 0.7f, -0.2f), new Vector3(1.8f, 0.6f, 2.2f), new Color(0.15f, 0.15f, 0.2f)).transform.SetParent(car.transform);
        statusText.text = "Spawned SuperCar #" + spawnedCars;
    }

    private void ToggleDayNight()
    {
        isNight = !isNight;
        if (sunLight != null)
        {
            sunLight.intensity = isNight ? 0.25f : 1.2f;
            sunLight.color = isNight ? new Color(0.4f, 0.5f, 0.85f) : Color.white;
        }
        statusText.text = isNight ? "Mode: Night" : "Mode: Day";
    }

    private void AddBonusCash()
    {
        cash += 10000;
        cashText.text = "CASH: $" + cash.ToString("N0");
        statusText.text = "Mansion Bonus Collected!";
    }

    private GameObject CreateBox(string name, Vector3 pos, Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.position = pos;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().material.color = color;
        return obj;
    }

    private Text CreateLabel(Transform parent, string name, string content, Vector2 anchoredPos, Vector2 size, Vector2 anchor, int fontSize)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        Text txt = obj.AddComponent<Text>();
        txt.text = content;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = fontSize;
        txt.color = Color.white;
        return txt;
    }

    private void CreateClickButton(Transform parent, string label, Vector2 anchoredPos, Vector2 size, UnityEngine.Events.UnityAction onClick)
    {
        GameObject btnObj = CreateBaseButton(parent, label, anchoredPos, size, new Vector2(1f, 0f));
        btnObj.GetComponent<Button>().onClick.AddListener(onClick);
    }

    private void CreateHoldButton(Transform parent, string label, Vector2 anchoredPos, Vector2 size, System.Action onDown, System.Action onUp)
    {
        GameObject btnObj = CreateBaseButton(parent, label, anchoredPos, size, new Vector2(0f, 0f));
        EventTrigger trigger = btnObj.AddComponent<EventTrigger>();

        EventTrigger.Entry downEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
        downEntry.callback.AddListener(_ => onDown());
        trigger.triggers.Add(downEntry);

        EventTrigger.Entry upEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
        upEntry.callback.AddListener(_ => onUp());
        trigger.triggers.Add(upEntry);
    }

    private GameObject CreateBaseButton(Transform parent, string label, Vector2 anchoredPos, Vector2 size, Vector2 anchor)
    {
        GameObject btnObj = new GameObject("Btn_" + label);
        btnObj.transform.SetParent(parent, false);
        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        Image img = btnObj.AddComponent<Image>();
        img.color = new Color(0.1f, 0.1f, 0.15f, 0.8f);
        btnObj.AddComponent<Button>();

        GameObject txtObj = new GameObject("Text");
        txtObj.transform.SetParent(btnObj.transform, false);
        RectTransform txtRt = txtObj.AddComponent<RectTransform>();
        txtRt.anchorMin = Vector2.zero;
        txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = Vector2.zero;
        txtRt.offsetMax = Vector2.zero;

        Text txt = txtObj.AddComponent<Text>();
        txt.text = label;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 20;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;

        return btnObj;
    }
}
