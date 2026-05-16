using UnityEngine;
using UnityEngine.UI;

public class HeatBarUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HeatSystem targetHeat;

    [SerializeField] private Slider heatSlider;

    private void Start()
    {
        if (
            targetHeat == null ||
            heatSlider == null
        )
        {
            return;
        }

        heatSlider.maxValue =
            targetHeat.GetMaxHeat();

        heatSlider.value =
            targetHeat.GetCurrentHeat();
    }

    private void Update()
    {
        if (
            targetHeat == null ||
            heatSlider == null
        )
        {
            return;
        }

        heatSlider.value =
            targetHeat.GetCurrentHeat();
    }
}