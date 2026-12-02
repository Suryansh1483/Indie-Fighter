using UnityEngine;
using System.Collections;

public class RoundManager : MonoBehaviour
{
    [Header("Players")]
    [SerializeField]
    private Health player1Health;

    [SerializeField]
    private Health player2Health;

    [Header("Player Objects")]
    [SerializeField]
    private Transform player1;

    [SerializeField]
    private Transform player2;

    [Header("Spawn Positions")]
    [SerializeField]
    private Vector3 player1SpawnPosition;

    [SerializeField]
    private Vector3 player2SpawnPosition;

    [Header("Rounds")]
    [SerializeField]
    private int roundsToWin = 2;

    [Header("UI")]
    [SerializeField]
    private FightUI fightUI;

    [Header("KO")]
    [SerializeField]
    private float koFreezeTime = 0.5f;

    private int player1Rounds;
    private int player2Rounds;

    private int currentRound = 1;

    private bool roundOver;
    private bool matchOver;

    private void Start()
    {
        StartCoroutine(
            fightUI.ShowRoundIntro(
                currentRound
            )
        );
    }

    private void Update()
    {
        // MATCH ENDED
        if (matchOver)
            return;

        // ROUND ALREADY ENDING
        if (roundOver)
            return;

        // DOUBLE KO
        if (
            player1Health.GetCurrentHealth() <= 0 &&
            player2Health.GetCurrentHealth() <= 0
        )
        {
            StartCoroutine(
                HandleDraw()
            );

            return;
        }

        // PLAYER 1 LOST
        if (
            player1Health.GetCurrentHealth() <= 0
        )
        {
            StartCoroutine(
                HandleRoundEnd(2)
            );

            return;
        }

        // PLAYER 2 LOST
        if (
            player2Health.GetCurrentHealth() <= 0
        )
        {
            StartCoroutine(
                HandleRoundEnd(1)
            );
        }
    }

    // =========================
    // ROUND END
    // =========================
    private IEnumerator HandleRoundEnd(
        int winner
    )
    {
        roundOver = true;

        FightUI.CanFight = false;

        // KO FREEZE
        yield return new WaitForSeconds(
            koFreezeTime
        );

        // ROUND SCORE
        if (winner == 1)
        {
            player1Rounds++;

            Debug.Log(
                "PLAYER 1 WINS ROUND"
            );
        }
        else
        {
            player2Rounds++;

            Debug.Log(
                "PLAYER 2 WINS ROUND"
            );
        }

        // KO UI
        yield return StartCoroutine(
            fightUI.ShowKO()
        );

        // MATCH WIN
        if (
            player1Rounds >= roundsToWin
        )
        {
            matchOver = true;

            yield return StartCoroutine(
                fightUI.ShowWinner(
                    "PLAYER 1 WINS"
                )
            );

            Debug.Log(
                "MATCH OVER"
            );

            yield break;
        }

        if (
            player2Rounds >= roundsToWin
        )
        {
            matchOver = true;

            yield return StartCoroutine(
                fightUI.ShowWinner(
                    "PLAYER 2 WINS"
                )
            );

            Debug.Log(
                "MATCH OVER"
            );

            yield break;
        }

        // NEXT ROUND
        currentRound++;

        RestartRound();

        yield return StartCoroutine(
            fightUI.ShowRoundIntro(
                currentRound
            )
        );

        roundOver = false;
    }

    // =========================
    // DRAW
    // =========================
    private IEnumerator HandleDraw()
    {
        roundOver = true;

        FightUI.CanFight = false;

        yield return StartCoroutine(
            fightUI.ShowWinner(
                "DOUBLE KO!"
            )
        );

        RestartRound();

        yield return StartCoroutine(
            fightUI.ShowRoundIntro(
                currentRound
            )
        );

        roundOver = false;
    }

    // =========================
    // ROUND RESET
    // =========================
    private void RestartRound()
    {
        // RESET POSITIONS
        player1.position =
            player1SpawnPosition;

        player2.position =
            player2SpawnPosition;

        // RESET VELOCITY
        ResetPhysics(player1);
        ResetPhysics(player2);

        ResetFighter(player1, player1Health);
        ResetFighter(player2, player2Health);

        Debug.Log(
            "NEW ROUND START"
        );
    }

    // =========================
    // RESET PHYSICS
    // =========================
    private void ResetPhysics(
        Transform player
    )
    {
        Rigidbody rb =
            player.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity =
                Vector3.zero;

            rb.angularVelocity =
                Vector3.zero;
        }
    }

    private void ResetFighter(Transform player, Health health)
    {
        if (health != null)
            health.ResetHealth();

        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        if (movement != null)
            movement.ResetCombatState();

        PlayerAttackController attacks = player.GetComponent<PlayerAttackController>();
        if (attacks != null)
            attacks.ResetForRound();

        BlockController block = player.GetComponent<BlockController>();
        if (block != null)
            block.ResetForRound();

        HeatSystem heat =
            player.GetComponent<HeatSystem>();
        if (heat != null)
            heat.ResetHeat();

        ComboCounter combo = player.GetComponent<ComboCounter>();
        if (combo != null)
            combo.ResetForRound();

        ComboDamageSystem scaling = player.GetComponent<ComboDamageSystem>();
        if (scaling != null)
            scaling.ResetCombo();

        JuggleSystem juggle = player.GetComponent<JuggleSystem>();
        if (juggle != null)
            juggle.ResetJuggle();
    }
}
