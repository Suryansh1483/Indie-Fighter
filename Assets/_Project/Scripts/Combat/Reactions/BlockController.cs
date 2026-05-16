using UnityEngine;

public class BlockController : MonoBehaviour
{
    private PlayerInputProvider inputProvider;

    public bool IsBlocking => inputProvider != null && inputProvider.BlockHeld;

    private void Awake()
    {
        inputProvider = GetComponent<PlayerInputProvider>();
    }
}