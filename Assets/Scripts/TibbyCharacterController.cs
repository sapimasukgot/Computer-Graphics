using System;
using System.Collections;
using UnityEngine;

public class TibbyCharacterController : MonoBehaviour
{
    public enum CharacterState
    {
        Idle,
        Planting,
        Watering,
        Chopping,
        Celebrating
    }

    [SerializeField] private Transform headTransform;
    [SerializeField] private Transform torsoTransform;
    [SerializeField] private Transform leftArmPivot;
    [SerializeField] private Transform rightArmPivot;
    [SerializeField] private Transform leftLegTransform;
    [SerializeField] private Transform rightLegTransform;
    [SerializeField] private GameObject wateringCanProp;
    [SerializeField] private GameObject axeProp;

    private CharacterState currentState = CharacterState.Idle;
    private Coroutine currentActionCoroutine;
    private Vector3 originalLocalPos;
    private Quaternion originalRot;

    public CharacterState CurrentState => currentState;

    private void Awake()
    {
        originalLocalPos = transform.localPosition;
        originalRot = transform.localRotation;
    }

    private void Start()
    {
        SetPropsVisibility(false, false);
    }

    private void Update()
    {
        if (currentState == CharacterState.Idle)
        {
            AnimateIdle();
        }
    }

    private void AnimateIdle()
    {
        float time = Time.time * 2.5f;
        float bob = Mathf.Sin(time) * 0.02f;
        transform.localPosition = originalLocalPos + new Vector3(0f, bob, 0f);

        if (leftArmPivot != null)
        {
            leftArmPivot.localRotation = Quaternion.Euler(Mathf.Sin(time) * 5f, 0f, 6f);
        }

        if (rightArmPivot != null)
        {
            rightArmPivot.localRotation = Quaternion.Euler(-Mathf.Sin(time) * 5f, 0f, -6f);
        }

        if (headTransform != null)
        {
            headTransform.localRotation = Quaternion.Euler(Mathf.Sin(time * 0.7f) * 3f, 0f, 0f);
        }
    }

    public void PlayPlantAnimation(Action onPlantedCallback)
    {
        if (currentActionCoroutine != null)
        {
            StopCoroutine(currentActionCoroutine);
        }
        currentActionCoroutine = StartCoroutine(PlantRoutine(onPlantedCallback));
    }

    public void PlayWaterAnimation(Action onWateredCallback)
    {
        if (currentActionCoroutine != null)
        {
            StopCoroutine(currentActionCoroutine);
        }
        currentActionCoroutine = StartCoroutine(WaterRoutine(onWateredCallback));
    }

    public void PlayChopAnimation(Action onChoppedCallback, Action onCelebratedCallback)
    {
        if (currentActionCoroutine != null)
        {
            StopCoroutine(currentActionCoroutine);
        }
        currentActionCoroutine = StartCoroutine(ChopRoutine(onChoppedCallback, onCelebratedCallback));
    }

    public void PlayCelebrateAnimation()
    {
        if (currentActionCoroutine != null)
        {
            StopCoroutine(currentActionCoroutine);
        }
        currentActionCoroutine = StartCoroutine(CelebrateRoutine(4));
    }

    private IEnumerator PlantRoutine(Action onPlantedCallback)
    {
        currentState = CharacterState.Planting;
        SetPropsVisibility(false, false);

        Vector3 startPos = originalLocalPos;
        Vector3 targetPlantPos = new Vector3(-0.95f, 0f, -0.35f);

        float walkDuration = 0.35f;
        float elapsed = 0f;
        while (elapsed < walkDuration)
        {
            elapsed += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(startPos, targetPlantPos, elapsed / walkDuration);
            yield return null;
        }

        elapsed = 0f;
        float bendDuration = 0.3f;
        while (elapsed < bendDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / bendDuration;
            if (torsoTransform != null) torsoTransform.localRotation = Quaternion.Euler(Mathf.Lerp(0f, 40f, t), 0f, 0f);
            if (leftArmPivot != null) leftArmPivot.localRotation = Quaternion.Euler(Mathf.Lerp(0f, 75f, t), 0f, 0f);
            if (rightArmPivot != null) rightArmPivot.localRotation = Quaternion.Euler(Mathf.Lerp(0f, 75f, t), 0f, 0f);
            yield return null;
        }

        yield return new WaitForSeconds(0.15f);
        onPlantedCallback?.Invoke();
        yield return new WaitForSeconds(0.2f);

        elapsed = 0f;
        while (elapsed < bendDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / bendDuration;
            if (torsoTransform != null) torsoTransform.localRotation = Quaternion.Euler(Mathf.Lerp(40f, 0f, t), 0f, 0f);
            if (leftArmPivot != null) leftArmPivot.localRotation = Quaternion.Euler(Mathf.Lerp(75f, 0f, t), 0f, 0f);
            if (rightArmPivot != null) rightArmPivot.localRotation = Quaternion.Euler(Mathf.Lerp(75f, 0f, t), 0f, 0f);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < walkDuration)
        {
            elapsed += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(targetPlantPos, startPos, elapsed / walkDuration);
            yield return null;
        }

        ResetPose();
        currentState = CharacterState.Idle;
        currentActionCoroutine = null;
    }

