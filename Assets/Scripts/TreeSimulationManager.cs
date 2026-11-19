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
        MaxGrown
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

    [Header("Growth Scales")]
    [SerializeField] private Vector3 seedlingScale = new Vector3(0.3f, 0.3f, 0.3f);
    [SerializeField] private Vector3 stage1Scale = new Vector3(0.65f, 0.65f, 0.65f);
    [SerializeField] private Vector3 stage2Scale = new Vector3(1.0f, 1.0f, 1.0f);
    [SerializeField] private Vector3 maxGrownScale = new Vector3(1.5f, 1.5f, 1.5f);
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
        if (currentStage == TreeState.Empty)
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
        if (currentStage == TreeState.Empty)
        {
            return;
        }

        ChopTree();
    }

    private void PlantSeed()
    {
        currentStage = TreeState.Seedling;
        currentWaterCount = 0;

        if (treeRoot != null)
        {
            treeRoot.gameObject.SetActive(true);
            treeRoot.localScale = Vector3.zero;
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

    private void WaterTree()
    {
        if (currentStage == TreeState.MaxGrown || currentStage == TreeState.Empty)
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
                stageName = "Sapling";
                ActivateStageModel(1);
                break;

            case 2:
                currentStage = TreeState.Stage2;
                targetScale = stage2Scale;
                stageName = "Young Tree";
                ActivateStageModel(2);
                break;

            default:
                currentStage = TreeState.MaxGrown;
                targetScale = maxGrownScale;
                stageName = "Mature Tree";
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

    private void ChopTree()
    {
        if (chopParticle != null)
        {
            chopParticle.Play();
        }

        currentStage = TreeState.Empty;
        currentWaterCount = 0;

        if (currentAnimationCoroutine != null)
        {
            StopCoroutine(currentAnimationCoroutine);
        }

        if (treeRoot != null)
        {
            currentAnimationCoroutine = StartCoroutine(AnimateChop(treeRoot, transitionDuration));
        }
        else
        {
            ResetToEmpty();
        }

        if (uiManager != null)
        {
            uiManager.SetPrimaryButton("Seed", true);
            uiManager.SetAxeButton(false);
            uiManager.UpdateGrowthProgress(0, MaxWaterCount, "Empty Plot");
        }
    }

    private void ResetToEmpty()
    {
        currentStage = TreeState.Empty;
        currentWaterCount = 0;

        if (treeRoot != null)
        {
            treeRoot.localScale = Vector3.zero;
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

    private void ActivateStageModel(int stageIndex)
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

    private IEnumerator AnimateChop(Transform target, float duration)
    {
        Vector3 initialScale = target.localScale;
        Quaternion initialRotation = target.localRotation;
        Quaternion targetRotation = initialRotation * Quaternion.Euler(0f, 0f, 70f);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            target.localScale = Vector3.Lerp(initialScale, Vector3.zero, progress);
            target.localRotation = Quaternion.Slerp(initialRotation, targetRotation, progress);
            yield return null;
        }

        target.localScale = Vector3.zero;
        target.localRotation = initialRotation;
        target.gameObject.SetActive(false);
        currentAnimationCoroutine = null;
    }
}
