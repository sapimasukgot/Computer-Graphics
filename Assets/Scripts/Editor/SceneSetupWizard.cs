using System;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public static class SceneSetupWizard
{
    [MenuItem("Kompgraf/Build Tree Simulation Scene")]
    public static void BuildScene()
    {
        SetupCamera();
        SetupLighting();
        GameObject groundPlane = SetupGround();
        GameObject soilPlot = SetupSoilPlot();
        GameObject treeRoot = SetupTree();
        ParticleSystem plantParticle = CreateParticleEffect("PlantParticles", new Vector3(0f, 0.2f, 0f), new Color(0.31f, 0.2f, 0.18f), 15);
        ParticleSystem waterParticle = CreateParticleEffect("WaterParticles", new Vector3(0f, 2.5f, 0f), new Color(0.31f, 0.76f, 0.97f), 25);
        ParticleSystem chopParticle = CreateParticleEffect("ChopParticles", new Vector3(0f, 0.5f, 0f), new Color(0.55f, 0.43f, 0.39f), 30);

        SetupUI(out Canvas canvas, out Button primaryBtn, out TMP_Text primaryBtnText, out Button axeBtn, out TMP_Text growthText, out GameObject creditsPanel, out Button creditsOpenBtn, out Button creditsCloseBtn, out TMP_Text teamText, out Button exitBtn);

        FixEventSystemInputModule();

        SetupGameManager(primaryBtn, primaryBtnText, axeBtn, growthText, creditsPanel, creditsOpenBtn, creditsCloseBtn, teamText, exitBtn, treeRoot.transform, plantParticle, waterParticle, chopParticle);

        EditorUtility.DisplayDialog("Kompgraf Setup", "Tree Simulation Scene built successfully! Press Play to test.", "OK");
    }

    [MenuItem("Kompgraf/Fix EventSystem Input Module")]
    public static void FixEventSystemInputModule()
    {
        EventSystem es = UnityEngine.Object.FindAnyObjectByType<EventSystem>();
        if (es == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            es = esObj.AddComponent<EventSystem>();
        }

        StandaloneInputModule legacyModule = es.GetComponent<StandaloneInputModule>();
        if (legacyModule != null)
        {
            UnityEngine.Object.DestroyImmediate(legacyModule);
        }

        Type newModuleType = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (newModuleType != null && es.GetComponent(newModuleType) == null)
        {
            es.gameObject.AddComponent(newModuleType);
        }
    }

    private static void SetupCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            cam = camObj.AddComponent<Camera>();
            camObj.tag = "MainCamera";
            camObj.AddComponent<AudioListener>();
        }

        cam.transform.position = new Vector3(0f, 4.5f, -6.5f);
        cam.transform.rotation = Quaternion.Euler(30f, 0f, 0f);
        cam.orthographic = false;
        cam.fieldOfView = 60f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.47f, 0.65f, 0.73f);
    }

    private static void SetupLighting()
    {
        Light[] lights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
        Light dirLight = null;

        for (int i = 0; i < lights.Length; i++)
        {
            if (lights[i].type == LightType.Directional)
            {
                dirLight = lights[i];
                break;
            }
        }

        if (dirLight == null)
        {
            GameObject lightObj = new GameObject("Directional Light");
            dirLight = lightObj.AddComponent<Light>();
            dirLight.type = LightType.Directional;
        }

        dirLight.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        dirLight.color = new Color(1f, 0.96f, 0.9f);
        dirLight.intensity = 1.2f;
        dirLight.shadows = LightShadows.Soft;
    }

    private static GameObject SetupGround()
    {
        GameObject ground = GameObject.Find("GroundPlane");
        if (ground == null)
        {
            ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "GroundPlane";
        }

        ground.transform.position = new Vector3(0f, -0.05f, 0f);
        ground.transform.localScale = new Vector3(5f, 1f, 5f);
        AssignColor(ground, new Color(0.35f, 0.49f, 0.27f));
        return ground;
    }

    private static GameObject SetupSoilPlot()
    {
        GameObject soil = GameObject.Find("SoilPlot");
        if (soil == null)
        {
            soil = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            soil.name = "SoilPlot";
        }

        soil.transform.position = new Vector3(0f, 0.05f, 0f);
        soil.transform.localScale = new Vector3(2.8f, 0.1f, 2.8f);
        AssignColor(soil, new Color(0.24f, 0.15f, 0.14f));
        return soil;
    }

    private static GameObject SetupTree()
    {
        GameObject treeRoot = GameObject.Find("TreeRoot");
        if (treeRoot == null)
        {
            treeRoot = new GameObject("TreeRoot");
        }

        while (treeRoot.transform.childCount > 0)
        {
            UnityEngine.Object.DestroyImmediate(treeRoot.transform.GetChild(0).gameObject);
        }

        treeRoot.transform.position = new Vector3(0f, 0.1f, 0f);

        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Trunk";
        trunk.transform.SetParent(treeRoot.transform);
        trunk.transform.localPosition = new Vector3(0f, 0.75f, 0f);
        trunk.transform.localScale = new Vector3(0.35f, 0.75f, 0.35f);
        AssignColor(trunk, new Color(0.36f, 0.25f, 0.22f));

        GameObject foliageBase = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        foliageBase.name = "FoliageBase";
        foliageBase.transform.SetParent(treeRoot.transform);
        foliageBase.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        foliageBase.transform.localScale = new Vector3(1.4f, 1.1f, 1.4f);
        AssignColor(foliageBase, new Color(0.18f, 0.49f, 0.2f));

        GameObject foliageTop = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        foliageTop.name = "FoliageTop";
        foliageTop.transform.SetParent(treeRoot.transform);
        foliageTop.transform.localPosition = new Vector3(0f, 2.3f, 0f);
        foliageTop.transform.localScale = new Vector3(1.0f, 0.9f, 1.0f);
        AssignColor(foliageTop, new Color(0.22f, 0.56f, 0.24f));

        treeRoot.transform.localScale = Vector3.zero;
        treeRoot.SetActive(false);
        return treeRoot;
    }

    private static ParticleSystem CreateParticleEffect(string name, Vector3 pos, Color color, int burstCount)
    {
        GameObject obj = GameObject.Find(name);
        if (obj == null)
        {
            obj = new GameObject(name);
        }

        obj.transform.position = pos;
        ParticleSystem ps = obj.GetComponent<ParticleSystem>();
        if (ps == null)
        {
            ps = obj.AddComponent<ParticleSystem>();
        }

        var main = ps.main;
        main.duration = 0.5f;
        main.loop = false;
        main.startLifetime = 0.5f;
        main.startSpeed = 2f;
        main.startSize = 0.15f;
        main.startColor = color;
        main.playOnAwake = false;

        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, burstCount) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.3f;

        return ps;
    }

    private static void SetupUI(out Canvas canvas, out Button primaryBtn, out TMP_Text primaryBtnText, out Button axeBtn, out TMP_Text growthText, out GameObject creditsPanel, out Button creditsOpenBtn, out Button creditsCloseBtn, out TMP_Text teamText, out Button exitBtn)
    {
        GameObject canvasObj = GameObject.Find("Canvas");
        if (canvasObj == null)
        {
            canvasObj = new GameObject("Canvas");
        }

        while (canvasObj.transform.childCount > 0)
        {
            UnityEngine.Object.DestroyImmediate(canvasObj.transform.GetChild(0).gameObject);
        }

        canvas = canvasObj.GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = canvasObj.AddComponent<Canvas>();
        }
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
        if (scaler == null)
        {
            scaler = canvasObj.AddComponent<CanvasScaler>();
        }
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        if (canvasObj.GetComponent<GraphicRaycaster>() == null)
        {
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        GameObject topBar = new GameObject("TopBar", typeof(RectTransform));
        topBar.transform.SetParent(canvasObj.transform, false);
        RectTransform topRt = topBar.GetComponent<RectTransform>();
        topRt.anchorMin = new Vector2(0f, 1f);
        topRt.anchorMax = new Vector2(1f, 1f);
        topRt.pivot = new Vector2(0.5f, 1f);
        topRt.anchoredPosition = new Vector2(0f, 0f);
        topRt.sizeDelta = new Vector2(-80f, 90f);

        GameObject titleObj = new GameObject("TitleText", typeof(RectTransform));
        titleObj.transform.SetParent(topBar.transform, false);
        RectTransform titleRt = titleObj.GetComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0f, 0.5f);
        titleRt.anchorMax = new Vector2(0f, 0.5f);
        titleRt.pivot = new Vector2(0f, 0.5f);
        titleRt.anchoredPosition = new Vector2(0f, 0f);
        titleRt.sizeDelta = new Vector2(400f, 50f);
        TMP_Text titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = "Tree Planting Simulation";
        titleText.fontSize = 28;
        titleText.fontStyle = FontStyles.Bold;
        titleText.color = Color.white;

        GameObject growthObj = new GameObject("GrowthProgressText", typeof(RectTransform));
        growthObj.transform.SetParent(topBar.transform, false);
        RectTransform growthRt = growthObj.GetComponent<RectTransform>();
        growthRt.anchorMin = new Vector2(0.5f, 0.5f);
        growthRt.anchorMax = new Vector2(0.5f, 0.5f);
        growthRt.pivot = new Vector2(0.5f, 0.5f);
        growthRt.anchoredPosition = new Vector2(0f, 0f);
        growthRt.sizeDelta = new Vector2(450f, 45f);
        growthText = growthObj.AddComponent<TextMeshProUGUI>();
        growthText.text = "Stage: Empty Plot (0/3)";
        growthText.fontSize = 22;
        growthText.alignment = TextAlignmentOptions.Center;
        growthText.color = new Color(0.78f, 0.9f, 0.78f);

        creditsOpenBtn = CreateUIButton(topBar.transform, "CreditsButton", "Credits", new Vector2(1f, 0.5f), new Vector2(-160f, 0f), new Vector2(130f, 48f), new Color(0.22f, 0.28f, 0.31f));
        exitBtn = CreateUIButton(topBar.transform, "ExitButton", "Exit", new Vector2(1f, 0.5f), new Vector2(-20f, 0f), new Vector2(120f, 48f), new Color(0.33f, 0.43f, 0.48f));

        GameObject dock = new GameObject("BottomActionDock", typeof(RectTransform));
        dock.transform.SetParent(canvasObj.transform, false);
        RectTransform dockRt = dock.GetComponent<RectTransform>();
        dockRt.anchorMin = new Vector2(0.5f, 0f);
        dockRt.anchorMax = new Vector2(0.5f, 0f);
        dockRt.pivot = new Vector2(0.5f, 0f);
        dockRt.anchoredPosition = new Vector2(0f, 60f);
        dockRt.sizeDelta = new Vector2(460f, 90f);

        HorizontalLayoutGroup hlg = dock.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 24f;
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.childControlWidth = false;
        hlg.childControlHeight = false;

        primaryBtn = CreateUIButton(dock.transform, "PrimaryActionButton", "Seed", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(200f, 64f), new Color(0.18f, 0.49f, 0.2f));
        primaryBtnText = primaryBtn.GetComponentInChildren<TMP_Text>();

        axeBtn = CreateUIButton(dock.transform, "AxeActionButton", "Axe", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(200f, 64f), new Color(0.78f, 0.16f, 0.16f));
        axeBtn.interactable = false;

        creditsPanel = new GameObject("CreditsPanel", typeof(RectTransform));
        creditsPanel.transform.SetParent(canvasObj.transform, false);
        RectTransform cpRt = creditsPanel.GetComponent<RectTransform>();
        cpRt.anchorMin = Vector2.zero;
        cpRt.anchorMax = Vector2.one;
        cpRt.sizeDelta = Vector2.zero;
        Image cpBg = creditsPanel.AddComponent<Image>();
        cpBg.color = new Color(0f, 0f, 0f, 0.75f);

        GameObject modal = new GameObject("ModalContainer", typeof(RectTransform));
        modal.transform.SetParent(creditsPanel.transform, false);
        RectTransform modalRt = modal.GetComponent<RectTransform>();
        modalRt.anchorMin = new Vector2(0.5f, 0.5f);
        modalRt.anchorMax = new Vector2(0.5f, 0.5f);
        modalRt.pivot = new Vector2(0.5f, 0.5f);
        modalRt.sizeDelta = new Vector2(640f, 520f);
        Image modalBg = modal.AddComponent<Image>();
        modalBg.color = new Color(0.12f, 0.16f, 0.23f);

        GameObject modalTitleObj = new GameObject("ModalTitle", typeof(RectTransform));
        modalTitleObj.transform.SetParent(modal.transform, false);
        RectTransform mtRt = modalTitleObj.GetComponent<RectTransform>();
        mtRt.anchoredPosition = new Vector2(0f, 210f);
        mtRt.sizeDelta = new Vector2(560f, 50f);
        TMP_Text modalTitle = modalTitleObj.AddComponent<TextMeshProUGUI>();
        modalTitle.text = "Project Credits";
        modalTitle.fontSize = 26;
        modalTitle.fontStyle = FontStyles.Bold;
        modalTitle.alignment = TextAlignmentOptions.Center;
        modalTitle.color = Color.white;

        GameObject teamObj = new GameObject("TeamListText", typeof(RectTransform));
        teamObj.transform.SetParent(modal.transform, false);
        RectTransform teamRt = teamObj.GetComponent<RectTransform>();
        teamRt.anchoredPosition = new Vector2(0f, 15f);
        teamRt.sizeDelta = new Vector2(540f, 280f);
        teamText = teamObj.AddComponent<TextMeshProUGUI>();
        teamText.fontSize = 20;
        teamText.lineSpacing = 15f;
        teamText.alignment = TextAlignmentOptions.TopLeft;
        teamText.color = new Color(0.89f, 0.92f, 0.94f);

        creditsCloseBtn = CreateUIButton(modal.transform, "CreditsCloseButton", "Close", new Vector2(0.5f, 0.5f), new Vector2(0f, -200f), new Vector2(180f, 48f), new Color(0.28f, 0.33f, 0.41f));

        creditsPanel.SetActive(false);
    }

    private static Button CreateUIButton(Transform parent, string name, string label, Vector2 anchor, Vector2 pos, Vector2 size, Color bgColor)
    {
        GameObject btnObj = new GameObject(name, typeof(RectTransform));
        btnObj.transform.SetParent(parent, false);
        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = btnObj.AddComponent<Image>();
        img.color = bgColor;

        Button btn = btnObj.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = bgColor;
        cb.highlightedColor = bgColor * 1.15f;
        cb.pressedColor = bgColor * 0.85f;
        cb.disabledColor = new Color(0.47f, 0.56f, 0.61f);
        btn.colors = cb;

        GameObject textObj = new GameObject("Text", typeof(RectTransform));
        textObj.transform.SetParent(btnObj.transform, false);
        RectTransform trt = textObj.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.sizeDelta = Vector2.zero;

        TMP_Text tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 22;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;

        return btn;
    }

    private static void SetupGameManager(Button primaryBtn, TMP_Text primaryBtnText, Button axeBtn, TMP_Text growthText, GameObject creditsPanel, Button creditsOpenBtn, Button creditsCloseBtn, TMP_Text teamText, Button exitBtn, Transform treeRoot, ParticleSystem plantPs, ParticleSystem waterPs, ParticleSystem chopPs)
    {
        GameObject gmObj = GameObject.Find("GameManager");
        if (gmObj == null)
        {
            gmObj = new GameObject("GameManager");
        }

        TreeSimulationManager simMgr = gmObj.GetComponent<TreeSimulationManager>();
        if (simMgr == null)
        {
            simMgr = gmObj.AddComponent<TreeSimulationManager>();
        }

        UIManager uiMgr = gmObj.GetComponent<UIManager>();
        if (uiMgr == null)
        {
            uiMgr = gmObj.AddComponent<UIManager>();
        }

        SerializedObject uiSo = new SerializedObject(uiMgr);
        uiSo.FindProperty("primaryActionButton").objectReferenceValue = primaryBtn;
        uiSo.FindProperty("primaryActionButtonText").objectReferenceValue = primaryBtnText;
        uiSo.FindProperty("axeActionButton").objectReferenceValue = axeBtn;
        uiSo.FindProperty("growthProgressText").objectReferenceValue = growthText;
        uiSo.FindProperty("creditsPanel").objectReferenceValue = creditsPanel;
        uiSo.FindProperty("creditsOpenButton").objectReferenceValue = creditsOpenBtn;
        uiSo.FindProperty("creditsCloseButton").objectReferenceValue = creditsCloseBtn;
        uiSo.FindProperty("teamListText").objectReferenceValue = teamText;
        uiSo.FindProperty("exitButton").objectReferenceValue = exitBtn;
        uiSo.ApplyModifiedProperties();

        SerializedObject simSo = new SerializedObject(simMgr);
        simSo.FindProperty("uiManager").objectReferenceValue = uiMgr;
        simSo.FindProperty("primaryActionButton").objectReferenceValue = primaryBtn;
        simSo.FindProperty("axeActionButton").objectReferenceValue = axeBtn;
        simSo.FindProperty("treeRoot").objectReferenceValue = treeRoot;
        simSo.FindProperty("plantParticle").objectReferenceValue = plantPs;
        simSo.FindProperty("waterParticle").objectReferenceValue = waterPs;
        simSo.FindProperty("chopParticle").objectReferenceValue = chopPs;
        simSo.ApplyModifiedProperties();
    }

    private static void AssignColor(GameObject obj, Color color)
    {
        Renderer rend = obj.GetComponent<Renderer>();
        if (rend == null)
        {
            return;
        }

        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.color = color;
        rend.sharedMaterial = mat;
    }
}
