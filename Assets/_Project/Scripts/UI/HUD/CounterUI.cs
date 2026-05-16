using TMPro;
using UnityEngine;
using System.Collections;

public class CounterUI : MonoBehaviour
{
    public static CounterUI Instance;

    [SerializeField]
    private TMP_Text counterText;

    private void Awake()
    {
        Instance = this;

        counterText.text = "";
    }

    public void ShowCounter()
    {
        StopAllCoroutines();

        counterText.text = "COUNTER!";

        StartCoroutine(
            HideCounter()
        );
    }

    private IEnumerator HideCounter()
    {
        yield return new WaitForSeconds(1f);

        counterText.text = "";
    }
}