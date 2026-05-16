using UnityEngine;
using System.Collections;

public class ComboDamageSystem : MonoBehaviour
{
    [Header("Scaling")]
    [SerializeField]
    private float scalingPerHit = 0.1f;

    [SerializeField]
    private float minimumScaling = 0.4f;

    [SerializeField]
    private float comboResetTime = 2f;

    private int comboHits;

    private float lastHitTime;

    private void Update()
    {
        // RESET COMBO
        if (
            comboHits > 0 &&
            Time.time >
            lastHitTime + comboResetTime
        )
        {
            comboHits = 0;
        }
    }

    public int GetScaledDamage(
        int baseDamage
    )
    {
        float scaling =
            1f -
            (comboHits * scalingPerHit);

        scaling = Mathf.Max(
            minimumScaling,
            scaling
        );

        int finalDamage =
            Mathf.RoundToInt(
                baseDamage * scaling
            );

        comboHits++;

        lastHitTime = Time.time;

        return finalDamage;
    }

    public void ResetCombo()
    {
        comboHits = 0;
    }

    public int GetComboHits()
    {
        return comboHits;
    }
}