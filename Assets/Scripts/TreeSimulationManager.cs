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

    [SerializeField] private UIManager uiManager;
    [UnityEngine.Serialization.FormerlySerializedAs("tibbyCharacter")]
    [SerializeField] private ByanCharacterController byanCharacter;
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private TruckController truckController;
    [SerializeField] private Button primaryActionButton;
    [SerializeField] private Button axeActionButton;
    [SerializeField] private bool autoStartIntro = false;

    [SerializeField] private Transform treeRoot;
    [SerializeField] private GameObject seedlingModel;
    [SerializeField] private GameObject saplingModel;
    [SerializeField] private GameObject youngTreeModel;
    [SerializeField] private GameObject matureTreeModel;
    [SerializeField] private GameObject felledLogModel;

    [SerializeField] private Vector3 seedlingScale = new Vector3(0.5f, 0.5f, 0.5f);
    [SerializeField] private Vector3 stage1Scale = new Vector3(0.8f, 0.8f, 0.8f);
    [SerializeField] private Vector3 stage2Scale = new Vector3(1.1f, 1.1f, 1.1f);
    [SerializeField] private Vector3 maxGrownScale = new Vector3(1.35f, 1.35f, 1.35f);
    [SerializeField] private float transitionDuration = 0.5f;

    [SerializeField] private ParticleSystem plantParticle;
    [SerializeField] private ParticleSystem waterParticle;
    [SerializeField] private ParticleSystem chopParticle;

    private TreeState currentStage = TreeState.Empty;
    private int currentWaterCount = 0;
    private const int MaxWaterCount = 3;
    private Coroutine currentAnimationCoroutine;
    private bool isActionInProgress = false;
    private bool isLogTransported = false;

    private const string FactWelcome = "Welcome to Plantopia! I am Byan, your forestry companion. Here, we experience the pine tree life cycle through caring for nature firsthand. Let's start by planting our first seed!";
    private const string FactSeed = "Our pine seed is in the soil! Pine seeds have aerodynamic winged shapes so mountain breezes can carry them to new ground. Now, let's give it water so its roots can wake up!";
    private const string FactSapling = "Look at our little sprout! Its roots are drawing water from the soil while green needles begin photosynthesis. Hands-on care is how every great forest begins!";
    private const string FactYoung = "Our young pine is growing stronger! Its slender waxy needles prevent water loss during hot dry spells and cold mountain frost. One more watering to reach full maturity!";
    private const string FactMature = "Magnificent! A fully grown pine stands tall. In our ecosystem, mature pines capture carbon and generate clean oxygen. When grown sustainably, they also provide vital timber for society.";
    private const string FactHarvest = "Timber harvested responsibly! Sustainable forestry means utilizing wood for human needs while honoring nature through immediate replanting. Let's call the transport truck!";
    private const string FactTruck = "Here is the forestry truck! It transports the timber to the processing center, clearing the soil plot for the next generation of trees.";
    private const string FactReplant = "Timber delivered, and our soil plot is clear! This is the heart of Plantopia: for every tree we harvest, we plant another so our planet stays green forever. Ready to plant again?";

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
        if (autoStartIntro)
        {
            StartGameIntro();
        }
    }

    public void StartGameIntro()
    {
        if (dialogueManager != null)
        {
            dialogueManager.ShowDialogue("Byan", FactWelcome);
        }
    }

    public void OnPrimaryActionButtonClicked()
    {
        if (isActionInProgress)
        {
            return;
        }

        if (currentStage == TreeState.Empty)
        {
            if (byanCharacter != null)
            {
                isActionInProgress = true;
                byanCharacter.PlayPlantAnimation(() =>
                {
                    AudioManager.Instance?.PlayPlanting();
                    PlantSeed();
                    isActionInProgress = false;
                });
            }
            else
            {
                AudioManager.Instance?.PlayPlanting();
                PlantSeed();
            }
        }
        else if (currentStage == TreeState.Felled)
        {
            if (!isLogTransported)
            {
                TransportLogWithTruck();
            }
            else
            {
                if (byanCharacter != null)
                {
                    isActionInProgress = true;
                    byanCharacter.PlayPlantAnimation(() =>
                    {
                        AudioManager.Instance?.PlayPlanting();
                        PlantSeed();
                        isActionInProgress = false;
                    });
                }
                else
                {
                    AudioManager.Instance?.PlayPlanting();
                    PlantSeed();
                }
            }
        }
        else if (currentStage != TreeState.MaxGrown)
        {
            if (byanCharacter != null)
            {
                isActionInProgress = true;
                byanCharacter.PlayWaterAnimation(() =>
                {
                    WaterTree();
                    isActionInProgress = false;
                });
            }
            else
            {
                WaterTree();
            }
        }
    }

    public void OnAxeButtonClicked()
    {
        if (isActionInProgress)
        {
            return;
        }

        // Axe is ONLY allowed at maximum growth stage
        if (currentStage != TreeState.MaxGrown)
        {
            return;
        }

        AudioManager.Instance?.PlayChopping();

        if (byanCharacter != null)
        {
            isActionInProgress = true;
            byanCharacter.PlayChopAnimation(
                () => { ChopTree(); },
                () => { isActionInProgress = false; }
            );
        }
        else
        {
            ChopTree();
        }
    }

    public void PlantSeed()
    {
        currentStage = TreeState.Seedling;
        currentWaterCount = 0;
        isLogTransported = false;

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
            uiManager.SetAxeButton(false);
            uiManager.UpdateGrowthProgress(currentWaterCount, MaxWaterCount, "Seedling");
        }

        if (dialogueManager != null)
        {
            dialogueManager.ShowDialogue("Byan", FactSeed);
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
        string factText;

        switch (currentWaterCount)
        {
            case 1:
                currentStage = TreeState.Stage1;
                targetScale = stage1Scale;
                stageName = "Sapling (Sprout)";
                factText = FactSapling;
                ActivateStageModel(1);
                break;

            case 2:
                currentStage = TreeState.Stage2;
                targetScale = stage2Scale;
                stageName = "Young Pine (Growing)";
                factText = FactYoung;
                ActivateStageModel(2);
                break;

            default:
                currentStage = TreeState.MaxGrown;
                targetScale = maxGrownScale;
                stageName = "Mature Pine (Ready)";
                factText = FactMature;
                ActivateStageModel(3);
                break;
        }

        StartScaleAnimation(targetScale);

        if (uiManager != null)
        {
            if (currentStage == TreeState.MaxGrown)
            {
                uiManager.SetPrimaryButton("Max Growth", false);
                uiManager.SetAxeButton(true);
            }
            else
            {
                uiManager.SetPrimaryButton("Water", true);
                uiManager.SetAxeButton(false);
            }

            uiManager.UpdateGrowthProgress(currentWaterCount, MaxWaterCount, stageName);
        }

        if (dialogueManager != null)
        {
            dialogueManager.ShowDialogue("Byan", factText);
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
        isLogTransported = false;

        if (currentAnimationCoroutine != null)
        {
            StopCoroutine(currentAnimationCoroutine);
        }

        if (treeRoot != null)
        {
            currentAnimationCoroutine = StartCoroutine(AnimateTreeFallSequence(treeRoot));
        }
        else
        {
            ResetToEmpty();
        }

        if (uiManager != null)
        {
            uiManager.SetPrimaryButton("Transport Wood", true);
            uiManager.SetAxeButton(false);
            uiManager.UpdateGrowthProgress(0, MaxWaterCount, "Felled Log (Harvest)");
        }
    }

    public void TransportLogWithTruck()
    {
        if (truckController == null)
        {
            isLogTransported = true;
            if (uiManager != null)
            {
                uiManager.SetPrimaryButton("Plant Again", true);
            }
            return;
        }

        isActionInProgress = true;
        if (uiManager != null)
        {
            uiManager.SetPrimaryButton("Transporting...", false);
        }

        if (dialogueManager != null)
        {
            dialogueManager.ShowDialogue("Byan", FactTruck);
        }

        Transform logObj = null;
        if (felledLogModel != null)
        {
            Transform found = felledLogModel.transform.Find("FelledLog");
            logObj = (found != null) ? found : felledLogModel.transform;
        }

        truckController.ExecuteTransportSequence(logObj, () =>
        {
            isLogTransported = true;
            isActionInProgress = false;

            if (uiManager != null)
            {
                uiManager.SetPrimaryButton("Plant Again", true);
                uiManager.UpdateGrowthProgress(0, MaxWaterCount, "Clear Land (Reforestation)");
            }

            if (dialogueManager != null)
            {
                dialogueManager.ShowDialogue("Byan", FactReplant);
            }

            if (byanCharacter != null)
            {
                byanCharacter.PlayCelebrateAnimation();
            }
        });
    }

    public void ResetToEmpty()
    {
        currentStage = TreeState.Empty;
        currentWaterCount = 0;
        isLogTransported = false;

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

        if (dialogueManager != null)
        {
            dialogueManager.HideDialogue();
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
            Transform found = felledLogModel.transform.Find("FelledLog");
            if (found != null)
            {
                found.gameObject.SetActive(stageIndex == 4);
                found.localPosition = new Vector3(1.10f, 0.12f, 0f);
            }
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

    private IEnumerator AnimateTreeFallSequence(Transform target)
    {
        float elapsed = 0f;
        float creakDuration = 0.35f;
        while (elapsed < creakDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / creakDuration;
            float angle = Mathf.Lerp(0f, -7f, t * t);
            target.localRotation = Quaternion.Euler(0f, 0f, angle);
            yield return null;
        }

        elapsed = 0f;
        float fallDuration = 0.50f;
        while (elapsed < fallDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fallDuration;
            float fallProgress = Mathf.Pow(t, 2.6f);
            float angle = Mathf.Lerp(-7f, -88f, fallProgress);
            target.localRotation = Quaternion.Euler(0f, 0f, angle);
            yield return null;
        }

        if (chopParticle != null)
        {
            chopParticle.Play();
        }

        elapsed = 0f;
        float bounceDuration = 0.22f;
        while (elapsed < bounceDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / bounceDuration;
            float bounceAngle = Mathf.Sin(t * Mathf.PI) * 4.5f;
            target.localRotation = Quaternion.Euler(0f, 0f, -88f + bounceAngle);
            yield return null;
        }

        target.localRotation = Quaternion.Euler(0f, 0f, -88f);
        yield return new WaitForSeconds(0.25f);

        if (chopParticle != null)
        {
            chopParticle.Play();
        }

        ActivateStageModel(4);
        target.localRotation = Quaternion.identity;
        target.localScale = Vector3.one;

        if (dialogueManager != null)
        {
            dialogueManager.ShowDialogue("Byan", FactHarvest);
        }

        if (uiManager != null)
        {
            uiManager.SetPrimaryButton("Transport Wood", true);
        }

        currentAnimationCoroutine = null;
    }
}
