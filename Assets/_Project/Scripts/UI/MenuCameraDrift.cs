using UnityEngine;

public class MenuCameraDrift : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveAmount = 10f;
    [SerializeField] private float moveSpeed = 1f;

    [Header("Zoom Settings")]
    [SerializeField] private float zoomAmount = 0.02f;
    [SerializeField] private float zoomSpeed = 0.5f;

    private Vector3 startPosition;
    private Vector3 startScale;

    private void Start()
    {
        startPosition = transform.localPosition;
        startScale = transform.localScale;
    }

    private void Update()
    {
        float moveX = Mathf.Sin(Time.time * moveSpeed) * moveAmount;
        float moveY = Mathf.Cos(Time.time * moveSpeed * 0.7f) * moveAmount;

        transform.localPosition = startPosition + new Vector3(moveX, moveY, 0);

        float scaleOffset = 1 + Mathf.Sin(Time.time * zoomSpeed) * zoomAmount;

        transform.localScale = startScale * scaleOffset;
    }
}