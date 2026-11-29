using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.IO;

public static class IslandSurvivorSetup
{
    [MenuItem("Tools/Island Survivor/Create Demo Scene")]
    public static void CreateScene()
    {
        EnsureFolder("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Material groundMat = MakeMat("Island Grass", new Color(0.22f, 0.48f, 0.25f));
        Material waterMat = MakeMat("Ocean", new Color(0.05f, 0.28f, 0.48f));
        Material playerMat = MakeMat("Player Blue", new Color(0.1f, 0.55f, 0.95f));
        Material botMat = MakeMat("Bot Coral", new Color(0.95f, 0.35f, 0.22f));
        Material pickupMat = MakeMat("Supply Gold", new Color(1f, 0.78f, 0.12f));
        Material zoneMat = MakeMat("Safe Zone", new Color(0.1f, 0.8f, 1f, 0.25f));

        GameObject ocean = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ocean.name = "Ocean Base";
        ocean.transform.localScale = new Vector3(22, 1, 22);
        ocean.GetComponent<Renderer>().sharedMaterial = waterMat;

        GameObject island = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        island.name = "Island";
        island.transform.position = new Vector3(0, -0.8f, 0);
        island.transform.localScale = new Vector3(125, 1.5f, 125);
        island.GetComponent<Renderer>().sharedMaterial = groundMat;

        for (int i = 0; i < 18; i++)
        {
            Vector2 p = Random.insideUnitCircle * 48f;
            GameObject hill = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hill.name = "Island Hill";
            hill.transform.position = new Vector3(p.x, Random.Range(-0.2f, 1.5f), p.y);
            hill.transform.localScale = new Vector3(Random.Range(5, 13), Random.Range(2, 5), Random.Range(5, 13));
            hill.GetComponent<Renderer>().sharedMaterial = groundMat;
        }

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0, 2, 0);
        DestroyImmediate(player.GetComponent<CapsuleCollider>());
        var cc = player.AddComponent<CharacterController>();
        cc.height = 2f; cc.radius = 0.45f; cc.center = new Vector3(0, 1, 0);
        player.GetComponent<Renderer>().sharedMaterial = playerMat;
        var pc = player.AddComponent<PlayerController>();
        var hp = player.AddComponent<Health>(); hp.isPlayer = true;
        var blaster = player.AddComponent<Blaster>();

        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject c = new GameObject("Main Camera");
            cam = c.AddComponent<Camera>();
            c.tag = "MainCamera";
        }
        var follow = cam.gameObject.AddComponent<ThirdPersonCamera>();
        follow.target = player.transform;
        pc.cameraTransform = cam.transform;
        blaster.aimCamera = cam;

        for (int i = 0; i < 7; i++)
        {
            Vector2 p = Random.insideUnitCircle * 35f;
            GameObject bot = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            bot.name = "Training Bot " + (i + 1);
            bot.transform.position = new Vector3(p.x, 1, p.y);
            DestroyImmediate(bot.GetComponent<CapsuleCollider>());
            var botCC = bot.AddComponent<CharacterController>();
            botCC.height = 2f; botCC.radius = 0.45f; botCC.center = new Vector3(0, 1, 0);
            bot.GetComponent<Renderer>().sharedMaterial = botMat;
            bot.AddComponent<Health>();
            var ai = bot.AddComponent<BotAI>();
            ai.target = player.transform;
        }

        for (int i = 0; i < 10; i++)
        {
            Vector2 p = Random.insideUnitCircle * 42f;
            GameObject supply = GameObject.CreatePrimitive(PrimitiveType.Cube);
            supply.name = "Supply";
            supply.transform.position = new Vector3(p.x, 0.8f, p.y);
            supply.transform.localScale = Vector3.one * 0.8f;
            supply.GetComponent<Renderer>().sharedMaterial = pickupMat;
            supply.GetComponent<BoxCollider>().isTrigger = true;
            Rigidbody rb = supply.AddComponent<Rigidbody>(); rb.isKinematic = true;
            supply.AddComponent<SupplyPickup>();
        }

