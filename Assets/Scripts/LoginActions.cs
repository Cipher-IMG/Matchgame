using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoginActions : MonoBehaviour
{
    [Header("Login Inputs")]
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;

    [Header("Feedback UI")]
    public TextMeshProUGUI feedbackText;
    public Color errorColor = Color.red;

    [Header("Scene Flow")]
    public string nextSceneName = "MainMenu"; // change if needed

    public void Login()
    {
        string username = usernameInput.text.Trim();
        string password = passwordInput.text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            SetFeedback("Enter username and password.");
            return;
        }

        // 🔥 Check account
        PlayerAccountData account =
            PlayerAccountSaveSystem.GetAccount(username, password);

        if (account == null)
        {
            SetFeedback("Invalid username or password.");
            return;
        }

        // ✅ Success
        CurrentUserManager.SetUser(account);

        // Load next scene (Main Menu)
        SceneManager.LoadScene(nextSceneName);
    }

    private void SetFeedback(string message)
    {
        Debug.Log(message);

        if (feedbackText != null)
        {
            feedbackText.text = message;
            feedbackText.color = errorColor;
        }
    }
}
