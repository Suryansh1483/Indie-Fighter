using UnityEngine;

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
}
