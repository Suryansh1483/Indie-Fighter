using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    [Header("Current State")]
    [SerializeField]
    private PlayerState currentState =
        PlayerState.Idle;

    // PUBLIC ACCESS
    public PlayerState CurrentState =>
        currentState;

    // =========================
    // CHANGE STATE
    // =========================
    public void ChangeState(
        PlayerState newState
    )
    {
        if (currentState == newState)
            return;

        currentState = newState;

        Debug.Log(
            gameObject.name +
            " STATE ? " +
            currentState
        );
    }

    // =========================
    // CHECK STATE
    // =========================
    public bool IsState(
        PlayerState state
    )
    {
        return currentState == state;
    }
}