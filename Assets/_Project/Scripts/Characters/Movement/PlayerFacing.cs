using UnityEngine;

public class PlayerFacing : MonoBehaviour
{
    [Header("Opponent")]
    [SerializeField]
    private Transform opponent;

    private void Update()
    {
        if (opponent == null)
            return;

        FaceOpponent();
    }

    private void FaceOpponent()
    {
        Vector3 direction =
            opponent.position -
            transform.position;

        // IGNORE HEIGHT
        direction.y = 0f;

        // FACE LEFT / RIGHT INSTANTLY
        if (direction.x > 0f)
        {
            transform.rotation =
                Quaternion.Euler(
                    0f,
                    90f,
                    0f
                );
        }
        else
        {
            transform.rotation =
                Quaternion.Euler(
                    0f,
                    -90f,
                    0f
                );
        }
    }

    public void SetOpponent(
        Transform target
    )
    {
        opponent = target;
    }
}