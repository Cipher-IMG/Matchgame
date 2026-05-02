using System.Collections;
using TMPro;
using UnityEngine;

public class SignupActions : MonoBehaviour
{
    [Header("Signup Inputs")]
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;
    public TMP_InputField confirmPasswordInput;

    [Header("Feedback UI")]
    public TextMeshProUGUI feedbackText;
    public Color errorColor = Color.red;
    public Color successColor = Color.green;

    [Header("Panel Flow")]
    public LoginUIManager loginUIManager;

    public float successDelay = 1.2f;

    private void OnEnable()
    {
        ClearFeedback();
    }

    public void CreateAccount()
    {
        string username = usernameInput.text.Trim();
        string password = passwordInput.text;
        string confirmPassword = confirmPasswordInput.text;

        if (string.IsNullOrEmpty(username))
        {
            SetFeedback("Please enter a username.", false);
            return;
        }

        if (string.IsNullOrEmpty(password))
        {
            SetFeedback("Please enter a password.", false);
            return;
        }

        if (password != confirmPassword)
        {
            SetFeedback("Passwords do not match.", false);
            return;
        }

        if (PlayerAccountSaveSystem.UsernameExists(username))
        {
            SetFeedback("Username already exists.", false);
            return;
        }

        PlayerAccountData newAccount = new PlayerAccountData
        {
            username = username,
            password = password,
            matchCoins = 100
        };

        newAccount.ownedDecks.Add("Default Deck");

        bool success = PlayerAccountSaveSystem.CreateAccount(newAccount);

        if (!success)
        {
            SetFeedback("Failed to create account.", false);
            return;
        }

        SetFeedback("Account creation successful!", true);
        StartCoroutine(HandleSuccessFlow());
    }

    private void SetFeedback(string message, bool isSuccess)
    {
        Debug.Log(message);

        if (feedbackText != null)
        {
            feedbackText.text = message;
            feedbackText.color = isSuccess ? successColor : errorColor;
        }
    }

    private IEnumerator HandleSuccessFlow()
    {
        yield return new WaitForSeconds(successDelay);

        ClearFields();
        ClearFeedback();

        if (loginUIManager != null)
            loginUIManager.OpenLogin();
    }

    public void ClearFeedback()
    {
        feedbackText.text = "";
    }

    private void ClearFields()
    {
        usernameInput.text = "";
        passwordInput.text = "";
        confirmPasswordInput.text = "";
    }
}
