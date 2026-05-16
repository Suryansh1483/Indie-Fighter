using UnityEngine;

public class PlayerHitboxController : MonoBehaviour
{
    [SerializeField] private Collider attackHitbox;

    private void Start()
    {
        attackHitbox.enabled = false;
    }

    public void EnableHitbox()
    {
        Debug.Log("HITBOX ENABLED");

        attackHitbox.enabled = true;
    }

    public void DisableHitbox()
    {
        Debug.Log("HITBOX DISABLED");

        attackHitbox.enabled = false;
    }
}