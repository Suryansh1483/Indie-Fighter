using System.Collections;
using UnityEngine;

public sealed class HitFreeze : MonoBehaviour
{
    public static HitFreeze Instance { get; private set; }

    private Coroutine freezeRoutine;
    private float resumeAtRealtime;
    private float previousTimeScale = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void Freeze(float duration)
    {
        if (duration <= 0f)
            return;

        float requestedResume = Time.realtimeSinceStartup + duration;
        if (freezeRoutine != null)
        {
            resumeAtRealtime = Mathf.Max(resumeAtRealtime, requestedResume);
            return;
        }

        previousTimeScale = Time.timeScale;
        resumeAtRealtime = requestedResume;
        Time.timeScale = 0f;
        freezeRoutine = StartCoroutine(ResumeWhenReady());
    }

    private IEnumerator ResumeWhenReady()
    {
        while (Time.realtimeSinceStartup < resumeAtRealtime)
            yield return null;

        Time.timeScale = previousTimeScale;
        freezeRoutine = null;
    }

    private void OnDisable()
    {
        if (freezeRoutine != null)
        {
            StopCoroutine(freezeRoutine);
            Time.timeScale = previousTimeScale;
            freezeRoutine = null;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
