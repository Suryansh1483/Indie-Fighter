using UnityEngine;

public sealed class JuggleSystem : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxJuggleHits = 5;
    [SerializeField, Min(0f)] private float gravityMultiplier = 1.2f;

    private int currentJuggleHits;

    public bool RegisterJuggleHit()
    {
        if (!CanContinueJuggle())
            return false;

        currentJuggleHits++;
        return true;
    }

    public bool CanContinueJuggle() => currentJuggleHits < Mathf.Max(1, maxJuggleHits);

    public float GetGravityScale()
    {
        return Mathf.Clamp(1f + currentJuggleHits * gravityMultiplier * 0.1f, 1f, 2.5f);
    }

    public void ResetJuggle() => currentJuggleHits = 0;
    public int GetJuggleHits() => currentJuggleHits;
}
