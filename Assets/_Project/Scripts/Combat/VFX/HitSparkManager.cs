using UnityEngine;

public class HitSparkManager : MonoBehaviour
{
    public static HitSparkManager Instance;

    [Header("Hit Spark")]
    [SerializeField]
    private GameObject hitSparkPrefab;

    private void Awake()
    {
        // SINGLETON
        if (
            Instance != null &&
            Instance != this
        )
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void SpawnHitSpark(
        Vector3 position
    )
    {
        if (hitSparkPrefab == null)
            return;

        GameObject spark =
            Instantiate(
                hitSparkPrefab,
                position,
                Quaternion.identity
            );

        Destroy(spark, 1f);
    }
}