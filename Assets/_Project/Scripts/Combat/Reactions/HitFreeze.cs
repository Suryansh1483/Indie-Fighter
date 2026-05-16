using UnityEngine;
using System.Collections;

public class HitFreeze : MonoBehaviour
{
    public static HitFreeze Instance;

    private Coroutine freezeRoutine;

    private void Awake()
    {
        Instance = this;
    }

    public void Freeze(
        float duration
    )
    {
        // PREVENT STACKING
        if (freezeRoutine != null)
        {
            StopCoroutine(
                freezeRoutine
            );
        }

        freezeRoutine =
            StartCoroutine(
                FreezeCoroutine(duration)
            );
    }

    private IEnumerator FreezeCoroutine(
        float duration
    )
    {
        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(
            duration
        );

        Time.timeScale = 1f;

        freezeRoutine = null;
    }
}