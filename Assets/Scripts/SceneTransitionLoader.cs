using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionLoader : MonoBehaviour
{
    [Header("Overlay")]
    [SerializeField] private CanvasGroup fadeGroup;

    [Header("Timings")]
    [SerializeField] private float fadeOutDuration = 0.25f; // to black
    [SerializeField] private float fadeInDuration = 0.25f;  // from black
    [SerializeField] private float minimumBlackTime = 0.15f;

    private bool _isLoading;

    private void Awake()
    {
        if (fadeGroup != null)
        {
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;
            fadeGroup.interactable = false;
        }
    }

    public void LoadGameplay()
    {
        if (_isLoading) return;
        StartCoroutine(LoadSceneRoutine("GameplayScene"));
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        _isLoading = true;

        // Fade to black
        yield return Fade(0f, 1f, fadeOutDuration, blockInput: true);

        if (minimumBlackTime > 0f)
            yield return new WaitForSeconds(minimumBlackTime);

        // Load async
        var op = SceneManager.LoadSceneAsync(sceneName);
        op.allowSceneActivation = false;

        while (op.progress < 0.9f)
            yield return null;

        // Activate
        op.allowSceneActivation = true;
        yield return null;

        _isLoading = false;
    }

    private IEnumerator Fade(float from, float to, float duration, bool blockInput)
    {
        if (fadeGroup == null) yield break;

        fadeGroup.blocksRaycasts = blockInput;
        fadeGroup.interactable = blockInput;

        float t = 0f;
        fadeGroup.alpha = from;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / Mathf.Max(0.0001f, duration);
            fadeGroup.alpha = Mathf.Lerp(from, to, t);
            yield return null;
        }

        fadeGroup.alpha = to;

        // If alpha is 0, stop blocking inputs
        if (Mathf.Approximately(to, 0f))
        {
            fadeGroup.blocksRaycasts = false;
            fadeGroup.interactable = false;
        }
    }
}

