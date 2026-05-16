using UnityEngine;

public class HeatSystem : MonoBehaviour
{
    [Header("Heat Settings")]
    [SerializeField]
    private int maxHeat = 20;

    private int currentHeat;

    // =========================
    // ADD HEAT
    // =========================
    public void AddHeat(int amount)
    {
        currentHeat += amount;

        currentHeat = Mathf.Clamp(
            currentHeat,
            0,
            maxHeat
        );

        Debug.Log(
            gameObject.name +
            " Heat = " +
            currentHeat
        );
    }

    // =========================
    // HEAT BURST CHECK
    // =========================
    public bool CanUseHeatBurst()
    {
        return currentHeat >= maxHeat;
    }

    // =========================
    // CONSUME HEAT
    // =========================
    public void ConsumeHeat()
    {
        currentHeat = 0;

        Debug.Log(
            gameObject.name +
            " Heat Consumed"
        );
    }

    // =========================
    // RESET HEAT
    // =========================
    public void ResetHeat()
    {
        currentHeat = 0;

        Debug.Log(
            gameObject.name +
            " Heat Reset"
        );
    }

    // =========================
    // GETTERS
    // =========================
    public int GetCurrentHeat()
    {
        return currentHeat;
    }

    public int GetMaxHeat()
    {
        return maxHeat;
    }
}