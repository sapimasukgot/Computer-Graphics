using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TreeSimulationManager : MonoBehaviour
{
    public enum TreeState
    {
        Empty,
        Seedling,
        Stage1,
        Stage2,
        MaxGrown,
        Felled
    }

    [Header("Simulation References")]
    [SerializeField] private UIManager uiManager;
    [SerializeField] private Button primaryActionButton;
    [SerializeField] private Button axeActionButton;

    [Header("Tree Objects and Transforms")]
    [SerializeField] private Transform treeRoot;
    [SerializeField] private GameObject seedlingModel;
    [SerializeField] private GameObject saplingModel;
    [SerializeField] private GameObject youngTreeModel;
    [SerializeField] private GameObject matureTreeModel;
    [SerializeField] private GameObject felledLogModel;

    [Header("Growth Scales")]
    [SerializeField] private Vector3 seedlingScale = new Vector3(0.5f, 0.5f, 0.5f);
    [SerializeField] private Vector3 stage1Scale = new Vector3(0.8f, 0.8f, 0.8f);
    [SerializeField] private Vector3 stage2Scale = new Vector3(1.1f, 1.1f, 1.1f);
    [SerializeField] private Vector3 maxGrownScale = new Vector3(1.4f, 1.4f, 1.4f);
    [SerializeField] private float transitionDuration = 0.5f;

    [Header("Particle Effects")]
    [SerializeField] private ParticleSystem plantParticle;
    [SerializeField] private ParticleSystem waterParticle;
    [SerializeField] private ParticleSystem chopParticle;

    private TreeState currentStage = TreeState.Empty;
    private int currentWaterCount = 0;
    private const int MaxWaterCount = 3;
    private Coroutine currentAnimationCoroutine;

    public TreeState CurrentStage => currentStage;
    public int CurrentWaterCount => currentWaterCount;

    private void Awake()
    {
        if (primaryActionButton != null)
        {
            primaryActionButton.onClick.AddListener(OnPrimaryActionButtonClicked);
        }

        if (axeActionButton != null)
        {
            axeActionButton.onClick.AddListener(OnAxeButtonClicked);
        }
    }

    private void Start()
    {
        ResetToEmpty();
    }

    public void OnPrimaryActionButtonClicked()
    {
        if (currentStage == TreeState.Empty || currentStage == TreeState.Felled)
        {
            PlantSeed();
        }
        else if (currentStage != TreeState.MaxGrown)
        {
            WaterTree();
        }
    }

    public void OnAxeButtonClicked()
    {
        if (currentStage == TreeState.Empty || currentStage == TreeState.Felled)
        {
            return;
        }

        ChopTree();
    }

    public void PlantSeed()
    {
        currentStage = TreeState.Seedling;
        currentWaterCount = 0;

        if (treeRoot != null)
        {
            treeRoot.gameObject.SetActive(true);
            treeRoot.localScale = Vector3.zero;
            treeRoot.localRotation = Quaternion.identity;
            StartScaleAnimation(seedlingScale);
        }

        ActivateStageModel(0);

        if (plantParticle != null)
        {
            plantParticle.Play();
        }

        if (uiManager != null)
        {
            uiManager.SetPrimaryButton("Water", true);
            uiManager.SetAxeButton(true);
            uiManager.UpdateGrowthProgress(currentWaterCount, MaxWaterCount, "Seedling");
        }
    }

    public void WaterTree()
    {
        if (currentStage == TreeState.MaxGrown || currentStage == TreeState.Empty || currentStage == TreeState.Felled)
        {
            return;
        }

        currentWaterCount++;

        if (waterParticle != null)
        {
            waterParticle.Play();
        }

        Vector3 targetScale;
        string stageName;

        switch (currentWaterCount)
        {
            case 1:
                currentStage = TreeState.Stage1;
                targetScale = stage1Scale;
                stageName = "Sapling (Tunas Cemara)";
                ActivateStageModel(1);
                break;

            case 2:
                currentStage = TreeState.Stage2;
                targetScale = stage2Scale;
                stageName = "Young Pine (Batang Kecil)";
                ActivateStageModel(2);
                break;

            default:
                currentStage = TreeState.MaxGrown;
                targetScale = maxGrownScale;
                stageName = "Mature Pine (Cemara Dewasa)";
                ActivateStageModel(3);
                break;
        }

        StartScaleAnimation(targetScale);

        if (uiManager != null)
        {
            if (currentStage == TreeState.MaxGrown)
            {
                uiManager.SetPrimaryButton("Max Growth", false);
            }
            else
            {
                uiManager.SetPrimaryButton("Water", true);
            }

            uiManager.UpdateGrowthProgress(currentWaterCount, MaxWaterCount, stageName);
        }
    }

    public void ChopTree()
    {
        if (chopParticle != null)
        {
            chopParticle.Play();
        }

        currentStage = TreeState.Felled;
        currentWaterCount = 0;

        if (currentAnimationCoroutine != null)
        {
            StopCoroutine(currentAnimationCoroutine);
        }

        if (treeRoot != null)
        {
            currentAnimationCoroutine = StartCoroutine(AnimateChopWithLog(treeRoot, transitionDuration));
        }
        else
        {
            ResetToEmpty();
        }

        if (uiManager != null)
        {
            uiManager.SetPrimaryButton("Plant Again", true);
            uiManager.SetAxeButton(false);
            uiManager.UpdateGrowthProgress(0, MaxWaterCount, "Felled Log (Panen)");
        }
    }

    public void ResetToEmpty()
    {
        currentStage = TreeState.Empty;
        currentWaterCount = 0;

        if (treeRoot != null)
        {
            treeRoot.localScale = Vector3.zero;
            treeRoot.localRotation = Quaternion.identity;
            treeRoot.gameObject.SetActive(false);
        }

        ActivateStageModel(-1);

        if (uiManager != null)
        {
            uiManager.SetPrimaryButton("Seed", true);
            uiManager.SetAxeButton(false);
            uiManager.UpdateGrowthProgress(0, MaxWaterCount, "Empty Plot");
        }
    }

    public void ActivateStageModel(int stageIndex)
    {
        if (seedlingModel != null)
        {
            seedlingModel.SetActive(stageIndex == 0);
        }

        if (saplingModel != null)
        {
            saplingModel.SetActive(stageIndex == 1);
        }

        if (youngTreeModel != null)
        {
            youngTreeModel.SetActive(stageIndex == 2);
        }

        if (matureTreeModel != null)
        {
            matureTreeModel.SetActive(stageIndex == 3);
        }

        if (felledLogModel != null)
        {
            felledLogModel.SetActive(stageIndex == 4);
        }
    }

    private void StartScaleAnimation(Vector3 targetScale)
    {
        if (treeRoot == null)
        {
            return;
        }

        if (currentAnimationCoroutine != null)
        {
            StopCoroutine(currentAnimationCoroutine);
        }

        currentAnimationCoroutine = StartCoroutine(AnimateScale(treeRoot, targetScale, transitionDuration));
    }

    private IEnumerator AnimateScale(Transform target, Vector3 targetScale, float duration)
    {
        Vector3 initialScale = target.localScale;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);
            target.localScale = Vector3.LerpUnclamped(initialScale, targetScale, smoothProgress);
            yield return null;
        }

        target.localScale = targetScale;
        currentAnimationCoroutine = null;
    }

    private IEnumerator AnimateChopWithLog(Transform target, float duration)
    {
        Vector3 initialScale = target.localScale;
        Quaternion initialRotation = target.localRotation;
        Quaternion targetRotation = initialRotation * Quaternion.Euler(0f, 0f, 75f);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            target.localRotation = Quaternion.Slerp(initialRotation, targetRotation, progress);
            yield return null;
        }

        // Switch visual from standing mature tree to felled log on the ground
        ActivateStageModel(4);
        target.localRotation = Quaternion.identity;
        target.localScale = Vector3.one;

        currentAnimationCoroutine = null;
    }
}
