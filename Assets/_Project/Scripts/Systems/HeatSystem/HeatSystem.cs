using System;
using UnityEngine;

public sealed class HeatSystem : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHeat = 20;

    private int currentHeat;
    private float heatEndsAt;
    private float activeDamageMultiplier = 1f;

    public int CurrentHeat => currentHeat;
    public int MaxHeat => maxHeat;
    public bool IsHeatActive => Time.time < heatEndsAt;
    public float DamageMultiplier => IsHeatActive ? activeDamageMultiplier : 1f;
    public event Action<int, int> HeatChanged;

    private void Awake()
    {
        maxHeat = Mathf.Max(1, maxHeat);
        currentHeat = Mathf.Clamp(currentHeat, 0, maxHeat);
    }

    public void AddHeat(int amount)
    {
        if (amount <= 0)
            return;

        int previous = currentHeat;
        currentHeat = Mathf.Min(maxHeat, currentHeat + amount);
        if (currentHeat != previous)
            HeatChanged?.Invoke(currentHeat, maxHeat);
    }

    public bool CanUseHeatBurst() => currentHeat >= maxHeat;

    public bool TrySpendHeat(int amount)
    {
        amount = Mathf.Max(0, amount);
        if (currentHeat < amount)
            return false;

        currentHeat -= amount;
        HeatChanged?.Invoke(currentHeat, maxHeat);
        return true;
    }

    public void ActivateHeat(float duration, float damageMultiplier)
    {
        activeDamageMultiplier = Mathf.Max(1f, damageMultiplier);
        heatEndsAt = Mathf.Max(heatEndsAt, Time.time + Mathf.Max(0f, duration));
    }

    public void ConsumeHeat()
    {
        currentHeat = 0;
        HeatChanged?.Invoke(currentHeat, maxHeat);
    }

    public void ResetHeat()
    {
        currentHeat = 0;
        heatEndsAt = 0f;
        activeDamageMultiplier = 1f;
        HeatChanged?.Invoke(currentHeat, maxHeat);
    }

    public int GetCurrentHeat() => currentHeat;
    public int GetMaxHeat() => maxHeat;
}
