using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

[InitializeOnLoad]
public static class SceneSetupWizard
{
    static SceneSetupWizard()
    {
        EditorApplication.delayCall += AutoCheckAndBuild;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    private static void AutoCheckAndBuild()
    {
        if (!EditorApplication.isPlayingOrWillChangePlaymode)
        {
            GameObject cp = GameObject.Find("CreditsPanel");
            if (cp != null && cp.activeSelf)
            {
                cp.SetActive(false);
            }

            if ((GameObject.Find("ByanCharacter") == null && GameObject.Find("TibbyCharacter") == null) || GameObject.Find("GovernmentTruck") == null)
            {
                BuildScene();
            }
        }
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode)
        {
            GameObject cp = GameObject.Find("CreditsPanel");
            if (cp != null && cp.activeSelf)
            {
                cp.SetActive(false);
            }

            if ((GameObject.Find("ByanCharacter") == null && GameObject.Find("TibbyCharacter") == null) || GameObject.Find("GovernmentTruck") == null)
            {
                BuildScene();
            }
        }
    }

    [MenuItem("Kompgraf/Build Stage 6 Scene (Story & Final Polish)")]
    public static void BuildScene()
    {
        SetupCamera(out Camera mainCam);
        SetupLighting(out Light dirLight);
        SetupGroundAndMeadow();
        SetupMidgroundHills();
        SetupClouds();
        SetupMountains();
        SetupStars(out GameObject starField);

        SetupPineTree(out GameObject treeRoot, out GameObject seedlingModel, out GameObject saplingModel, out GameObject youngTreeModel, out GameObject matureTreeModel, out GameObject felledLogModel);

        SetupByan(out ByanCharacterController byanController);

        SetupGovernmentTruck(out TruckController truckController);

        ParticleSystem plantParticle = CreatePlantDustEffect("PlantParticles", new Vector3(0f, 0.15f, 0f), new Color(0.35f, 0.24f, 0.18f), 20);
        ParticleSystem expParticle = CreateExpLevelUpParticleEffect("WaterParticles", new Vector3(0f, 0.25f, 0f), 45);
        ParticleSystem chopParticle = CreateChopWoodEffect("ChopParticles", new Vector3(0f, 0.55f, 0f), new Color(0.65f, 0.48f, 0.32f), 35);

        SetupUI(out Canvas canvas, out Button primaryBtn, out TMP_Text primaryBtnText, out Button axeBtn, out TMP_Text growthText,
                out Button timeCycleBtn, out TMP_Text timeCycleBtnText,
                out GameObject dialoguePanel, out TMP_Text speakerText, out TMP_Text dialogueBodyText, out Button dialogueNextBtn, out TMP_Text dialogueNextBtnText,
                out GameObject creditsPanel, out Button creditsOpenBtn, out Button creditsCloseBtn, out TMP_Text teamText, out Button exitBtn,
                out TMP_FontAsset headerFont, out TMP_FontAsset captionFont);

        FixEventSystemInputModule();

        SetupGameManager(primaryBtn, primaryBtnText, axeBtn, growthText,
                         timeCycleBtn, timeCycleBtnText,
                         dialoguePanel, speakerText, dialogueBodyText, dialogueNextBtn, dialogueNextBtnText,
                         creditsPanel, creditsOpenBtn, creditsCloseBtn, teamText, exitBtn,
                         treeRoot.transform, seedlingModel, saplingModel, youngTreeModel, matureTreeModel, felledLogModel, byanController,
                         plantParticle, expParticle, chopParticle,
                         dirLight, mainCam, starField, truckController,
                         headerFont, captionFont);

        var activeScene = EditorSceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(activeScene);
        if (string.IsNullOrEmpty(activeScene.path))
        {
            EditorSceneManager.SaveScene(activeScene, "Assets/Scenes/SampleScene.unity");
        }
        else
        {
            EditorSceneManager.SaveScene(activeScene);
        }
        AssetDatabase.SaveAssets();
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

    private static void SetupCamera(out Camera cam)
    {
        cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            cam = camObj.AddComponent<Camera>();
            camObj.tag = "MainCamera";
            camObj.AddComponent<AudioListener>();
        }

        cam.transform.position = new Vector3(-0.25f, 2.9f, -6.2f);
        cam.transform.rotation = Quaternion.Euler(13f, 2f, 0f);
        cam.orthographic = false;
        cam.fieldOfView = 52f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 250f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.28f, 0.48f, 0.60f);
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
        pixelCam.PixelScale = 0.55f;
        pixelCam.ApplyPixelation();

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 25f;
        RenderSettings.fogEndDistance = 90f;
        RenderSettings.fogColor = new Color(0.28f, 0.48f, 0.60f);
    }

    private static void SetupLighting(out Light dirLight)
    {
        Light[] lights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
        dirLight = null;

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

        dirLight.transform.rotation = Quaternion.Euler(42f, -30f, 0f);
        dirLight.color = new Color(1f, 0.98f, 0.92f);
        dirLight.intensity = 1.35f;
        dirLight.shadows = LightShadows.Soft;
    }

    private static void SetupGroundAndMeadow()
    {
        GameObject ground = GameObject.Find("GroundPlane");
        if (ground == null)
        {
            ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "GroundPlane";
        }
        ground.transform.position = new Vector3(0f, -0.05f, 25f);
        ground.transform.localScale = new Vector3(15f, 1f, 15f);
        Texture2D grassTex = PixelTextureGenerator.CreateGrassTexture();
        AssignTextureAndColor(ground, grassTex, Color.white, new Vector2(30f, 30f));

        GameObject soil = GameObject.Find("SoilPlot");
        if (soil == null)
        {
            soil = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            soil.name = "SoilPlot";
        }
        soil.transform.position = new Vector3(0f, 0.005f, 0f);
        soil.transform.localScale = new Vector3(2.3f, 0.015f, 2.3f);
        Texture2D soilTex = PixelTextureGenerator.CreateSoilTexture();
        AssignTextureAndColor(soil, soilTex, Color.white, new Vector2(2f, 2f));

        GameObject parent = GameObject.Find("FlowersAndFoliage");
        if (parent == null)
        {
            parent = new GameObject("FlowersAndFoliage");
        }
        while (parent.transform.childCount > 0)
        {
            UnityEngine.Object.DestroyImmediate(parent.transform.GetChild(0).gameObject);
        }

        Vector3[] patchCenters = new Vector3[]
        {
            new Vector3(-2.7f, 0f, -0.7f),
            new Vector3(2.6f, 0f, -0.6f),
            new Vector3(-3.3f, 0f, 1.2f),
            new Vector3(3.1f, 0f, 1.0f)
        };

        Color[] flowerColors = new Color[]
        {
            new Color(0.95f, 0.25f, 0.25f),
            new Color(0.98f, 0.88f, 0.20f),
            new Color(0.96f, 0.96f, 0.98f),
            new Color(0.72f, 0.42f, 0.95f),
            new Color(0.35f, 0.70f, 0.98f)
        };

        Color stemColor = new Color(0.20f, 0.45f, 0.18f);
        int flowerId = 0;

        for (int p = 0; p < patchCenters.Length; p++)
        {
            Vector3 center = patchCenters[p];
            int flowerCount = 5;

            for (int i = 0; i < flowerCount; i++)
            {
                float ox = UnityEngine.Random.Range(-0.55f, 0.55f);
                float oz = UnityEngine.Random.Range(-0.55f, 0.55f);
                Vector3 flowerPos = center + new Vector3(ox, 0f, oz);

                float stemHeight = UnityEngine.Random.Range(0.11f, 0.16f);
                float bloomSize = UnityEngine.Random.Range(0.10f, 0.13f);

                GameObject plantObj = new GameObject($"Flower_{flowerId++}");
                plantObj.transform.SetParent(parent.transform);
                plantObj.transform.position = flowerPos;

                GameObject stem = GameObject.CreatePrimitive(PrimitiveType.Cube);
                stem.name = "Stem";
                stem.transform.SetParent(plantObj.transform, false);
                stem.transform.localPosition = new Vector3(0f, stemHeight * 0.5f, 0f);
                stem.transform.localScale = new Vector3(0.035f, stemHeight, 0.035f);
                AssignColor(stem, stemColor);

                GameObject bloom = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bloom.name = "Bloom";
                bloom.transform.SetParent(plantObj.transform, false);
                bloom.transform.localPosition = new Vector3(0f, stemHeight + bloomSize * 0.4f, 0f);
                bloom.transform.localScale = new Vector3(bloomSize, bloomSize * 0.55f, bloomSize);
                AssignColor(bloom, flowerColors[flowerId % flowerColors.Length]);
            }
        }
    }

    private static void SetupMidgroundHills()
    {
        GameObject parent = GameObject.Find("MidgroundHills");
        if (parent == null)
        {
            parent = new GameObject("MidgroundHills");
        }
        while (parent.transform.childCount > 0)
        {
            UnityEngine.Object.DestroyImmediate(parent.transform.GetChild(0).gameObject);
        }

        Color hillDark = new Color(0.15f, 0.28f, 0.18f);
        Color hillMid = new Color(0.18f, 0.32f, 0.21f);

        CreateHill(parent.transform, "Hill_Left", new Vector3(-18f, -1.0f, 32f), new Vector3(32f, 5.0f, 20f), hillDark);
        CreateHill(parent.transform, "Hill_Right", new Vector3(19f, -1.0f, 34f), new Vector3(34f, 5.5f, 22f), hillDark);
        CreateHill(parent.transform, "Hill_Center", new Vector3(0f, -2.0f, 42f), new Vector3(40f, 4.5f, 24f), hillMid);
    }

    private static void CreateHill(Transform parent, string name, Vector3 pos, Vector3 scale, Color color)
    {
        GameObject hill = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        hill.name = name;
        hill.transform.SetParent(parent);
        hill.transform.position = pos;
        hill.transform.localScale = scale;
        AssignColor(hill, color);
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

        CreateTexturedMountain(parent.transform, "Mountain_CenterTall", new Vector3(2f, 0f, 75f), 58f, 32f, 32f, mountainTex);
        CreateTexturedMountain(parent.transform, "Mountain_Left", new Vector3(-34f, 0f, 70f), 45f, 28f, 24f, mountainTex);
        CreateTexturedMountain(parent.transform, "Mountain_Right", new Vector3(38f, 0f, 72f), 48f, 30f, 26f, mountainTex);
        CreateTexturedMountain(parent.transform, "Mountain_FarLeft", new Vector3(-68f, 0f, 85f), 52f, 30f, 22f, mountainTex);
        CreateTexturedMountain(parent.transform, "Mountain_FarRight", new Vector3(70f, 0f, 85f), 54f, 30f, 23f, mountainTex);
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
        CreateCloudGroup(parent.transform, "Cloud_Left", new Vector3(-17f, 7.6f, 44f), 1.6f, cloudColor);
        CreateCloudGroup(parent.transform, "Cloud_Center", new Vector3(4f, 8.4f, 48f), 1.8f, cloudColor);
        CreateCloudGroup(parent.transform, "Cloud_Right", new Vector3(19f, 7.8f, 46f), 1.6f, cloudColor);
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

    private static void SetupStars(out GameObject starField)
    {
        starField = GameObject.Find("PixelStarField");
        if (starField == null)
        {
            starField = new GameObject("PixelStarField");
        }
        while (starField.transform.childCount > 0)
        {
            UnityEngine.Object.DestroyImmediate(starField.transform.GetChild(0).gameObject);
        }

        Color starColor = new Color(0.96f, 0.98f, 1.0f);
        int starCount = 45;

        for (int i = 0; i < starCount; i++)
        {
            GameObject star = GameObject.CreatePrimitive(PrimitiveType.Cube);
            star.name = $"Star_{i}";
            star.transform.SetParent(starField.transform);
            float sx = UnityEngine.Random.Range(-36f, 36f);
            float sy = UnityEngine.Random.Range(10.5f, 25f);
            float sz = UnityEngine.Random.Range(44f, 82f);
            float size = UnityEngine.Random.Range(0.18f, 0.28f);

            star.transform.position = new Vector3(sx, sy, sz);
            star.transform.localScale = new Vector3(size, size, size);
            AssignColor(star, starColor);
        }

        starField.SetActive(false);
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
        treeRoot.transform.position = new Vector3(0f, 0.02f, 0f);

        Texture2D barkTex = PixelTextureGenerator.CreateBarkTexture();
        Texture2D foliageBaseTex = PixelTextureGenerator.CreatePineFoliageTexture(new Color(0.12f, 0.36f, 0.16f), new Color(0.07f, 0.22f, 0.10f), new Color(0.20f, 0.55f, 0.26f));
        Texture2D foliageMidTex = PixelTextureGenerator.CreatePineFoliageTexture(new Color(0.16f, 0.44f, 0.20f), new Color(0.09f, 0.27f, 0.12f), new Color(0.24f, 0.62f, 0.30f));
        Texture2D foliageTopTex = PixelTextureGenerator.CreatePineFoliageTexture(new Color(0.20f, 0.54f, 0.25f), new Color(0.12f, 0.34f, 0.15f), new Color(0.30f, 0.72f, 0.38f));

        seedlingModel = new GameObject("SeedlingModel");
        seedlingModel.transform.SetParent(treeRoot.transform, false);

        GameObject seedMound = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        seedMound.name = "SoilMound";
        seedMound.transform.SetParent(seedlingModel.transform, false);
        seedMound.transform.localPosition = new Vector3(0f, 0.03f, 0f);
        seedMound.transform.localScale = new Vector3(0.40f, 0.04f, 0.40f);
        AssignColor(seedMound, new Color(0.28f, 0.16f, 0.12f));

        CreateConeGameObject("SproutNeedle", seedlingModel.transform, new Vector3(0f, 0.05f, 0f), 0.07f, 0f, 0.28f, 6, foliageTopTex, Color.white);

        saplingModel = new GameObject("SaplingModel");
        saplingModel.transform.SetParent(treeRoot.transform, false);

        GameObject saplingTrunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        saplingTrunk.name = "SaplingTrunk";
        saplingTrunk.transform.SetParent(saplingModel.transform, false);
        saplingTrunk.transform.localPosition = new Vector3(0f, 0.28f, 0f);
        saplingTrunk.transform.localScale = new Vector3(0.09f, 0.28f, 0.09f);
        AssignTextureAndColor(saplingTrunk, barkTex, Color.white, new Vector2(1f, 1f));

        CreatePineTierGameObject("SaplingFoliage", saplingModel.transform, new Vector3(0f, 0.48f, 0f), 0.55f, 0f, 0.70f, 8, 0.15f, foliageTopTex, Color.white);

        youngTreeModel = new GameObject("YoungTreeModel");
        youngTreeModel.transform.SetParent(treeRoot.transform, false);

        GameObject youngTrunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        youngTrunk.name = "YoungTrunk";
        youngTrunk.transform.SetParent(youngTreeModel.transform, false);
        youngTrunk.transform.localPosition = new Vector3(0f, 0.52f, 0f);
        youngTrunk.transform.localScale = new Vector3(0.15f, 0.52f, 0.15f);
        AssignTextureAndColor(youngTrunk, barkTex, Color.white, new Vector2(1f, 2f));

        CreatePineTierGameObject("YoungTier1", youngTreeModel.transform, new Vector3(0f, 0.85f, 0f), 0.82f, 0.24f, 0.58f, 8, 0.16f, foliageBaseTex, Color.white);
        CreatePineTierGameObject("YoungTier2", youngTreeModel.transform, new Vector3(0f, 1.25f, 0f), 0.62f, 0.15f, 0.52f, 8, 0.14f, foliageMidTex, Color.white);
        CreatePineTierGameObject("YoungTier3", youngTreeModel.transform, new Vector3(0f, 1.62f, 0f), 0.42f, 0f, 0.48f, 8, 0.12f, foliageTopTex, Color.white);

        matureTreeModel = new GameObject("MatureTreeModel");
        matureTreeModel.transform.SetParent(treeRoot.transform, false);

        GameObject matureTrunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        matureTrunk.name = "MatureTrunk";
        matureTrunk.transform.SetParent(matureTreeModel.transform, false);
        matureTrunk.transform.localPosition = new Vector3(0f, 0.75f, 0f);
        matureTrunk.transform.localScale = new Vector3(0.22f, 0.75f, 0.22f);
        AssignTextureAndColor(matureTrunk, barkTex, Color.white, new Vector2(1f, 3.5f));

        CreatePineTierGameObject("MatureTier1_Base", matureTreeModel.transform, new Vector3(0f, 1.28f, 0f), 1.10f, 0.35f, 0.65f, 10, 0.16f, foliageBaseTex, Color.white);
        CreatePineTierGameObject("MatureTier2",      matureTreeModel.transform, new Vector3(0f, 1.72f, 0f), 0.90f, 0.24f, 0.58f, 10, 0.14f, foliageMidTex, Color.white);
        CreatePineTierGameObject("MatureTier3",      matureTreeModel.transform, new Vector3(0f, 2.12f, 0f), 0.68f, 0.15f, 0.52f, 10, 0.12f, foliageMidTex, Color.white);
        CreatePineTierGameObject("MatureTier4_Apex", matureTreeModel.transform, new Vector3(0f, 2.48f, 0f), 0.44f, 0f, 0.50f, 10, 0.10f, foliageTopTex, Color.white);

        felledLogModel = new GameObject("FelledLogModel");
        felledLogModel.transform.SetParent(treeRoot.transform, false);

        GameObject stump = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        stump.name = "CutStump";
        stump.transform.SetParent(felledLogModel.transform, false);
        stump.transform.localPosition = new Vector3(0f, 0.08f, 0f);
        stump.transform.localScale = new Vector3(0.24f, 0.08f, 0.24f);
        AssignTextureAndColor(stump, barkTex, Color.white, Vector2.one);

        GameObject log = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        log.name = "FelledLog";
        log.transform.SetParent(felledLogModel.transform, false);
        log.transform.localPosition = new Vector3(1.10f, 0.12f, 0f);
        log.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        log.transform.localScale = new Vector3(0.22f, 0.90f, 0.22f);
        AssignTextureAndColor(log, barkTex, Color.white, new Vector2(1f, 3f));

        treeRoot.transform.localScale = Vector3.zero;
        treeRoot.SetActive(false);
    }

    private static void SetupByan(out ByanCharacterController byanController)
    {
        GameObject existingByan = GameObject.Find("ByanCharacter") ?? GameObject.Find("TibbyCharacter");
        if (existingByan != null)
        {
            UnityEngine.Object.DestroyImmediate(existingByan);
        }

        GameObject byanObj = new GameObject("ByanCharacter");
        byanObj.transform.position = new Vector3(-2.0f, 0f, -0.85f);
        byanObj.transform.rotation = Quaternion.Euler(0f, 42f, 0f);
        byanObj.transform.localScale = new Vector3(0.95f, 0.95f, 0.95f);

        byanController = byanObj.AddComponent<ByanCharacterController>();

        Color kokoGreen = new Color(0.14f, 0.48f, 0.22f);
        Color skinColor = new Color(0.96f, 0.78f, 0.62f);
        Color peciDark = new Color(0.11f, 0.11f, 0.12f);
        Color slacksColor = new Color(0.18f, 0.22f, 0.26f);
        Color eyeColor = new Color(0.10f, 0.10f, 0.12f);

        GameObject torso = GameObject.CreatePrimitive(PrimitiveType.Cube);
        torso.name = "Torso";
        torso.transform.SetParent(byanObj.transform, false);
        torso.transform.localPosition = new Vector3(0f, 0.65f, 0f);
        torso.transform.localScale = new Vector3(0.44f, 0.52f, 0.24f);
        AssignColor(torso, kokoGreen);

        GameObject collar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        collar.name = "CollarAccent";
        collar.transform.SetParent(torso.transform, false);
        collar.transform.localPosition = new Vector3(0f, 0.42f, 0.13f);
        collar.transform.localScale = new Vector3(0.18f, 0.12f, 0.04f);
        AssignColor(collar, new Color(0.92f, 0.94f, 0.92f));

        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Cube);
        head.name = "Head";
        head.transform.SetParent(byanObj.transform, false);
        head.transform.localPosition = new Vector3(0f, 1.08f, 0f);
        head.transform.localScale = new Vector3(0.28f, 0.28f, 0.28f);
        AssignColor(head, skinColor);

        GameObject peci = GameObject.CreatePrimitive(PrimitiveType.Cube);
        peci.name = "Peci";
        peci.transform.SetParent(head.transform, false);
        peci.transform.localPosition = new Vector3(0f, 0.18f, 0f);
        peci.transform.localScale = new Vector3(1.06f, 0.42f, 1.06f);
        AssignColor(peci, peciDark);

        GameObject eyeL = GameObject.CreatePrimitive(PrimitiveType.Cube);
        eyeL.name = "EyeL";
        eyeL.transform.SetParent(head.transform, false);
        eyeL.transform.localPosition = new Vector3(-0.25f, -0.05f, 0.51f);
        eyeL.transform.localScale = new Vector3(0.14f, 0.18f, 0.04f);
        AssignColor(eyeL, eyeColor);

        GameObject eyeR = GameObject.CreatePrimitive(PrimitiveType.Cube);
        eyeR.name = "EyeR";
        eyeR.transform.SetParent(head.transform, false);
        eyeR.transform.localPosition = new Vector3(0.25f, -0.05f, 0.51f);
        eyeR.transform.localScale = new Vector3(0.14f, 0.18f, 0.04f);
        AssignColor(eyeR, eyeColor);

        GameObject leftArmPivot = new GameObject("LeftArmPivot");
        leftArmPivot.transform.SetParent(byanObj.transform, false);
        leftArmPivot.transform.localPosition = new Vector3(-0.29f, 0.86f, 0f);

        GameObject leftSleeve = GameObject.CreatePrimitive(PrimitiveType.Cube);
        leftSleeve.name = "LeftSleeve";
        leftSleeve.transform.SetParent(leftArmPivot.transform, false);
        leftSleeve.transform.localPosition = new Vector3(0f, -0.14f, 0f);
        leftSleeve.transform.localScale = new Vector3(0.12f, 0.26f, 0.12f);
        AssignColor(leftSleeve, kokoGreen);

        GameObject leftHand = GameObject.CreatePrimitive(PrimitiveType.Cube);
        leftHand.name = "LeftHand";
        leftHand.transform.SetParent(leftArmPivot.transform, false);
        leftHand.transform.localPosition = new Vector3(0f, -0.32f, 0f);
        leftHand.transform.localScale = new Vector3(0.09f, 0.10f, 0.09f);
        AssignColor(leftHand, skinColor);

        GameObject rightArmPivot = new GameObject("RightArmPivot");
        rightArmPivot.transform.SetParent(byanObj.transform, false);
        rightArmPivot.transform.localPosition = new Vector3(0.29f, 0.86f, 0f);

        GameObject rightSleeve = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rightSleeve.name = "RightSleeve";
        rightSleeve.transform.SetParent(rightArmPivot.transform, false);
        rightSleeve.transform.localPosition = new Vector3(0f, -0.14f, 0f);
        rightSleeve.transform.localScale = new Vector3(0.12f, 0.26f, 0.12f);
        AssignColor(rightSleeve, kokoGreen);

        GameObject rightHand = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rightHand.name = "RightHand";
        rightHand.transform.SetParent(rightArmPivot.transform, false);
        rightHand.transform.localPosition = new Vector3(0f, -0.32f, 0f);
        rightHand.transform.localScale = new Vector3(0.09f, 0.10f, 0.09f);
        AssignColor(rightHand, skinColor);

        GameObject waterCan = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        waterCan.name = "WateringCanProp";
        waterCan.transform.SetParent(rightArmPivot.transform, false);
        waterCan.transform.localPosition = new Vector3(0.05f, -0.38f, 0.18f);
        waterCan.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
        waterCan.transform.localScale = new Vector3(0.18f, 0.14f, 0.18f);
        AssignColor(waterCan, new Color(0.26f, 0.54f, 0.72f));
        waterCan.SetActive(false);

        GameObject axe = new GameObject("AxeProp");
        axe.transform.SetParent(rightArmPivot.transform, false);
        axe.transform.localPosition = new Vector3(0.08f, -0.28f, 0.15f);

        GameObject axeHandle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        axeHandle.name = "Handle";
        axeHandle.transform.SetParent(axe.transform, false);
        axeHandle.transform.localPosition = new Vector3(0f, -0.05f, 0f);
        axeHandle.transform.localScale = new Vector3(0.04f, 0.35f, 0.04f);
        AssignColor(axeHandle, new Color(0.38f, 0.24f, 0.16f));

        GameObject axeHead = GameObject.CreatePrimitive(PrimitiveType.Cube);
        axeHead.name = "AxeBlade";
        axeHead.transform.SetParent(axe.transform, false);
        axeHead.transform.localPosition = new Vector3(0f, 0.22f, 0.08f);
        axeHead.transform.localScale = new Vector3(0.06f, 0.12f, 0.18f);
        AssignColor(axeHead, new Color(0.68f, 0.74f, 0.78f));
        axe.SetActive(false);

        GameObject leftLeg = GameObject.CreatePrimitive(PrimitiveType.Cube);
        leftLeg.name = "LeftLeg";
        leftLeg.transform.SetParent(byanObj.transform, false);
        leftLeg.transform.localPosition = new Vector3(-0.12f, 0.20f, 0f);
        leftLeg.transform.localScale = new Vector3(0.15f, 0.38f, 0.16f);
        AssignColor(leftLeg, slacksColor);

        GameObject rightLeg = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rightLeg.name = "RightLeg";
        rightLeg.transform.SetParent(byanObj.transform, false);
        rightLeg.transform.localPosition = new Vector3(0.12f, 0.20f, 0f);
        rightLeg.transform.localScale = new Vector3(0.15f, 0.38f, 0.16f);
        AssignColor(rightLeg, slacksColor);

        SerializedObject so = new SerializedObject(byanController);
        so.FindProperty("headTransform").objectReferenceValue = head.transform;
        so.FindProperty("torsoTransform").objectReferenceValue = torso.transform;
        so.FindProperty("leftArmPivot").objectReferenceValue = leftArmPivot.transform;
        so.FindProperty("rightArmPivot").objectReferenceValue = rightArmPivot.transform;
        so.FindProperty("leftLegTransform").objectReferenceValue = leftLeg.transform;
        so.FindProperty("rightLegTransform").objectReferenceValue = rightLeg.transform;
        so.FindProperty("wateringCanProp").objectReferenceValue = waterCan;
        so.FindProperty("axeProp").objectReferenceValue = axe;
        so.ApplyModifiedProperties();
    }

    private static void SetupGovernmentTruck(out TruckController truckController)
    {
        GameObject existingTruck = GameObject.Find("GovernmentTruck");
        if (existingTruck != null)
        {
            UnityEngine.Object.DestroyImmediate(existingTruck);
        }

        GameObject truckObj = new GameObject("GovernmentTruck");
        truckObj.transform.position = new Vector3(12.0f, 0f, 0.70f);
        truckObj.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

        truckController = truckObj.AddComponent<TruckController>();

        Color chassisDark = new Color(0.14f, 0.16f, 0.18f);
        Color cabinGreen = new Color(0.12f, 0.40f, 0.20f);
        Color windowCyan = new Color(0.60f, 0.82f, 0.92f);
        Color woodBed = new Color(0.40f, 0.26f, 0.16f);
        Color wheelBlack = new Color(0.10f, 0.10f, 0.12f);
        Color hubcapSilver = new Color(0.75f, 0.78f, 0.82f);
        Color headlightYellow = new Color(1.0f, 0.92f, 0.40f);

        Texture2D barkTex = PixelTextureGenerator.CreateBarkTexture();

        GameObject chassis = GameObject.CreatePrimitive(PrimitiveType.Cube);
        chassis.name = "Chassis";
        chassis.transform.SetParent(truckObj.transform, false);
        chassis.transform.localPosition = new Vector3(0f, 0.28f, 0f);
        chassis.transform.localScale = new Vector3(3.2f, 0.16f, 1.25f);
        AssignColor(chassis, chassisDark);

        GameObject cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cabin.name = "Cabin";
        cabin.transform.SetParent(truckObj.transform, false);
        cabin.transform.localPosition = new Vector3(0.90f, 0.80f, 0f);
        cabin.transform.localScale = new Vector3(1.20f, 0.95f, 1.22f);
        AssignColor(cabin, cabinGreen);

        GameObject roofCap = GameObject.CreatePrimitive(PrimitiveType.Cube);
        roofCap.name = "RoofCap";
        roofCap.transform.SetParent(cabin.transform, false);
        roofCap.transform.localPosition = new Vector3(0f, 0.52f, 0f);
        roofCap.transform.localScale = new Vector3(1.04f, 0.10f, 1.04f);
        AssignColor(roofCap, new Color(0.92f, 0.94f, 0.90f));

        GameObject windshield = GameObject.CreatePrimitive(PrimitiveType.Cube);
        windshield.name = "Windshield";
        windshield.transform.SetParent(cabin.transform, false);
        windshield.transform.localPosition = new Vector3(0.52f, 0.10f, 0f);
        windshield.transform.localScale = new Vector3(0.06f, 0.45f, 0.90f);
        AssignColor(windshield, windowCyan);

        GameObject sideWinL = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sideWinL.name = "SideWindowL";
        sideWinL.transform.SetParent(cabin.transform, false);
        sideWinL.transform.localPosition = new Vector3(0.05f, 0.10f, 0.52f);
        sideWinL.transform.localScale = new Vector3(0.48f, 0.40f, 0.05f);
        AssignColor(sideWinL, windowCyan);

        GameObject sideWinR = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sideWinR.name = "SideWindowR";
        sideWinR.transform.SetParent(cabin.transform, false);
        sideWinR.transform.localPosition = new Vector3(0.05f, 0.10f, -0.52f);
        sideWinR.transform.localScale = new Vector3(0.48f, 0.40f, 0.05f);
        AssignColor(sideWinR, windowCyan);

        GameObject bumper = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bumper.name = "FrontBumper";
        bumper.transform.SetParent(truckObj.transform, false);
        bumper.transform.localPosition = new Vector3(1.56f, 0.26f, 0f);
        bumper.transform.localScale = new Vector3(0.16f, 0.18f, 1.35f);
        AssignColor(bumper, new Color(0.24f, 0.26f, 0.28f));

        GameObject headlightsGroup = new GameObject("Headlights");
        headlightsGroup.transform.SetParent(truckObj.transform, false);

        GameObject lightL = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lightL.name = "HeadlightL";
        lightL.transform.SetParent(headlightsGroup.transform, false);
        lightL.transform.localPosition = new Vector3(1.52f, 0.48f, 0.45f);
        lightL.transform.localScale = new Vector3(0.08f, 0.14f, 0.18f);
        AssignColor(lightL, headlightYellow);

        GameObject lightR = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lightR.name = "HeadlightR";
        lightR.transform.SetParent(headlightsGroup.transform, false);
        lightR.transform.localPosition = new Vector3(1.52f, 0.48f, -0.45f);
        lightR.transform.localScale = new Vector3(0.08f, 0.14f, 0.18f);
        AssignColor(lightR, headlightYellow);

        GameObject bed = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bed.name = "CargoBedFloor";
        bed.transform.SetParent(truckObj.transform, false);
        bed.transform.localPosition = new Vector3(-0.60f, 0.40f, 0f);
        bed.transform.localScale = new Vector3(1.90f, 0.12f, 1.28f);
        AssignColor(bed, woodBed);

        GameObject headboard = GameObject.CreatePrimitive(PrimitiveType.Cube);
        headboard.name = "BedHeadboard";
        headboard.transform.SetParent(truckObj.transform, false);
        headboard.transform.localPosition = new Vector3(0.32f, 0.68f, 0f);
        headboard.transform.localScale = new Vector3(0.08f, 0.60f, 1.28f);
        AssignColor(headboard, woodBed);

        GameObject railL = GameObject.CreatePrimitive(PrimitiveType.Cube);
        railL.name = "BedRailL";
        railL.transform.SetParent(truckObj.transform, false);
        railL.transform.localPosition = new Vector3(-0.60f, 0.58f, 0.62f);
        railL.transform.localScale = new Vector3(1.90f, 0.35f, 0.06f);
        AssignColor(railL, woodBed);

        GameObject railR = GameObject.CreatePrimitive(PrimitiveType.Cube);
        railR.name = "BedRailR";
        railR.transform.SetParent(truckObj.transform, false);
        railR.transform.localPosition = new Vector3(-0.60f, 0.58f, -0.62f);
        railR.transform.localScale = new Vector3(1.90f, 0.35f, 0.06f);
        AssignColor(railR, woodBed);

        GameObject cargoLog = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cargoLog.name = "CargoLog";
        cargoLog.transform.SetParent(truckObj.transform, false);
        cargoLog.transform.localPosition = new Vector3(-0.60f, 0.58f, 0f);
        cargoLog.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        cargoLog.transform.localScale = new Vector3(0.24f, 0.85f, 0.24f);
        AssignTextureAndColor(cargoLog, barkTex, Color.white, new Vector2(1f, 3f));
        cargoLog.SetActive(false);

        GameObject exhaustObj = new GameObject("ExhaustPipe");
        exhaustObj.transform.SetParent(truckObj.transform, false);
        exhaustObj.transform.localPosition = new Vector3(0.28f, 0.85f, -0.65f);

        GameObject pipeCyl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pipeCyl.name = "Pipe";
        pipeCyl.transform.SetParent(exhaustObj.transform, false);
        pipeCyl.transform.localScale = new Vector3(0.06f, 0.35f, 0.06f);
        AssignColor(pipeCyl, new Color(0.22f, 0.24f, 0.26f));

        ParticleSystem exhaustPs = exhaustObj.AddComponent<ParticleSystem>();
        exhaustPs.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var em = exhaustPs.main;
        em.playOnAwake = false;
        em.duration = 1.0f;
        em.loop = true;
        em.startLifetime = 0.6f;
        em.startSpeed = 1.2f;
        em.startSize = 0.12f;
        em.startColor = new Color(0.75f, 0.78f, 0.80f, 0.45f);
        em.playOnAwake = false;

        var emEmission = exhaustPs.emission;
        emEmission.rateOverTime = 12f;

        var emShape = exhaustPs.shape;
        emShape.shapeType = ParticleSystemShapeType.Cone;
        emShape.angle = 15f;
        emShape.radius = 0.04f;
        emShape.rotation = new Vector3(-90f, 0f, 0f);

        AssignParticleMaterial(exhaustPs, new Color(0.75f, 0.78f, 0.80f, 0.45f));

        Vector3[] wheelPositions = new Vector3[]
        {
            new Vector3(1.05f, 0.22f, 0.66f),
            new Vector3(1.05f, 0.22f, -0.66f),
            new Vector3(-0.35f, 0.22f, 0.66f),
            new Vector3(-0.35f, 0.22f, -0.66f),
            new Vector3(-0.95f, 0.22f, 0.66f),
            new Vector3(-0.95f, 0.22f, -0.66f)
        };

        Transform[] wheelTransforms = new Transform[wheelPositions.Length];

        for (int i = 0; i < wheelPositions.Length; i++)
        {
            GameObject wheelObj = new GameObject($"Wheel_{i}");
            wheelObj.transform.SetParent(truckObj.transform, false);
            wheelObj.transform.localPosition = wheelPositions[i];
            wheelObj.transform.localRotation = Quaternion.identity;

            GameObject tire = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tire.name = "Tire";
            tire.transform.SetParent(wheelObj.transform, false);
            tire.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            tire.transform.localScale = new Vector3(0.44f, 0.12f, 0.44f);
            AssignColor(tire, wheelBlack);

            GameObject hub = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            hub.name = "Hubcap";
            hub.transform.SetParent(tire.transform, false);
            hub.transform.localPosition = new Vector3(0f, 0.52f, 0f);
            hub.transform.localScale = new Vector3(0.50f, 0.10f, 0.50f);
            AssignColor(hub, hubcapSilver);

            wheelTransforms[i] = wheelObj.transform;
        }

        SerializedObject so = new SerializedObject(truckController);
        SerializedProperty wp = so.FindProperty("wheels");
        wp.arraySize = wheelTransforms.Length;
        for (int i = 0; i < wheelTransforms.Length; i++)
        {
            wp.GetArrayElementAtIndex(i).objectReferenceValue = wheelTransforms[i];
        }
        so.FindProperty("cargoLog").objectReferenceValue = cargoLog.transform;
        so.FindProperty("exhaustParticles").objectReferenceValue = exhaustPs;
        so.FindProperty("headlights").objectReferenceValue = headlightsGroup;
        so.ApplyModifiedProperties();

        truckObj.SetActive(false);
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

    private static ParticleSystem CreatePlantDustEffect(string name, Vector3 pos, Color color, int burstCount)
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
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.playOnAwake = false;
        main.duration = 0.5f;
        main.loop = false;
        main.startLifetime = 0.5f;
        main.startSpeed = 1.8f;
        main.startSize = 0.12f;
        main.startColor = color;
        main.playOnAwake = false;

        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, burstCount) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.25f;

        AssignParticleMaterial(ps, color);
        return ps;
    }

    private static ParticleSystem CreateExpLevelUpParticleEffect(string name, Vector3 pos, int burstCount)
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
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.playOnAwake = false;
        main.duration = 0.85f;
        main.loop = false;
        main.startLifetime = 0.85f;
        main.startSpeed = 3.8f;
        main.startSize = 0.16f;
        main.startColor = new Color(0.98f, 0.88f, 0.22f);
        main.gravityModifier = -0.1f;
        main.playOnAwake = false;

        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, burstCount) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 24f;
        shape.radius = 0.35f;
        shape.rotation = new Vector3(-90f, 0f, 0f);

        AssignParticleMaterial(ps, new Color(0.98f, 0.88f, 0.22f));
        return ps;
    }

    private static ParticleSystem CreateChopWoodEffect(string name, Vector3 pos, Color color, int burstCount)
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
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.playOnAwake = false;
        main.duration = 0.5f;
        main.loop = false;
        main.startLifetime = 0.55f;
        main.startSpeed = 2.6f;
        main.startSize = 0.14f;
        main.startColor = color;
        main.playOnAwake = false;

        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, burstCount) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.25f;

        AssignParticleMaterial(ps, color);
        return ps;
    }

    private static void AssignParticleMaterial(ParticleSystem ps, Color color)
    {
        ParticleSystemRenderer psr = ps.GetComponent<ParticleSystemRenderer>();
        if (psr == null) return;

        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit") 
                     ?? Shader.Find("Universal Render Pipeline/Unlit") 
                     ?? Shader.Find("Sprites/Default");
        Material mat = new Material(shader);
        mat.color = color;
        psr.sharedMaterial = mat;
    }

    private static void SetupUI(out Canvas canvas, out Button primaryBtn, out TMP_Text primaryBtnText, out Button axeBtn, out TMP_Text growthText,
                                out Button timeCycleBtn, out TMP_Text timeCycleBtnText,
                                out GameObject dialoguePanel, out TMP_Text speakerText, out TMP_Text dialogueBodyText, out Button dialogueNextBtn, out TMP_Text dialogueNextBtnText,
                                out GameObject creditsPanel, out Button creditsOpenBtn, out Button creditsCloseBtn, out TMP_Text teamText, out Button exitBtn,
                                out TMP_FontAsset headerFont, out TMP_FontAsset captionFont)
    {
        headerFont = GetOrCreateFontAsset("Assets/Fonts/PressStart2P-Regular.ttf", "Assets/Fonts/PressStart2P - SDF.asset", "PressStart2P");
        captionFont = GetOrCreateFontAsset("Assets/Fonts/GeistPixel-Regular.ttf", "Assets/Fonts/GeistPixel - SDF.asset", "GeistPixel");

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
        topRt.sizeDelta = new Vector2(0f, 68f);

        Image topBarBg = topBar.AddComponent<Image>();
        topBarBg.color = new Color(0.06f, 0.09f, 0.12f, 0.92f);

        GameObject titleObj = new GameObject("TitleText", typeof(RectTransform));
        titleObj.transform.SetParent(topBar.transform, false);
        RectTransform titleRt = titleObj.GetComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0f, 0.5f);
        titleRt.anchorMax = new Vector2(0f, 0.5f);
        titleRt.pivot = new Vector2(0f, 0.5f);
        titleRt.anchoredPosition = new Vector2(28f, 0f);
        titleRt.sizeDelta = new Vector2(580f, 44f);
        TMP_Text titleText = titleObj.AddComponent<TextMeshProUGUI>();
        if (headerFont != null) titleText.font = headerFont;
        titleText.text = "Plantopia: Pine Tree Life Cycle";
        titleText.fontSize = 13;
        titleText.fontStyle = FontStyles.Normal;
        titleText.textWrappingMode = TextWrappingModes.NoWrap;
        titleText.color = new Color(0.98f, 0.98f, 0.98f);

        GameObject growthObj = new GameObject("GrowthProgressText", typeof(RectTransform));
        growthObj.transform.SetParent(topBar.transform, false);
        RectTransform growthRt = growthObj.GetComponent<RectTransform>();
        growthRt.anchorMin = new Vector2(0.5f, 0.5f);
        growthRt.anchorMax = new Vector2(0.5f, 0.5f);
        growthRt.pivot = new Vector2(0.5f, 0.5f);
        growthRt.anchoredPosition = new Vector2(0f, 0f);
        growthRt.sizeDelta = new Vector2(460f, 44f);
        growthText = growthObj.AddComponent<TextMeshProUGUI>();
        if (captionFont != null) growthText.font = captionFont;
        growthText.text = "Stage: Ready to Plant (0/3)";
        growthText.fontSize = 18;
        growthText.fontStyle = FontStyles.Bold;
        growthText.alignment = TextAlignmentOptions.Center;
        growthText.color = new Color(0.80f, 0.95f, 0.82f);

        timeCycleBtn = CreateUIButton(topBar.transform, "TimeCycleButton", "Afternoon [Auto]", new Vector2(1f, 0.5f), new Vector2(-310f, 0f), new Vector2(145f, 44f), new Color(0.16f, 0.28f, 0.38f), captionFont, 14f);
        timeCycleBtnText = timeCycleBtn.GetComponentInChildren<TMP_Text>();

        creditsOpenBtn = CreateUIButton(topBar.transform, "CreditsButton", "Credits", new Vector2(1f, 0.5f), new Vector2(-170f, 0f), new Vector2(115f, 44f), new Color(0.18f, 0.32f, 0.36f), captionFont, 16f);
        exitBtn = CreateUIButton(topBar.transform, "ExitButton", "Exit", new Vector2(1f, 0.5f), new Vector2(-40f, 0f), new Vector2(100f, 44f), new Color(0.35f, 0.22f, 0.26f), captionFont, 16f);

        dialoguePanel = new GameObject("DialogueBox", typeof(RectTransform));
        dialoguePanel.transform.SetParent(canvasObj.transform, false);
        RectTransform diagRt = dialoguePanel.GetComponent<RectTransform>();
        diagRt.anchorMin = new Vector2(0.5f, 1f);
        diagRt.anchorMax = new Vector2(0.5f, 1f);
        diagRt.pivot = new Vector2(0.5f, 1f);
        diagRt.anchoredPosition = new Vector2(0f, -80f);
        diagRt.sizeDelta = new Vector2(940f, 150f);

        Image diagBg = dialoguePanel.AddComponent<Image>();
        diagBg.color = new Color(0.08f, 0.12f, 0.16f, 0.94f);

        GameObject badgeObj = new GameObject("SpeakerBadge", typeof(RectTransform));
        badgeObj.transform.SetParent(dialoguePanel.transform, false);
        RectTransform badgeRt = badgeObj.GetComponent<RectTransform>();
        badgeRt.anchorMin = new Vector2(0f, 1f);
        badgeRt.anchorMax = new Vector2(0f, 1f);
        badgeRt.pivot = new Vector2(0f, 1f);
        badgeRt.anchoredPosition = new Vector2(30f, -14f);
        badgeRt.sizeDelta = new Vector2(130f, 32f);

        Image badgeBg = badgeObj.AddComponent<Image>();
        badgeBg.color = new Color(0.14f, 0.45f, 0.24f);

        GameObject speakerLabelObj = new GameObject("SpeakerText", typeof(RectTransform));
        speakerLabelObj.transform.SetParent(badgeObj.transform, false);
        RectTransform slRt = speakerLabelObj.GetComponent<RectTransform>();
        slRt.anchorMin = Vector2.zero;
        slRt.anchorMax = Vector2.one;
        slRt.sizeDelta = Vector2.zero;
        speakerText = speakerLabelObj.AddComponent<TextMeshProUGUI>();
        if (headerFont != null) speakerText.font = headerFont;
        speakerText.text = "Byan";
        speakerText.fontSize = 13;
        speakerText.fontStyle = FontStyles.Normal;
        speakerText.alignment = TextAlignmentOptions.Center;
        speakerText.color = new Color(0.98f, 0.94f, 0.85f);

        GameObject bodyObj = new GameObject("DialogueBodyText", typeof(RectTransform));
        bodyObj.transform.SetParent(dialoguePanel.transform, false);
        RectTransform bodyRt = bodyObj.GetComponent<RectTransform>();
        bodyRt.anchorMin = new Vector2(0f, 0f);
        bodyRt.anchorMax = new Vector2(1f, 1f);
        bodyRt.pivot = new Vector2(0.5f, 0.5f);
        bodyRt.offsetMin = new Vector2(32f, 18f);
        bodyRt.offsetMax = new Vector2(-165f, -56f);
        dialogueBodyText = bodyObj.AddComponent<TextMeshProUGUI>();
        if (captionFont != null) dialogueBodyText.font = captionFont;
        dialogueBodyText.fontSize = 17;
        dialogueBodyText.lineSpacing = 8f;
        dialogueBodyText.color = new Color(0.95f, 0.97f, 0.98f);

        dialogueNextBtn = CreateUIButton(dialoguePanel.transform, "DialogueNextButton", "Skip >>", new Vector2(1f, 0f), new Vector2(-28f, 18f), new Vector2(125f, 42f), new Color(0.18f, 0.38f, 0.48f), captionFont, 14f);
        dialogueNextBtnText = dialogueNextBtn.GetComponentInChildren<TMP_Text>();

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

        primaryBtn = CreateUIButton(dock.transform, "PrimaryActionButton", "Plant", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(200f, 64f), new Color(0.18f, 0.49f, 0.2f), captionFont, 18f);
        primaryBtnText = primaryBtn.GetComponentInChildren<TMP_Text>();

        axeBtn = CreateUIButton(dock.transform, "AxeActionButton", "Chop", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(200f, 64f), new Color(0.78f, 0.16f, 0.16f), captionFont, 18f);
        axeBtn.interactable = false;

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
        mtRt.sizeDelta = new Vector2(580f, 40f);
        TMP_Text mtText = modalTitle.AddComponent<TextMeshProUGUI>();
        if (headerFont != null) mtText.font = headerFont;
        mtText.text = "DEVELOPMENT TEAM (COMPUTER GRAPHICS)";
        mtText.fontSize = 13;
        mtText.fontStyle = FontStyles.Normal;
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
        if (captionFont != null) teamText.font = captionFont;
        teamText.fontSize = 16;
        teamText.lineSpacing = 14f;
        teamText.color = new Color(0.85f, 0.88f, 0.90f);

        creditsCloseBtn = CreateUIButton(card.transform, "CloseButton", "Close", new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(160f, 48f), new Color(0.25f, 0.52f, 0.32f), captionFont, 16f);

        creditsPanel.SetActive(false);

        // --- Main Menu / Title Screen Panel ---
        GameObject mainMenuPanel = new GameObject("MainMenuPanel", typeof(RectTransform));
        mainMenuPanel.transform.SetParent(canvasObj.transform, false);
        RectTransform menuRt = mainMenuPanel.GetComponent<RectTransform>();
        menuRt.anchorMin = Vector2.zero;
        menuRt.anchorMax = Vector2.one;
        menuRt.sizeDelta = Vector2.zero;

        CanvasGroup menuCg = mainMenuPanel.AddComponent<CanvasGroup>();

        // Subtle dark pixel backdrop vignette
        Image menuBg = mainMenuPanel.AddComponent<Image>();
        menuBg.color = new Color(0.04f, 0.08f, 0.12f, 0.45f);

        // Logo Image
        GameObject logoObj = new GameObject("PlantopiaLogo", typeof(RectTransform));
        logoObj.transform.SetParent(mainMenuPanel.transform, false);
        RectTransform logoRt = logoObj.GetComponent<RectTransform>();
        logoRt.anchorMin = new Vector2(0.5f, 0.5f);
        logoRt.anchorMax = new Vector2(0.5f, 0.5f);
        logoRt.pivot = new Vector2(0.5f, 0.5f);
        logoRt.anchoredPosition = new Vector2(0f, 110f);
        logoRt.sizeDelta = new Vector2(640f, 290f);

        Image logoImg = logoObj.AddComponent<Image>();
        Sprite logoSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/logo.png");
        if (logoSprite != null)
        {
            logoImg.sprite = logoSprite;
            logoImg.preserveAspect = true;
        }

        // Subtitle Text
        GameObject subObj = new GameObject("SubtitleText", typeof(RectTransform));
        subObj.transform.SetParent(mainMenuPanel.transform, false);
        RectTransform subRt = subObj.GetComponent<RectTransform>();
        subRt.anchorMin = new Vector2(0.5f, 0.5f);
        subRt.anchorMax = new Vector2(0.5f, 0.5f);
        subRt.pivot = new Vector2(0.5f, 0.5f);
        subRt.anchoredPosition = new Vector2(0f, -40f);
        subRt.sizeDelta = new Vector2(600f, 40f);
        TMP_Text subText = subObj.AddComponent<TextMeshProUGUI>();
        if (captionFont != null) subText.font = captionFont;
        subText.text = "Pine Tree Life Cycle & Timber Harvesting Simulation";
        subText.fontSize = 16f;
        subText.alignment = TextAlignmentOptions.Center;
        subText.color = new Color(0.85f, 0.95f, 0.88f, 0.95f);

        // Big Retro Pixel PLAY Button
        Button playBtn = CreateUIButton(mainMenuPanel.transform, "PlayButton", "PLAY", new Vector2(0.5f, 0.5f), new Vector2(0f, -125f), new Vector2(260f, 68f), new Color(0.18f, 0.58f, 0.28f), headerFont, 22f);

        // Wire MainMenuManager
        MainMenuManager menuMgr = canvasObj.GetComponent<MainMenuManager>();
        if (menuMgr == null)
        {
            menuMgr = canvasObj.AddComponent<MainMenuManager>();
        }

        SerializedObject menuSo = new SerializedObject(menuMgr);
        menuSo.FindProperty("mainMenuPanel").objectReferenceValue = mainMenuPanel;
        menuSo.FindProperty("menuCanvasGroup").objectReferenceValue = menuCg;
        menuSo.FindProperty("playButton").objectReferenceValue = playBtn;
        menuSo.FindProperty("logoImage").objectReferenceValue = logoImg;
        menuSo.FindProperty("topBarPanel").objectReferenceValue = topBar;
        menuSo.FindProperty("bottomDockPanel").objectReferenceValue = dock;
        menuSo.FindProperty("dialoguePanel").objectReferenceValue = dialoguePanel;
        menuSo.FindProperty("targetCamera").objectReferenceValue = Camera.main;
        menuSo.ApplyModifiedProperties();
    }

    private static Button CreateUIButton(Transform parent, string name, string label, Vector2 anchor, Vector2 pos, Vector2 size, Color bgColor, TMP_FontAsset font = null, float fontSize = 18f)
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
        img.sprite = PixelTextureGenerator.CreatePixelButtonSprite();
        img.type = Image.Type.Sliced;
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
        if (font != null) tmp.font = font;
        tmp.text = label;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;

        return btn;
    }

    private static void SetupGameManager(Button primaryBtn, TMP_Text primaryBtnText, Button axeBtn, TMP_Text growthText,
                                         Button timeCycleBtn, TMP_Text timeCycleBtnText,
                                         GameObject dialoguePanel, TMP_Text speakerText, TMP_Text dialogueBodyText, Button dialogueNextBtn, TMP_Text dialogueNextBtnText,
                                         GameObject creditsPanel, Button creditsOpenBtn, Button creditsCloseBtn, TMP_Text teamText, Button exitBtn,
                                         Transform treeRoot, GameObject seedlingModel, GameObject saplingModel, GameObject youngTreeModel, GameObject matureTreeModel, GameObject felledLogModel,
                                         ByanCharacterController byanController,
                                         ParticleSystem plantPs, ParticleSystem expPs, ParticleSystem chopPs,
                                         Light dirLight, Camera mainCam, GameObject starField, TruckController truckController,
                                         TMP_FontAsset headerFont, TMP_FontAsset captionFont)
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

        DialogueManager diagMgr = gmObj.GetComponent<DialogueManager>();
        if (diagMgr == null)
        {
            diagMgr = gmObj.AddComponent<DialogueManager>();
        }

        SerializedObject diagSo = new SerializedObject(diagMgr);
        diagSo.FindProperty("dialoguePanel").objectReferenceValue = dialoguePanel;
        diagSo.FindProperty("speakerText").objectReferenceValue = speakerText;
        diagSo.FindProperty("bodyText").objectReferenceValue = dialogueBodyText;
        diagSo.FindProperty("nextButton").objectReferenceValue = dialogueNextBtn;
        diagSo.FindProperty("nextButtonText").objectReferenceValue = dialogueNextBtnText;
        if (diagSo.FindProperty("speakerFontAsset") != null) diagSo.FindProperty("speakerFontAsset").objectReferenceValue = headerFont;
        if (diagSo.FindProperty("bodyFontAsset") != null) diagSo.FindProperty("bodyFontAsset").objectReferenceValue = captionFont;
        diagSo.ApplyModifiedProperties();

        DayNightCycleManager dayNightMgr = gmObj.GetComponent<DayNightCycleManager>();
        if (dayNightMgr == null)
        {
            dayNightMgr = gmObj.AddComponent<DayNightCycleManager>();
        }

        SerializedObject dayNightSo = new SerializedObject(dayNightMgr);
        dayNightSo.FindProperty("directionalLight").objectReferenceValue = dirLight;
        dayNightSo.FindProperty("targetCamera").objectReferenceValue = mainCam;
        dayNightSo.FindProperty("starField").objectReferenceValue = starField;
        dayNightSo.ApplyModifiedProperties();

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
        uiSo.FindProperty("timeCycleButton").objectReferenceValue = timeCycleBtn;
        uiSo.FindProperty("timeCycleButtonText").objectReferenceValue = timeCycleBtnText;
        uiSo.FindProperty("dayNightManager").objectReferenceValue = dayNightMgr;
        uiSo.FindProperty("creditsPanel").objectReferenceValue = creditsPanel;
        uiSo.FindProperty("creditsOpenButton").objectReferenceValue = creditsOpenBtn;
        uiSo.FindProperty("creditsCloseButton").objectReferenceValue = creditsCloseBtn;
        uiSo.FindProperty("teamListText").objectReferenceValue = teamText;
        uiSo.FindProperty("exitButton").objectReferenceValue = exitBtn;
        if (uiSo.FindProperty("headerFontAsset") != null) uiSo.FindProperty("headerFontAsset").objectReferenceValue = headerFont;
        if (uiSo.FindProperty("captionFontAsset") != null) uiSo.FindProperty("captionFontAsset").objectReferenceValue = captionFont;

        SerializedProperty tmProp = uiSo.FindProperty("teamMembers");
        if (tmProp != null)
        {
            tmProp.arraySize = 4;
            tmProp.GetArrayElementAtIndex(0).FindPropertyRelative("memberName").stringValue = "Edgar Jason Husin";
            tmProp.GetArrayElementAtIndex(0).FindPropertyRelative("studentId").stringValue = "245150201111047";
            tmProp.GetArrayElementAtIndex(1).FindPropertyRelative("memberName").stringValue = "Muhammad Alif Hisyam";
            tmProp.GetArrayElementAtIndex(1).FindPropertyRelative("studentId").stringValue = "245150207111100";
            tmProp.GetArrayElementAtIndex(2).FindPropertyRelative("memberName").stringValue = "Dave Carnegie Ongsah";
            tmProp.GetArrayElementAtIndex(2).FindPropertyRelative("studentId").stringValue = "245150200111070";
            tmProp.GetArrayElementAtIndex(3).FindPropertyRelative("memberName").stringValue = "Chelsea Kimiko Chan";
            tmProp.GetArrayElementAtIndex(3).FindPropertyRelative("studentId").stringValue = "245150201111023";
        }
        uiSo.ApplyModifiedProperties();

        SerializedObject simSo = new SerializedObject(simMgr);
        simSo.FindProperty("uiManager").objectReferenceValue = uiMgr;
        if (simSo.FindProperty("byanCharacter") != null)
        {
            simSo.FindProperty("byanCharacter").objectReferenceValue = byanController;
        }
        else if (simSo.FindProperty("tibbyCharacter") != null)
        {
            simSo.FindProperty("tibbyCharacter").objectReferenceValue = byanController;
        }
        simSo.FindProperty("dialogueManager").objectReferenceValue = diagMgr;
        simSo.FindProperty("truckController").objectReferenceValue = truckController;
        simSo.FindProperty("primaryActionButton").objectReferenceValue = primaryBtn;
        simSo.FindProperty("axeActionButton").objectReferenceValue = axeBtn;
        simSo.FindProperty("treeRoot").objectReferenceValue = treeRoot;
        simSo.FindProperty("seedlingModel").objectReferenceValue = seedlingModel;
        simSo.FindProperty("saplingModel").objectReferenceValue = saplingModel;
        simSo.FindProperty("youngTreeModel").objectReferenceValue = youngTreeModel;
        simSo.FindProperty("matureTreeModel").objectReferenceValue = matureTreeModel;
        simSo.FindProperty("felledLogModel").objectReferenceValue = felledLogModel;
        simSo.FindProperty("plantParticle").objectReferenceValue = plantPs;
        simSo.FindProperty("waterParticle").objectReferenceValue = expPs;
        simSo.FindProperty("chopParticle").objectReferenceValue = chopPs;
        simSo.ApplyModifiedProperties();

        // Setup AudioManager
        AudioManager audioMgr = gmObj.GetComponent<AudioManager>();
        if (audioMgr == null)
        {
            audioMgr = gmObj.AddComponent<AudioManager>();
        }

        AudioClip bgmClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/backgroundsong-sfx.mp3");
        AudioClip clickClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/buttonclick-sfx.mp3");
        AudioClip plantClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/planting-sfx.mp3");
        AudioClip chopClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/chopping-sfx.mp3");

        SerializedObject audioSo = new SerializedObject(audioMgr);
        if (bgmClip != null) audioSo.FindProperty("bgmClip").objectReferenceValue = bgmClip;
        if (clickClip != null) audioSo.FindProperty("buttonClickClip").objectReferenceValue = clickClip;
        if (plantClip != null) audioSo.FindProperty("plantingClip").objectReferenceValue = plantClip;
        if (chopClip != null) audioSo.FindProperty("choppingClip").objectReferenceValue = chopClip;
        audioSo.ApplyModifiedProperties();

        // Connect MainMenuManager reference to TreeSimulationManager
        MainMenuManager menuMgr = GameObject.FindObjectOfType<MainMenuManager>();
        if (menuMgr != null)
        {
            SerializedObject menuSo = new SerializedObject(menuMgr);
            menuSo.FindProperty("treeSimulationManager").objectReferenceValue = simMgr;
            menuSo.ApplyModifiedProperties();
        }
    }

    public static TMP_FontAsset GetOrCreateFontAsset(string ttfPath, string assetPath, string fontName)
    {
        TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
        if (fontAsset != null)
        {
            return fontAsset;
        }

        Font ttf = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
        if (ttf == null)
        {
            AssetDatabase.ImportAsset(ttfPath, ImportAssetOptions.ForceUpdate);
            ttf = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
        }

        if (ttf != null)
        {
            try
            {
                fontAsset = TMP_FontAsset.CreateFontAsset(ttf);
                if (fontAsset != null)
                {
                    fontAsset.name = fontName;
                    AssetDatabase.CreateAsset(fontAsset, assetPath);
                    if (fontAsset.material != null)
                    {
                        fontAsset.material.name = fontName + " Material";
                        AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
                    }
                    if (fontAsset.atlasTexture != null)
                    {
                        fontAsset.atlasTexture.name = fontName + " Atlas";
                        AssetDatabase.AddObjectToAsset(fontAsset.atlasTexture, fontAsset);
                    }
                    AssetDatabase.SaveAssets();
                    AssetDatabase.Refresh();
                    return fontAsset;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SceneSetupWizard] Could not create TMP_FontAsset for {ttfPath}: {ex.Message}");
            }
        }

        return null;
    }

    [MenuItem("Kompgraf/Apply Custom Fonts (Press Start 2P & Geist Pixel)")]
    public static void ApplyFontsToExistingScene()
    {
        TMP_FontAsset headerFont = GetOrCreateFontAsset("Assets/Fonts/PressStart2P-Regular.ttf", "Assets/Fonts/PressStart2P - SDF.asset", "PressStart2P");
        TMP_FontAsset captionFont = GetOrCreateFontAsset("Assets/Fonts/GeistPixel-Regular.ttf", "Assets/Fonts/GeistPixel - SDF.asset", "GeistPixel");

        if (headerFont == null && captionFont == null)
        {
            EditorUtility.DisplayDialog("Font Setup", "Failed to load/create font assets from Assets/Fonts.", "OK");
            return;
        }

        TextMeshProUGUI[] allTexts = UnityEngine.Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsSortMode.None);
        int headerCount = 0;
        int captionCount = 0;

        foreach (var t in allTexts)
        {
            string n = t.gameObject.name.ToLower();
            string parentName = t.transform.parent != null ? t.transform.parent.gameObject.name.ToLower() : "";

            bool isHeader = n.Contains("title") || n.Contains("speaker") || n.Contains("modaltitle") || parentName.Contains("badge");

            if (isHeader && headerFont != null)
            {
                t.font = headerFont;
                if (t.fontSize > 16) t.fontSize = 13;
                headerCount++;
            }
            else if (captionFont != null)
            {
                t.font = captionFont;
                captionCount++;
            }
            EditorUtility.SetDirty(t);
        }

        UIManager uiMgr = UnityEngine.Object.FindAnyObjectByType<UIManager>();
        if (uiMgr != null)
        {
            SerializedObject so = new SerializedObject(uiMgr);
            if (so.FindProperty("headerFontAsset") != null) so.FindProperty("headerFontAsset").objectReferenceValue = headerFont;
            if (so.FindProperty("captionFontAsset") != null) so.FindProperty("captionFontAsset").objectReferenceValue = captionFont;
            so.ApplyModifiedProperties();
            uiMgr.ApplyFonts();
            EditorUtility.SetDirty(uiMgr);
        }

        DialogueManager diagMgr = UnityEngine.Object.FindAnyObjectByType<DialogueManager>();
        if (diagMgr != null)
        {
            SerializedObject so = new SerializedObject(diagMgr);
            if (so.FindProperty("speakerFontAsset") != null) so.FindProperty("speakerFontAsset").objectReferenceValue = headerFont;
            if (so.FindProperty("bodyFontAsset") != null) so.FindProperty("bodyFontAsset").objectReferenceValue = captionFont;
            so.ApplyModifiedProperties();
            diagMgr.ApplyFonts();
            EditorUtility.SetDirty(diagMgr);
        }

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("Custom Fonts Applied", $"Fonts updated successfully in active scene!\n\n• Headers (Press Start 2P): {headerCount} elements\n• Captions / Regular (Geist Pixel): {captionCount} elements", "OK");
    }

    [InitializeOnLoadMethod]
    private static void PreloadFontsOnEditorLoad()
    {
        EditorApplication.delayCall += () =>
        {
            GetOrCreateFontAsset("Assets/Fonts/PressStart2P-Regular.ttf", "Assets/Fonts/PressStart2P - SDF.asset", "PressStart2P");
            GetOrCreateFontAsset("Assets/Fonts/GeistPixel-Regular.ttf", "Assets/Fonts/GeistPixel - SDF.asset", "GeistPixel");
        };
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
