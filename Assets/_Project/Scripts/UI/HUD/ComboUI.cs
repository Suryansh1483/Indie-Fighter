using TMPro;
using UnityEngine;
using System.Collections;

public class ComboUI : MonoBehaviour
{
    public static ComboUI Instance;

    [Header("Combo Texts")]
    [SerializeField] private TMP_Text player1ComboText;

    [SerializeField] private TMP_Text player2ComboText;

    private Coroutine player1Routine;
    private Coroutine player2Routine;

    private void Awake()
    {
        Instance = this;

        // START EMPTY
        player1ComboText.text = "";
        player2ComboText.text = "";
    }

    public void ShowCombo(
        string playerName,
        int comboCount
    )
    {
        TMP_Text targetText;

        // PLAYER 1
        if (
            playerName.Contains("Player1") ||
            playerName.Contains("Player 1")
        )
        {
            targetText = player1ComboText;

            if (player1Routine != null)
            {
                StopCoroutine(player1Routine);
            }

            player1Routine =
                StartCoroutine(
                    HideCombo(targetText)
                );
        }

        // PLAYER 2
        else
        {
            targetText = player2ComboText;

            if (player2Routine != null)
            {
                StopCoroutine(player2Routine);
            }

            player2Routine =
                StartCoroutine(
                    HideCombo(targetText)
                );
        }

        string comboWord =
            GetComboWord(comboCount);

        // MAIN TEXT
        targetText.text =
            comboCount +
            " HIT COMBO";

        // SPECIAL WORDS
        if (comboWord != "")
        {
            targetText.text +=
                "\n" +
                comboWord;
        }
    }

    private IEnumerator HideCombo(
        TMP_Text comboText
    )
    {
        yield return new WaitForSeconds(2f);

        comboText.text = "";
    }

    private string GetComboWord(
        int comboCount
    )
    {
        if (comboCount >= 10 && comboCount <= 12)
            return "SUPER!";

        if (comboCount >= 8 && comboCount < 10)
            return "INSANE!";

        if (comboCount >= 6 && comboCount <= 8)
            return "DEADLY!";

        if (comboCount >= 4 && comboCount <= 6)
            return "SWEET!";

        return "";
    }
}