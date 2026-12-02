using UnityEngine;

public class FightCamera : MonoBehaviour
{
    [Header("Targets")]
    [SerializeField] private Transform player1;
    [SerializeField] private Transform player2;

    [Header("Follow")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 6f, -10f);

    [SerializeField] private float smoothSpeed = 5f;

    [Header("Zoom")]
    [SerializeField] private float minFOV = 40f;
    [SerializeField] private float maxFOV = 60f;

    [SerializeField] private float zoomLimiter = 15f;

    private Camera cam;

    public void Configure(
        Transform firstPlayer,
        Transform secondPlayer,
        Vector3 cameraOffset,
        float minimumFov,
        float maximumFov,
        float distanceForMaximumFov)
    {
        player1 = firstPlayer;
        player2 = secondPlayer;
        offset = cameraOffset;
        minFOV = minimumFov;
        maxFOV = maximumFov;
        zoomLimiter = Mathf.Max(1f, distanceForMaximumFov);
    }

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (player1 == null || player2 == null)
            return;

        MoveCamera();
        ZoomCamera();
    }

    private void MoveCamera()
    {
        Vector3 centerPoint = GetCenterPoint();

        Vector3 desiredPosition = centerPoint + offset;

        Vector3 smoothedPosition = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        transform.position = smoothedPosition;
    }

    private void ZoomCamera()
    {
        float distance = Vector3.Distance(player1.position, player2.position);

        float targetFOV = Mathf.Lerp(
            minFOV,
            maxFOV,
            distance / zoomLimiter
        );

        cam.fieldOfView = Mathf.Lerp(
            cam.fieldOfView,
            targetFOV,
            Time.deltaTime * smoothSpeed
        );
    }

    private Vector3 GetCenterPoint()
    {
        return (player1.position + player2.position) / 2f;
    }
}
