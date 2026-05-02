using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneFlow
{
    // load LoadingScene
    public static string TargetSceneName { get; private set; }

    // loading screen message
    public static string LoadingMessage { get; private set; } = "Loading...";

    public static void GoToLobby()
    {
        LoadViaLoadingScene("Lobby", "Loading Lobby...");
    }

    public static void GoToMatch()
    {
        LoadViaLoadingScene("MatchScene", "Loading Match...");
    }

    public static void LoadViaLoadingScene(string targetScene, string message = "Loading...")
    {
        TargetSceneName = targetScene;
        LoadingMessage = message;

        SceneManager.LoadScene("LoadingScene");
    }

    public static void GoToMainMenu()
    {
        LoadViaLoadingScene("MainMenu", "Returning to Home...");
    }

}

