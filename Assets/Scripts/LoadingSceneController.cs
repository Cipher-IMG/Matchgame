using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class LoadingSceneController : MonoBehaviour
{
    [Header("UI (Optional)")]
    [SerializeField] private TMP_Text loadingText; // or TMP_Text if you use TextMeshPro
    [SerializeField] private RectTransform spinner; // optional

    [Header("Timing")]
    [SerializeField] private float minLoadingScreenTime = 0.35f;

    private void Start()
    {
        if (loadingText != null)
            loadingText.text = SceneFlow.LoadingMessage;

        StartCoroutine(LoadTargetRoutine());
    }

    private IEnumerator LoadTargetRoutine()
    {
        float startTime = Time.realtimeSinceStartup;

        string target = SceneFlow.TargetSceneName;
        if (string.IsNullOrEmpty(target))
        {
            Debug.LogWarning("LoadingScene started but TargetSceneName was empty. Returning to MainMenu.");
            target = "MainMenu";
        }

        var op = SceneManager.LoadSceneAsync(target);
        op.allowSceneActivation = false;

        while (op.progress < 0.9f)
        {
            // simple spinner
            if (spinner != null)
                spinner.Rotate(0f, 0f, -180f * Time.unscaledDeltaTime);

            yield return null;
        }

        // enforce minimum time on loading screen so it doesn't flash
        float elapsed = Time.realtimeSinceStartup - startTime;
        if (elapsed < minLoadingScreenTime)
            yield return new WaitForSecondsRealtime(minLoadingScreenTime - elapsed);

        op.allowSceneActivation = true;
    }
}

