using UnityEngine;
using TMPro;
using System.Collections;

public class FightUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField]
    private TMP_Text roundText;

    [Header("Timing")]
    [SerializeField]
    private float roundDuration = 1.5f;

    [SerializeField]
    private float readyDuration = 1f;

    [SerializeField]
    private float fightDuration = 1f;

    [SerializeField]
    private float koDuration = 2f;

    [SerializeField]
    private float winnerDuration = 4f;

    public static bool CanFight = false;

    private bool isShowingUI;

    private void Awake()
    {
        HideTextInstant();
    }

    // =========================
    // ROUND INTRO
    // =========================
    public IEnumerator ShowRoundIntro(
        int roundNumber
    )
    {
        if (isShowingUI)
            yield break;

        isShowingUI = true;

        CanFight = false;

        yield return ShowText(
            "ROUND " + roundNumber,
            roundDuration
        );

        yield return ShowText(
            "READY?",
            readyDuration
        );

        yield return ShowText(
            "FIGHT!",
            fightDuration
        );

        HideTextInstant();

        CanFight = true;

        isShowingUI = false;
    }

    // =========================
    // KO
    // =========================
    public IEnumerator ShowKO()
    {
        if (isShowingUI)
            yield break;

        isShowingUI = true;

        CanFight = false;

        yield return ShowText(
            "KO!",
            koDuration
        );

        HideTextInstant();

        isShowingUI = false;
    }

    // =========================
    // WINNER
    // =========================
    public IEnumerator ShowWinner(
        string winnerText
    )
    {
        if (isShowingUI)
            yield break;

        isShowingUI = true;

        CanFight = false;

        yield return ShowText(
            winnerText,
            winnerDuration
        );

        HideTextInstant();

        isShowingUI = false;
    }

    // =========================
    // GENERIC TEXT DISPLAY
    // =========================
    private IEnumerator ShowText(
        string text,
        float duration
    )
    {
        roundText.gameObject.SetActive(true);

        roundText.text = text;

        // SIMPLE POP EFFECT
        roundText.transform.localScale =
            Vector3.one * 1.3f;

        float timer = 0f;

        while (timer < 0.15f)
        {
            timer += Time.deltaTime;

            roundText.transform.localScale =
                Vector3.Lerp(
                    roundText.transform.localScale,
                    Vector3.one,
                    timer / 0.15f
                );

            yield return null;
        }

        yield return new WaitForSeconds(
            duration
        );
    }

    // =========================
    // HIDE
    // =========================
    private void HideTextInstant()
    {
        roundText.gameObject.SetActive(false);

        roundText.transform.localScale =
            Vector3.one;
    }
}