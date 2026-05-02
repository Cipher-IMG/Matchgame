using UnityEngine;

public class MatchSFXManager : MonoBehaviour
{
    public static MatchSFXManager Instance { get; private set; }

    [Header("Audio Source")]
    public AudioSource audioSource;

    [Header("Card Sounds")]
    public AudioClip cardHighlightSound;
    public AudioClip cardSelectSound;
    public AudioClip cardFlipSound;

    [Header("Result Sounds")]
    public AudioClip matchMadeSound;
    public AudioClip matchFailedSound;

    [Header("Volume")]
    [Range(0f, 1f)] public float masterVolume = 1f;
    [Range(0f, 1f)] public float highlightVolume = 0.35f;
    [Range(0f, 1f)] public float selectVolume = 0.75f;
    [Range(0f, 1f)] public float flipVolume = 0.65f;
    [Range(0f, 1f)] public float matchMadeVolume = 1f;
    [Range(0f, 1f)] public float matchFailedVolume = 0.85f;

    [Header("Pitch Variation")]
    public bool usePitchVariation = true;
    public float minPitch = 0.92f;
    public float maxPitch = 1.08f;

    [Header("Cooldowns")]
    public float highlightCooldown = 0.06f;
    public float flipCooldown = 0.03f;

    private float lastHighlightTime;
    private float lastFlipTime;

    private void Awake()
    {
        Instance = this;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Play(AudioClip clip, float volume)
    {
        if (audioSource == null || clip == null) return;

        audioSource.pitch = usePitchVariation
            ? Random.Range(minPitch, maxPitch)
            : 1f;

        audioSource.PlayOneShot(clip, volume * masterVolume);
    }

    public void PlayHighlight()
    {
        if (Time.unscaledTime - lastHighlightTime < highlightCooldown) return;

        lastHighlightTime = Time.unscaledTime;
        Play(cardHighlightSound, highlightVolume);
    }

    public void PlaySelect()
    {
        Play(cardSelectSound, selectVolume);
    }

    public void PlayFlip()
    {
        if (Time.unscaledTime - lastFlipTime < flipCooldown) return;

        lastFlipTime = Time.unscaledTime;
        Play(cardFlipSound, flipVolume);
    }

    public void PlayMatchMade()
    {
        Play(matchMadeSound, matchMadeVolume);
    }

    public void PlayMatchFailed()
    {
        Play(matchFailedSound, matchFailedVolume);
    }
}