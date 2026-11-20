using System;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public static class SceneSetupWizard
{
    [MenuItem("Kompgraf/Build Stage 1 Scene (3D Pixelated Pine & Mountains)")]
    public static void BuildScene()
    {
        SetupCamera();
        SetupLighting();
        SetupGroundAndMeadow();
        SetupClouds();
        SetupMountains();

        SetupPineTree(out GameObject treeRoot, out GameObject seedlingModel, out GameObject saplingModel, out GameObject youngTreeModel, out GameObject matureTreeModel, out GameObject felledLogModel);

        ParticleSystem plantParticle = CreateParticleEffect("PlantParticles", new Vector3(0f, 0.2f, 0f), new Color(0.31f, 0.2f, 0.18f), 15);
        ParticleSystem waterParticle = CreateParticleEffect("WaterParticles", new Vector3(0f, 2.5f, 0f), new Color(0.31f, 0.76f, 0.97f), 25);
        ParticleSystem chopParticle = CreateParticleEffect("ChopParticles", new Vector3(0f, 0.5f, 0f), new Color(0.55f, 0.43f, 0.39f), 30);

        SetupUI(out Canvas canvas, out Button primaryBtn, out TMP_Text primaryBtnText, out Button axeBtn, out TMP_Text growthText, out GameObject creditsPanel, out Button creditsOpenBtn, out Button creditsCloseBtn, out TMP_Text teamText, out Button exitBtn);

        FixEventSystemInputModule();

        SetupGameManager(primaryBtn, primaryBtnText, axeBtn, growthText, creditsPanel, creditsOpenBtn, creditsCloseBtn, teamText, exitBtn,
                         treeRoot.transform, seedlingModel, saplingModel, youngTreeModel, matureTreeModel, felledLogModel,
                         plantParticle, waterParticle, chopParticle);

        EditorUtility.DisplayDialog("Kompgraf Stage 1 Overhaul",
            "Scene Overhauled with True Pixel-Art Textures!\n\n" +
            "✓ Alpine Mountain Panorama with Dithered Snow\n" +
            "✓ Elegant, Proportionate 4-Tier Pine Tree\n" +
            "✓ Authentic Pixel Textures: Grass, Bark, Needles & Soil\n" +
            "✓ Floating Pixel Clouds & Natural Meadow Clusters\n" +
            "✓ Crisp 0.5x Native URP Pixel Scale\n\n" +
            "Press Play to test the new authentic visuals!", "OK");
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

        // Clean cinematic angle: balanced distance, beautiful horizon framing
        cam.transform.position = new Vector3(0f, 3.0f, -6.6f);
        cam.transform.rotation = Quaternion.Euler(14f, 0f, 0f);
        cam.orthographic = false;
        cam.fieldOfView = 54f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.28f, 0.50f, 0.62f); // Retro Alpine Sky
        cam.cullingMask = ~0;
        cam.targetTexture = null;

        while (cam.transform.childCount > 0)
        {
            UnityEngine.Object.DestroyImmediate(cam.transform.GetChild(0).gameObject);
        }

        PixelationCamera pixelCam = cam.GetComponent<PixelationCamera>();
        if (pixelCam == null)
        {
            pixelCam = cam.gameObject.AddComponent<PixelationCamera>();
        }
        pixelCam.EnablePixelation = true;
        pixelCam.PixelScale = 0.5f; // Crisp retro pixel scale
        pixelCam.ApplyPixelation();

        // Atmospheric Depth Fog
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = new Color(0.32f, 0.52f, 0.63f);
        RenderSettings.fogDensity = 0.007f;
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

        dirLight.transform.rotation = Quaternion.Euler(46f, -32f, 0f);
        dirLight.color = new Color(1f, 0.98f, 0.92f);
        dirLight.intensity = 1.35f;
        dirLight.shadows = LightShadows.Soft;
    }

    private static void SetupGroundAndMeadow()
    {
        // 1. Meadow Ground Plane with Tiled Pixel Grass
        GameObject ground = GameObject.Find("GroundPlane");
        if (ground == null)
        {
            ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "GroundPlane";
        }
        ground.transform.position = new Vector3(0f, -0.05f, 0f);
        ground.transform.localScale = new Vector3(6f, 1f, 6f);
        Texture2D grassTex = PixelTextureGenerator.CreateGrassTexture();
        AssignTextureAndColor(ground, grassTex, Color.white, new Vector2(10f, 10f));

        // 2. Soil Plot with Pixel Soil Texture
        GameObject soil = GameObject.Find("SoilPlot");
        if (soil == null)
        {
            soil = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            soil.name = "SoilPlot";
        }
        soil.transform.position = new Vector3(0f, 0.05f, 0f);
        soil.transform.localScale = new Vector3(2.4f, 0.08f, 2.4f);
        Texture2D soilTex = PixelTextureGenerator.CreateSoilTexture();
        AssignTextureAndColor(soil, soilTex, Color.white, new Vector2(3f, 3f));

        // 3. Meadow Details: Handcrafted Natural Clusters
        GameObject parent = GameObject.Find("FlowersAndFoliage");
        if (parent == null)
        {
            parent = new GameObject("FlowersAndFoliage");
        }
        while (parent.transform.childCount > 0)
        {
            UnityEngine.Object.DestroyImmediate(parent.transform.GetChild(0).gameObject);
        }

        // Natural wildflower clusters on the left and right flanks
        Vector3[] clusterCenters = new Vector3[]
        {
            new Vector3(-2.2f, 0.05f, 0.4f),
            new Vector3(2.1f, 0.05f, 0.3f),
            new Vector3(0.3f, 0.05f, -1.9f),
            new Vector3(-1.4f, 0.05f, -1.5f),
            new Vector3(1.6f, 0.05f, -1.4f)
        };

        Color[] flowerColors = new Color[]
        {
            new Color(0.92f, 0.24f, 0.24f), // Poppy Red
            new Color(0.98f, 0.84f, 0.18f), // Dandelion Yellow
            new Color(0.95f, 0.95f, 0.98f), // Daisy White
            new Color(0.70f, 0.42f, 0.92f)  // Alpine Bluebell
        };

        int count = 0;
        foreach (var center in clusterCenters)
        {
            for (int i = 0; i < 4; i++)
            {
                Vector3 offset = new Vector3(UnityEngine.Random.Range(-0.35f, 0.35f), 0f, UnityEngine.Random.Range(-0.35f, 0.35f));
                GameObject flower = GameObject.CreatePrimitive(PrimitiveType.Cube);
                flower.name = $"Flower_{count++}";
                flower.transform.SetParent(parent.transform);
                flower.transform.position = center + offset;
                flower.transform.localScale = new Vector3(0.09f, 0.12f, 0.09f);
                flower.transform.rotation = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 90f), 0f);
                AssignColor(flower, flowerColors[count % flowerColors.Length]);
            }
        }

        // Little Gray Meadow Stones
        for (int i = 0; i < 6; i++)
        {
            float angle = (i * 60f + 25f) * Mathf.Deg2Rad;
            Vector3 pos = new Vector3(Mathf.Cos(angle) * 1.55f, 0.04f, Mathf.Sin(angle) * 1.55f);
            GameObject stone = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stone.name = $"Pebble_{i}";
            stone.transform.SetParent(parent.transform);
            stone.transform.position = pos;
            stone.transform.localScale = new Vector3(0.16f, 0.06f, 0.14f);
            stone.transform.rotation = Quaternion.Euler(0f, angle * Mathf.Rad2Deg, 0f);
            AssignColor(stone, new Color(0.42f, 0.46f, 0.48f));
        }
    }

    private static void SetupClouds()
    {
        GameObject parent = GameObject.Find("PixelClouds");
        if (parent == null)
        {
            parent = new GameObject("PixelClouds");
        }
        while (parent.transform.childCount > 0)
        {
            UnityEngine.Object.DestroyImmediate(parent.transform.GetChild(0).gameObject);
        }

        Color cloudColor = new Color(0.95f, 0.97f, 0.99f, 0.92f);
        CreateCloudGroup(parent.transform, "Cloud_Left", new Vector3(-8.5f, 6.0f, 15f), 1.0f, cloudColor);
        CreateCloudGroup(parent.transform, "Cloud_Center", new Vector3(1.2f, 7.0f, 18f), 1.3f, cloudColor);
        CreateCloudGroup(parent.transform, "Cloud_Right", new Vector3(9.0f, 6.2f, 16f), 1.1f, cloudColor);
    }

    private static void CreateCloudGroup(Transform parent, string name, Vector3 pos, float scale, Color color)
    {
        GameObject group = new GameObject(name);
        group.transform.SetParent(parent);
        group.transform.position = pos;

        Vector3[] blockOffsets = new Vector3[]
        {
            new Vector3(0f, 0f, 0f),
            new Vector3(1.1f, -0.2f, 0f),
            new Vector3(-0.95f, -0.25f, 0.1f),
            new Vector3(0.35f, 0.42f, -0.1f)
        };
        Vector3[] blockScales = new Vector3[]
        {
            new Vector3(2.2f, 0.9f, 1.2f),
            new Vector3(1.6f, 0.8f, 1.1f),
            new Vector3(1.4f, 0.7f, 1.0f),
            new Vector3(1.5f, 0.85f, 1.1f)
        };

        for (int i = 0; i < blockOffsets.Length; i++)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = $"Puff_{i}";
            block.transform.SetParent(group.transform);
            block.transform.localPosition = blockOffsets[i] * scale;
            block.transform.localScale = blockScales[i] * scale;
            AssignColor(block, color);
        }
    }

    private static void SetupMountains()
    {
        GameObject parent = GameObject.Find("MountainBackdrop");
        if (parent == null)
        {
            parent = new GameObject("MountainBackdrop");
        }
        while (parent.transform.childCount > 0)
        {
            UnityEngine.Object.DestroyImmediate(parent.transform.GetChild(0).gameObject);
        }

        Texture2D mountainTex = PixelTextureGenerator.CreateMountainTexture();

        // 5 Panoramic Peaks in unified Dithered Mountain Mesh (Natural Snow-to-Rock transition)
        CreateTexturedMountain(parent.transform, "Mountain_CenterTall", new Vector3(0f, 0f, 26f), 22f, 13f, 13.5f, mountainTex);
        CreateTexturedMountain(parent.transform, "Mountain_Left", new Vector3(-15f, 0f, 25f), 18f, 12f, 11f, mountainTex);
        CreateTexturedMountain(parent.transform, "Mountain_Right", new Vector3(16f, 0f, 25f), 19f, 12f, 11.5f, mountainTex);
        CreateTexturedMountain(parent.transform, "Mountain_FarLeft", new Vector3(-27f, 0f, 30f), 18f, 12f, 9.5f, mountainTex);
        CreateTexturedMountain(parent.transform, "Mountain_FarRight", new Vector3(28f, 0f, 30f), 18f, 12f, 9.5f, mountainTex);
    }

    private static void CreateTexturedMountain(Transform parent, string name, Vector3 pos, float width, float depth, float height, Texture2D tex)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent);
        obj.transform.position = pos;

        MeshFilter mf = obj.AddComponent<MeshFilter>();
        mf.sharedMesh = ProceduralMeshHelper.CreateMountainMesh(width, depth, height, 8);

        obj.AddComponent<MeshRenderer>();
        AssignTextureAndColor(obj, tex, Color.white, Vector2.one);
    }

    private static void SetupPineTree(out GameObject treeRoot, out GameObject seedlingModel, out GameObject saplingModel, out GameObject youngTreeModel, out GameObject matureTreeModel, out GameObject felledLogModel)
    {
        GameObject[] allObjects = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        for (int i = 0; i < allObjects.Length; i++)
        {
            if (allObjects[i] != null && allObjects[i].name == "TreeRoot")
            {
                UnityEngine.Object.DestroyImmediate(allObjects[i]);
            }
        }

        treeRoot = new GameObject("TreeRoot");
        treeRoot.transform.position = new Vector3(0f, 0.08f, 0f);

        Texture2D barkTex = PixelTextureGenerator.CreateBarkTexture();
        Texture2D foliageBaseTex = PixelTextureGenerator.CreatePineFoliageTexture(new Color(0.12f, 0.36f, 0.16f), new Color(0.07f, 0.22f, 0.10f), new Color(0.20f, 0.55f, 0.26f));
        Texture2D foliageMidTex = PixelTextureGenerator.CreatePineFoliageTexture(new Color(0.16f, 0.44f, 0.20f), new Color(0.09f, 0.27f, 0.12f), new Color(0.24f, 0.62f, 0.30f));
        Texture2D foliageTopTex = PixelTextureGenerator.CreatePineFoliageTexture(new Color(0.20f, 0.54f, 0.25f), new Color(0.12f, 0.34f, 0.15f), new Color(0.30f, 0.72f, 0.38f));

        // 1. Seedling Model (Fase 0)
        seedlingModel = new GameObject("SeedlingModel");
        seedlingModel.transform.SetParent(treeRoot.transform, false);

        GameObject seedMound = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        seedMound.name = "SoilMound";
        seedMound.transform.SetParent(seedlingModel.transform, false);
        seedMound.transform.localPosition = new Vector3(0f, 0.04f, 0f);
        seedMound.transform.localScale = new Vector3(0.45f, 0.06f, 0.45f);
        AssignColor(seedMound, new Color(0.28f, 0.16f, 0.12f));

        CreateConeGameObject("SproutNeedle", seedlingModel.transform, new Vector3(0f, 0.06f, 0f), 0.07f, 0f, 0.30f, 6, foliageTopTex, Color.white);

        // 2. Sapling Model (Fase 1 - Tunas Berdaun Cemara)
        saplingModel = new GameObject("SaplingModel");
        saplingModel.transform.SetParent(treeRoot.transform, false);

        GameObject saplingTrunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        saplingTrunk.name = "SaplingTrunk";
        saplingTrunk.transform.SetParent(saplingModel.transform, false);
        saplingTrunk.transform.localPosition = new Vector3(0f, 0.22f, 0f);
        saplingTrunk.transform.localScale = new Vector3(0.09f, 0.22f, 0.09f);
        AssignTextureAndColor(saplingTrunk, barkTex, Color.white, new Vector2(1f, 1f));

        CreatePineTierGameObject("SaplingFoliage", saplingModel.transform, new Vector3(0f, 0.30f, 0f), 0.55f, 0f, 0.75f, 8, 0.15f, foliageTopTex, Color.white);

        // 3. Young Tree Model (Fase 2 - Pohon Muda Bertingkat 3 Ramping)
        youngTreeModel = new GameObject("YoungTreeModel");
        youngTreeModel.transform.SetParent(treeRoot.transform, false);

        GameObject youngTrunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        youngTrunk.name = "YoungTrunk";
        youngTrunk.transform.SetParent(youngTreeModel.transform, false);
        youngTrunk.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        youngTrunk.transform.localScale = new Vector3(0.14f, 0.5f, 0.14f);
        AssignTextureAndColor(youngTrunk, barkTex, Color.white, new Vector2(1f, 2f));

        CreatePineTierGameObject("YoungTier1", youngTreeModel.transform, new Vector3(0f, 0.45f, 0f), 0.85f, 0.25f, 0.65f, 8, 0.18f, foliageBaseTex, Color.white);
        CreatePineTierGameObject("YoungTier2", youngTreeModel.transform, new Vector3(0f, 0.90f, 0f), 0.65f, 0.15f, 0.60f, 8, 0.16f, foliageMidTex, Color.white);
        CreatePineTierGameObject("YoungTier3", youngTreeModel.transform, new Vector3(0f, 1.30f, 0f), 0.45f, 0f, 0.55f, 8, 0.14f, foliageTopTex, Color.white);

        // 4. Mature Tree Model (Fase 3 - Pohon Cemara Dewasa 4 Tingkat Proporsional & Anggun)
        matureTreeModel = new GameObject("MatureTreeModel");
        matureTreeModel.transform.SetParent(treeRoot.transform, false);

        GameObject matureTrunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        matureTrunk.name = "MatureTrunk";
        matureTrunk.transform.SetParent(matureTreeModel.transform, false);
        matureTrunk.transform.localPosition = new Vector3(0f, 0.7f, 0f);
        matureTrunk.transform.localScale = new Vector3(0.20f, 0.7f, 0.20f);
        AssignTextureAndColor(matureTrunk, barkTex, Color.white, new Vector2(1f, 3f));

        // 4 Proportionate tiers (Height ~2.35 units, leaving ample room for sky and mountains)
        CreatePineTierGameObject("MatureTier1_Base", matureTreeModel.transform, new Vector3(0f, 0.55f, 0f), 1.15f, 0.35f, 0.65f, 10, 0.22f, foliageBaseTex, Color.white);
        CreatePineTierGameObject("MatureTier2",      matureTreeModel.transform, new Vector3(0f, 1.00f, 0f), 0.95f, 0.25f, 0.60f, 10, 0.20f, foliageMidTex, Color.white);
        CreatePineTierGameObject("MatureTier3",      matureTreeModel.transform, new Vector3(0f, 1.42f, 0f), 0.72f, 0.15f, 0.55f, 10, 0.18f, foliageMidTex, Color.white);
        CreatePineTierGameObject("MatureTier4_Apex", matureTreeModel.transform, new Vector3(0f, 1.80f, 0f), 0.48f, 0f, 0.55f, 10, 0.14f, foliageTopTex, Color.white);

        // 5. Felled Log Model (Fase 4 - Batang Kayu Tebangan Hasil Panen)
        felledLogModel = new GameObject("FelledLogModel");
        felledLogModel.transform.SetParent(treeRoot.transform, false);

        GameObject stump = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        stump.name = "CutStump";
        stump.transform.SetParent(felledLogModel.transform, false);
        stump.transform.localPosition = new Vector3(-0.65f, 0.08f, 0f);
        stump.transform.localScale = new Vector3(0.25f, 0.08f, 0.25f);
        AssignTextureAndColor(stump, barkTex, Color.white, Vector2.one);

        GameObject log = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        log.name = "FelledLog";
        log.transform.SetParent(felledLogModel.transform, false);
        log.transform.localPosition = new Vector3(0.35f, 0.12f, 0f);
        log.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        log.transform.localScale = new Vector3(0.22f, 0.95f, 0.22f);
        AssignTextureAndColor(log, barkTex, Color.white, new Vector2(1f, 3f));

        treeRoot.transform.localScale = Vector3.zero;
        treeRoot.SetActive(false);
    }

    private static GameObject CreatePineTierGameObject(string name, Transform parent, Vector3 localPos, float bottomRadius, float topRadius, float height, int segments, float skirtDrop, Texture2D tex, Color tint)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = localPos;

        MeshFilter mf = obj.AddComponent<MeshFilter>();
        mf.sharedMesh = ProceduralMeshHelper.CreatePineTierMesh(bottomRadius, topRadius, height, segments, skirtDrop);

        obj.AddComponent<MeshRenderer>();
        AssignTextureAndColor(obj, tex, tint, new Vector2(2f, 1f));
        return obj;
    }

    private static GameObject CreateConeGameObject(string name, Transform parent, Vector3 localPos, float bottomRadius, float topRadius, float height, int segments, Texture2D tex, Color tint)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = localPos;

        MeshFilter mf = obj.AddComponent<MeshFilter>();
        mf.sharedMesh = ProceduralMeshHelper.CreatePineTierMesh(bottomRadius, topRadius, height, segments, 0.05f);

        obj.AddComponent<MeshRenderer>();
        AssignTextureAndColor(obj, tex, tint, Vector2.one);
        return obj;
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

        // Top bar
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
        titleRt.sizeDelta = new Vector2(520f, 50f);
        TMP_Text titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = "Edukasi Pohon Cemara [3D Pixel]";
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
        growthRt.sizeDelta = new Vector2(480f, 45f);
        growthText = growthObj.AddComponent<TextMeshProUGUI>();
        growthText.text = "Stage: Empty Plot (0/3)";
        growthText.fontSize = 22;
        growthText.alignment = TextAlignmentOptions.Center;
        growthText.color = new Color(0.82f, 0.95f, 0.82f);

        creditsOpenBtn = CreateUIButton(topBar.transform, "CreditsButton", "Credits", new Vector2(1f, 0.5f), new Vector2(-160f, 0f), new Vector2(130f, 48f), new Color(0.18f, 0.28f, 0.32f));
        exitBtn = CreateUIButton(topBar.transform, "ExitButton", "Exit", new Vector2(1f, 0.5f), new Vector2(-20f, 0f), new Vector2(120f, 48f), new Color(0.28f, 0.38f, 0.44f));

        // Bottom action dock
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

        // Credits modal
        creditsPanel = new GameObject("CreditsPanel", typeof(RectTransform));
        creditsPanel.transform.SetParent(canvasObj.transform, false);
        RectTransform modalRt = creditsPanel.GetComponent<RectTransform>();
        modalRt.anchorMin = Vector2.zero;
        modalRt.anchorMax = Vector2.one;
        modalRt.sizeDelta = Vector2.zero;

        Image modalBg = creditsPanel.AddComponent<Image>();
        modalBg.color = new Color(0f, 0f, 0f, 0.75f);

        GameObject card = new GameObject("CreditsCard", typeof(RectTransform));
        card.transform.SetParent(creditsPanel.transform, false);
        RectTransform cardRt = card.GetComponent<RectTransform>();
        cardRt.anchorMin = new Vector2(0.5f, 0.5f);
        cardRt.anchorMax = new Vector2(0.5f, 0.5f);
        cardRt.sizeDelta = new Vector2(620f, 480f);

        Image cardBg = card.AddComponent<Image>();
        cardBg.color = new Color(0.12f, 0.16f, 0.18f);

        GameObject modalTitle = new GameObject("ModalTitle", typeof(RectTransform));
        modalTitle.transform.SetParent(card.transform, false);
        RectTransform mtRt = modalTitle.GetComponent<RectTransform>();
        mtRt.anchorMin = new Vector2(0.5f, 1f);
        mtRt.anchorMax = new Vector2(0.5f, 1f);
        mtRt.anchoredPosition = new Vector2(0f, -40f);
        mtRt.sizeDelta = new Vector2(500f, 40f);
        TMP_Text mtText = modalTitle.AddComponent<TextMeshProUGUI>();
        mtText.text = "TIM PENGEMBANG (KOMGRAF)";
        mtText.fontSize = 24;
        mtText.fontStyle = FontStyles.Bold;
        mtText.alignment = TextAlignmentOptions.Center;
        mtText.color = Color.white;

        GameObject listObj = new GameObject("TeamList", typeof(RectTransform));
        listObj.transform.SetParent(card.transform, false);
        RectTransform listRt = listObj.GetComponent<RectTransform>();
        listRt.anchorMin = new Vector2(0.5f, 0.5f);
        listRt.anchorMax = new Vector2(0.5f, 0.5f);
        listRt.anchoredPosition = new Vector2(0f, 10f);
        listRt.sizeDelta = new Vector2(520f, 250f);
        teamText = listObj.AddComponent<TextMeshProUGUI>();
        teamText.fontSize = 18;
        teamText.lineSpacing = 16f;
        teamText.color = new Color(0.85f, 0.88f, 0.90f);

        creditsCloseBtn = CreateUIButton(card.transform, "CloseButton", "Tutup", new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(160f, 48f), new Color(0.25f, 0.52f, 0.32f));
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
        cb.highlightedColor = bgColor * 1.15f;
        cb.pressedColor = bgColor * 0.85f;
        cb.disabledColor = new Color(0.35f, 0.35f, 0.35f, 0.5f);
        btn.colors = cb;

        GameObject textObj = new GameObject("Text", typeof(RectTransform));
        textObj.transform.SetParent(btnObj.transform, false);
        RectTransform textRt = textObj.GetComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.sizeDelta = Vector2.zero;

        TMP_Text tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 20;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;

        return btn;
    }

    private static void SetupGameManager(Button primaryBtn, TMP_Text primaryBtnText, Button axeBtn, TMP_Text growthText,
                                         GameObject creditsPanel, Button creditsOpenBtn, Button creditsCloseBtn, TMP_Text teamText, Button exitBtn,
                                         Transform treeRoot, GameObject seedlingModel, GameObject saplingModel, GameObject youngTreeModel, GameObject matureTreeModel, GameObject felledLogModel,
                                         ParticleSystem plantPs, ParticleSystem waterPs, ParticleSystem chopPs)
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
        simSo.FindProperty("seedlingModel").objectReferenceValue = seedlingModel;
        simSo.FindProperty("saplingModel").objectReferenceValue = saplingModel;
        simSo.FindProperty("youngTreeModel").objectReferenceValue = youngTreeModel;
        simSo.FindProperty("matureTreeModel").objectReferenceValue = matureTreeModel;
        simSo.FindProperty("felledLogModel").objectReferenceValue = felledLogModel;
        simSo.FindProperty("plantParticle").objectReferenceValue = plantPs;
        simSo.FindProperty("waterParticle").objectReferenceValue = waterPs;
        simSo.FindProperty("chopParticle").objectReferenceValue = chopPs;
        simSo.ApplyModifiedProperties();
    }

    private static void AssignTextureAndColor(GameObject obj, Texture2D tex, Color tint, Vector2 tiling)
    {
        Renderer rend = obj.GetComponent<Renderer>();
        if (rend == null) return;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Standard");
        Material mat = new Material(shader);
        if (tex != null)
        {
            mat.mainTexture = tex;
            mat.mainTextureScale = tiling;
        }
        mat.color = tint;
        rend.sharedMaterial = mat;
    }

    private static void AssignColor(GameObject obj, Color color)
    {
        Renderer rend = obj.GetComponent<Renderer>();
        if (rend == null) return;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.color = color;
        rend.sharedMaterial = mat;
    }
}
