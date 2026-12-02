using UnityEngine;
using UnityEngine.Rendering;

[System.Serializable]
public struct StageEnvironmentSettings
{
    public Color ambientColor;
    public Color keyLightColor;
    [Min(0f)] public float keyLightIntensity;
    public bool fogEnabled;
    public Color fogColor;
    [Min(0f)] public float fogDensity;
}

[CreateAssetMenu(menuName = "Indie Fighter/Stage Definition", fileName = "StageDefinition")]
public sealed class StageDefinition : ScriptableObject
{
    public string stageId;
    public string displayName;
    [TextArea(2, 4)] public string description;
    public GameObject stagePrefab;
    public StageSpawnPoints spawnPoints;
    public Vector3 cameraOffset = new Vector3(0f, 6f, -10f);
    [Min(1f)] public float cameraZoomLimiter = 15f;
    [Min(1f)] public float cameraMinFov = 40f;
    [Min(1f)] public float cameraMaxFov = 60f;
    public StageEnvironmentSettings environment;
    public Material skyboxMaterial;

    public GameObject LoadStage(out StageSpawnPoints activeSpawnPoints, Transform parent = null)
    {
        activeSpawnPoints = null;
        if (stagePrefab == null)
            return null;

        GameObject instance = Instantiate(stagePrefab, parent);
        activeSpawnPoints = instance.GetComponent<StageSpawnPoints>();
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = environment.ambientColor;
        RenderSettings.fog = environment.fogEnabled;
        RenderSettings.fogColor = environment.fogColor;
        RenderSettings.fogDensity = environment.fogDensity;
        if (skyboxMaterial != null)
            RenderSettings.skybox = skyboxMaterial;

        Light keyLight = instance.GetComponentInChildren<Light>();
        if (keyLight != null)
        {
            keyLight.color = environment.keyLightColor;
            keyLight.intensity = environment.keyLightIntensity;
        }

        return instance;
    }

    public void PlacePlayers(GameObject player1, GameObject player2, StageSpawnPoints activeSpawnPoints)
    {
        if (activeSpawnPoints == null)
            return;

        PlacePlayer(player1, activeSpawnPoints.player1);
        PlacePlayer(player2, activeSpawnPoints.player2);
    }

    public void ConfigureCamera(FightCamera camera, Transform player1, Transform player2)
    {
        if (camera != null)
            camera.Configure(player1, player2, cameraOffset, cameraMinFov, cameraMaxFov, cameraZoomLimiter);
    }

    private static void PlacePlayer(GameObject player, Transform spawnPoint)
    {
        if (player == null || spawnPoint == null)
            return;

        player.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
    }
}
