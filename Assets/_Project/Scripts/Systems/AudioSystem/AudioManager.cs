using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Combat Sounds")]
    public AudioClip punchSound;
    public AudioClip kickSound;
    public AudioClip heavySound;
    public AudioClip heatBurstSound;
    public AudioClip specialMoveSound;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        audioSource = GetComponent<AudioSource>();
    }

    public void PlayPunch()
    {
        audioSource.PlayOneShot(punchSound);
    }

    public void PlayKick()
    {
        audioSource.PlayOneShot(kickSound);
    }

    public void PlayHeavy()
    {
        audioSource.PlayOneShot(heavySound);
    }

    public void PlayHeatBurst()
    {
        audioSource.PlayOneShot(heatBurstSound);
    }

    public void PlaySpecialMove()
    {
        audioSource.PlayOneShot(specialMoveSound);
    }
}