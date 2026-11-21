using System;
using System.Collections;
using UnityEngine;

public class TruckController : MonoBehaviour
{
    [SerializeField] private Transform[] wheels;
    [SerializeField] private Transform cargoLog;
    [SerializeField] private ParticleSystem exhaustParticles;
    [SerializeField] private GameObject headlights;

    private bool isDriving = false;
    private float driveSpeed = 0f;
    private Vector3 initialSpawnPos = new Vector3(12.0f, 0f, 0.70f);
    private Vector3 stopPos = new Vector3(0.50f, 0f, 0.70f);
    private Vector3 exitPos = new Vector3(-12.0f, 0f, 0.70f);

    public bool IsDriving => isDriving;

    private void Awake()
    {
        if (cargoLog != null)
        {
            cargoLog.gameObject.SetActive(false);
        }

        if (headlights != null)
        {
            headlights.SetActive(false);
        }

        transform.position = initialSpawnPos;
        transform.rotation = Quaternion.Euler(0f, 180f, 0f);
    }

    private void Update()
    {
        if (isDriving && wheels != null)
        {
            float rotationAmount = driveSpeed * Time.deltaTime * 360f;
            for (int i = 0; i < wheels.Length; i++)
            {
                if (wheels[i] != null)
                {
                    wheels[i].Rotate(Vector3.forward, rotationAmount, Space.Self);
                }
            }
        }
    }

    public void ExecuteTransportSequence(Transform groundLog, Action onComplete)
    {
        gameObject.SetActive(true);
        transform.position = initialSpawnPos;
        transform.rotation = Quaternion.Euler(0f, 180f, 0f);

        if (cargoLog != null)
        {
            cargoLog.gameObject.SetActive(false);
        }

        if (headlights != null)
        {
            headlights.SetActive(true);
        }

        if (exhaustParticles != null)
        {
            exhaustParticles.Play();
        }

        StartCoroutine(TransportRoutine(groundLog, onComplete));
    }

    private IEnumerator TransportRoutine(Transform groundLog, Action onComplete)
    {
        isDriving = true;
        driveSpeed = 4.2f;

        float driveInDuration = 2.4f;
        float elapsed = 0f;

        while (elapsed < driveInDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / driveInDuration);
            float smoothT = Mathf.SmoothStep(0f, 1f, t);
            transform.position = Vector3.Lerp(initialSpawnPos, stopPos, smoothT);
            yield return null;
        }

        transform.position = stopPos;
        isDriving = false;
        driveSpeed = 0f;

        yield return new WaitForSeconds(0.4f);

        if (groundLog != null)
        {
            Vector3 logStart = groundLog.position;
            Vector3 logTarget = transform.TransformPoint(new Vector3(-0.60f, 0.58f, 0f));
            float loadDuration = 0.9f;
            elapsed = 0f;

            while (elapsed < loadDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / loadDuration);
                float heightArc = Mathf.Sin(t * Mathf.PI) * 0.70f;
                groundLog.position = Vector3.Lerp(logStart, logTarget, t) + new Vector3(0f, heightArc, 0f);
                yield return null;
            }

            groundLog.gameObject.SetActive(false);
        }

        if (cargoLog != null)
        {
            cargoLog.gameObject.SetActive(true);
        }

        yield return new WaitForSeconds(0.5f);

        isDriving = true;
        driveSpeed = 4.8f;

        float driveOutDuration = 2.5f;
        elapsed = 0f;

        while (elapsed < driveOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / driveOutDuration);
            float accelT = t * t;
            transform.position = Vector3.Lerp(stopPos, exitPos, accelT);
            yield return null;
        }

        transform.position = exitPos;
        isDriving = false;
        driveSpeed = 0f;

        if (exhaustParticles != null)
        {
            exhaustParticles.Stop();
        }

        if (headlights != null)
        {
            headlights.SetActive(false);
        }

        onComplete?.Invoke();

        gameObject.SetActive(false);
    }
}
