using UnityEngine;

public class ComboCounter : MonoBehaviour
{
    [Header("Combo Settings")]
    [SerializeField] private float comboResetTime = 2f;

    private int currentCombo;
    private float comboTimer;

    public void RegisterHit()
    {
        currentCombo++;

        comboTimer = comboResetTime;

        Debug.Log(
            currentCombo + " HIT COMBO"
        );

        // SHOW COMBO UI
        if (
            ComboUI.Instance != null &&
            currentCombo >= 2
        )
        {
            ComboUI.Instance.ShowCombo(
                gameObject.name,
                currentCombo
            );
        }
    }

    private void Update()
    {
        if (currentCombo > 0)
        {
            comboTimer -= Time.deltaTime;

            if (comboTimer <= 0f)
            {
                ResetCombo();
            }
        }
    }

    private void ResetCombo()
    {
        currentCombo = 0;
        comboTimer = 0f;

        Debug.Log("COMBO RESET");
    }

    public void ResetForRound()
    {
        ResetCombo();
    }

    public int GetCurrentCombo()
    {
        return currentCombo;
    }
}
