using UnityEngine;

public class JuggleSystem : MonoBehaviour
{
    [Header("Juggle")]
    [SerializeField]
    private int maxJuggleHits = 5;

    [SerializeField]
    private float gravityMultiplier = 1.2f;

    private int currentJuggleHits;

    public void RegisterJuggleHit()
    {
        currentJuggleHits++;
    }

    public bool CanContinueJuggle()
    {
        return currentJuggleHits <
               maxJuggleHits;
    }

    public float GetGravityScale()
    {
        return 1f +
            (
                currentJuggleHits *
                gravityMultiplier *
                0.1f
            );
    }

    public void ResetJuggle()
    {
        currentJuggleHits = 0;
    }

    public int GetJuggleHits()
    {
        return currentJuggleHits;
    }
}