        GameObject zone = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        zone.name = "Safe Zone Visual";
        zone.transform.position = new Vector3(0, 0.08f, 0);
        zone.transform.localScale = new Vector3(150, 0.02f, 150);
        zone.GetComponent<Renderer>().sharedMaterial = zoneMat;
        zone.GetComponent<Collider>().enabled = false;
        var safe = zone.AddComponent<SafeZone>();
        safe.center = player.transform;
        safe.startRadius = 75; safe.endRadius = 12;

        CreateHUD(player, blaster);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/IslandSurvivorDemo.unity");
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Island Survivor", "Demo scene created! Press Play to test. Founder: SereyVuth", "Great");
    }

    static void CreateHUD(GameObject player, Blaster blaster)
    {
        GameObject canvasGO = new GameObject("Game HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        if (Object.FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        GameObject hudGO = new GameObject("HUD Controller");
        GameHUD hud = hudGO.AddComponent<GameHUD>();
        hud.player = player.GetComponent<PlayerController>();
        hud.blaster = blaster;

        Text title = MakeText(canvasGO.transform, "ISLAND SURVIVOR", 34, TextAnchor.UpperLeft);
        title.rectTransform.anchorMin = new Vector2(0.03f, 0.88f);
        title.rectTransform.anchorMax = new Vector2(0.45f, 0.98f);
        title.text = "ISLAND SURVIVOR";

        Text founder = MakeText(canvasGO.transform, "Founder: SereyVuth", 24, TextAnchor.UpperLeft);
        founder.rectTransform.anchorMin = new Vector2(0.03f, 0.83f);
        founder.rectTransform.anchorMax = new Vector2(0.45f, 0.89f);
        founder.text = "Founder: SereyVuth";
        hud.founderText = founder;

        Text status = MakeText(canvasGO.transform, "Status", 23, TextAnchor.MiddleCenter);
        status.rectTransform.anchorMin = new Vector2(0.25f, 0.91f);
        status.rectTransform.anchorMax = new Vector2(0.75f, 0.99f);
        status.text = "SURVIVE  •  COLLECT  •  STAY IN THE ZONE";
        hud.statusText = status;

        GameObject pad = MakeUIBox(canvasGO.transform, "MOVE", new Vector2(0.12f, 0.16f), new Vector2(0.18f, 0.24f));
        pad.AddComponent<TouchMovePad>().player = player.GetComponent<PlayerController>();
        MakeButton(canvasGO.transform, "JUMP", new Vector2(0.86f, 0.16f), new Vector2(0.10f, 0.11f), hud.JumpButton);
        MakeButton(canvasGO.transform, "TAG", new Vector2(0.91f, 0.31f), new Vector2(0.12f, 0.13f), hud.FireButton);
    }

    static Text MakeText(Transform parent, string name, int size, TextAnchor anchor)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        Text t = go.GetComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        t.fontSize = size; t.alignment = anchor; t.color = Color.white;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    static GameObject MakeUIBox(Transform parent, string label, Vector2 anchor, Vector2 size)
    {
        GameObject go = new GameObject(label + " Pad", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor; rt.anchorMax = anchor; rt.sizeDelta = new Vector2(160, 160);
        Image img = go.GetComponent<Image>(); img.color = new Color(1, 1, 1, 0.22f);
        Text t = MakeText(go.transform, "Label", 22, TextAnchor.MiddleCenter);
        t.rectTransform.anchorMin = Vector2.zero; t.rectTransform.anchorMax = Vector2.one;
        t.text = label;
        return go;
    }

    static void MakeButton(Transform parent, string label, Vector2 anchor, Vector2 size, UnityEngine.Events.UnityAction action)
    {
        GameObject go = new GameObject(label + " Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor; rt.anchorMax = anchor; rt.sizeDelta = new Vector2(150, 100);
        go.GetComponent<Image>().color = new Color(0.05f, 0.5f, 0.9f, 0.65f);
        Button b = go.GetComponent<Button>(); b.onClick.AddListener(action);
        Text t = MakeText(go.transform, "Label", 24, TextAnchor.MiddleCenter);
        t.rectTransform.anchorMin = Vector2.zero; t.rectTransform.anchorMax = Vector2.one;
        t.text = label;
    }

    static Material MakeMat(string name, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material m = new Material(shader); m.name = name; m.color = color;
        return m;
    }

    static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            string folder = Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, folder);
        }
    }
}