    private IEnumerator WaterRoutine(Action onWateredCallback)
    {
        currentState = CharacterState.Watering;

        Vector3 startPos = originalLocalPos;
        Vector3 targetWaterPos = new Vector3(-1.10f, 0f, -0.40f);

        float walkDuration = 0.3f;
        float elapsed = 0f;
        while (elapsed < walkDuration)
        {
            elapsed += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(startPos, targetWaterPos, elapsed / walkDuration);
            yield return null;
        }

        SetPropsVisibility(true, false);

        elapsed = 0f;
        float raiseDuration = 0.3f;
        while (elapsed < raiseDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / raiseDuration;
            if (rightArmPivot != null)
            {
                rightArmPivot.localRotation = Quaternion.Euler(Mathf.Lerp(0f, 75f, t), Mathf.Lerp(0f, 25f, t), 0f);
            }
            yield return null;
        }

        float pourDuration = 0.85f;
        elapsed = 0f;
        onWateredCallback?.Invoke();

        while (elapsed < pourDuration)
        {
            elapsed += Time.deltaTime;
            float shake = Mathf.Sin(elapsed * 12f) * 4f;
            if (rightArmPivot != null)
            {
                rightArmPivot.localRotation = Quaternion.Euler(75f + shake, 25f, 0f);
            }
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < raiseDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / raiseDuration;
            if (rightArmPivot != null)
            {
                rightArmPivot.localRotation = Quaternion.Euler(Mathf.Lerp(75f, 0f, t), Mathf.Lerp(25f, 0f, t), 0f);
            }
            yield return null;
        }

        SetPropsVisibility(false, false);

        elapsed = 0f;
        while (elapsed < walkDuration)
        {
            elapsed += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(targetWaterPos, startPos, elapsed / walkDuration);
            yield return null;
        }

        ResetPose();
        currentState = CharacterState.Idle;
        currentActionCoroutine = null;
    }

    private IEnumerator ChopRoutine(Action onChoppedCallback, Action onCelebratedCallback)
    {
        currentState = CharacterState.Chopping;

        Vector3 startPos = originalLocalPos;
        Vector3 targetChopPos = new Vector3(-0.55f, 0f, -0.15f);

        float walkDuration = 0.35f;
        float elapsed = 0f;
        while (elapsed < walkDuration)
        {
            elapsed += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(startPos, targetChopPos, elapsed / walkDuration);
            yield return null;
        }

        SetPropsVisibility(false, true);

        for (int strike = 0; strike < 3; strike++)
        {
            float windup = 0.22f;
            elapsed = 0f;
            while (elapsed < windup)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / windup;
                if (rightArmPivot != null)
                {
                    rightArmPivot.localRotation = Quaternion.Euler(Mathf.Lerp(0f, -95f, t), 0f, -20f);
                }
                if (torsoTransform != null)
                {
                    torsoTransform.localRotation = Quaternion.Euler(0f, Mathf.Lerp(0f, -25f, t), 0f);
                }
                yield return null;
            }

            float swing = 0.12f;
            elapsed = 0f;
            while (elapsed < swing)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / swing;
                if (rightArmPivot != null)
                {
                    rightArmPivot.localRotation = Quaternion.Euler(Mathf.Lerp(-95f, 70f, t), 0f, 15f);
                }
                if (torsoTransform != null)
                {
                    torsoTransform.localRotation = Quaternion.Euler(0f, Mathf.Lerp(-25f, 20f, t), 0f);
                }
                yield return null;
            }

            yield return new WaitForSeconds(0.08f);
        }

        onChoppedCallback?.Invoke();
        SetPropsVisibility(false, false);

        elapsed = 0f;
        while (elapsed < walkDuration)
        {
            elapsed += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(targetChopPos, startPos, elapsed / walkDuration);
            yield return null;
        }

        ResetPose();

        yield return new WaitForSeconds(1.0f);
        yield return StartCoroutine(CelebrateRoutine(4));

        onCelebratedCallback?.Invoke();
        currentState = CharacterState.Idle;
        currentActionCoroutine = null;
    }

    private IEnumerator CelebrateRoutine(int jumpCount)
    {
        currentState = CharacterState.Celebrating;
        SetPropsVisibility(false, false);

        Vector3 basePos = originalLocalPos;

        for (int j = 0; j < jumpCount; j++)
        {
            float halfJump = 0.20f;
            float elapsed = 0f;

            while (elapsed < halfJump)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / halfJump;
                transform.localPosition = basePos + new Vector3(0f, Mathf.Sin(t * Mathf.PI * 0.5f) * 0.40f, 0f);

                if (leftArmPivot != null) leftArmPivot.localRotation = Quaternion.Euler(Mathf.Lerp(0f, 155f, t), 0f, -25f);
                if (rightArmPivot != null) rightArmPivot.localRotation = Quaternion.Euler(Mathf.Lerp(0f, 155f, t), 0f, 25f);
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < halfJump)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / halfJump;
                transform.localPosition = basePos + new Vector3(0f, Mathf.Cos(t * Mathf.PI * 0.5f) * 0.40f, 0f);

                if (leftArmPivot != null) leftArmPivot.localRotation = Quaternion.Euler(Mathf.Lerp(155f, 10f, t), 0f, -10f);
                if (rightArmPivot != null) rightArmPivot.localRotation = Quaternion.Euler(Mathf.Lerp(155f, 10f, t), 0f, 10f);
                yield return null;
            }

            yield return new WaitForSeconds(0.05f);
        }

        ResetPose();
    }

    private void SetPropsVisibility(bool showWateringCan, bool showAxe)
    {
        if (wateringCanProp != null)
        {
            wateringCanProp.SetActive(showWateringCan);
        }

        if (axeProp != null)
        {
            axeProp.SetActive(showAxe);
        }
    }

    private void ResetPose()
    {
        transform.localPosition = originalLocalPos;
        transform.localRotation = originalRot;

        if (torsoTransform != null) torsoTransform.localRotation = Quaternion.identity;
        if (headTransform != null) headTransform.localRotation = Quaternion.identity;
        if (leftArmPivot != null) leftArmPivot.localRotation = Quaternion.identity;
        if (rightArmPivot != null) rightArmPivot.localRotation = Quaternion.identity;
    }
}
