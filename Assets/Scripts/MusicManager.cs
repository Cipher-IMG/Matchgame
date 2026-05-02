using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Audio")]
    public AudioSource audioSource;

    [Header("Scene Music")]
    public AudioClip loginMusic;
    public AudioClip mainMenuMusic;
    public AudioClip lobbyMusic;
    public AudioClip matchMusic;

    private AudioClip currentClip;

    void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        // 🔥 Play music immediately for first scene
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    void PlayMusicForScene(string sceneName)
    {
        AudioClip newClip = null;

        switch (sceneName)
        {
            case "Login_Startup":
                newClip = loginMusic;
                break;

            case "MainMenu":
                newClip = mainMenuMusic;
                break;

            case "Lobby":
                newClip = lobbyMusic;
                break;

            case "MatchScene":
                newClip = matchMusic;
                break;

            default:
                Debug.LogWarning("No music mapped for scene: " + sceneName);
                return;
        }

        if (newClip == currentClip) return;

        currentClip = newClip;

        if (audioSource == null)
        {
            Debug.LogError("MusicManager: No AudioSource assigned!");
            return;
        }

        StartCoroutine(FadeToNewClip(newClip));

        Debug.Log("🎵 Now playing: " + currentClip.name + " (Scene: " + sceneName + ")");
    }

    IEnumerator FadeToNewClip(AudioClip newClip)
    {
        float fadeOutTime = 0.5f;
        float fadeInTime = 0.5f;

        // Fade OUT
        float startVolume = audioSource.volume;

        while (audioSource.volume > 0)
        {
            audioSource.volume -= startVolume * Time.deltaTime / fadeOutTime;
            yield return null;
        }

        audioSource.Stop();

        // Switch clip
        audioSource.clip = newClip;
        audioSource.loop = true;
        audioSource.Play();

        // Fade IN
        audioSource.volume = 0f;

        while (audioSource.volume < startVolume)
        {
            audioSource.volume += startVolume * Time.deltaTime / fadeInTime;
            yield return null;
        }

        audioSource.volume = startVolume;
    }
}
