using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Health targetHealth;
    [SerializeField] private Slider healthSlider;

    private void Start()
    {
        healthSlider.maxValue = targetHealth.GetMaxHealth();

        healthSlider.value = targetHealth.GetCurrentHealth();
    }

    private void Update()
    {
        healthSlider.value = targetHealth.GetCurrentHealth();
    }
}