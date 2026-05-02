using UnityEngine;

public class LoginUIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject loginPanel;
    public GameObject signupPanel;

    [Header("References")]
    public SignupActions signupActions;

    public void OpenSignup()
    {
        loginPanel.SetActive(false);
        signupPanel.SetActive(true);
    }

    public void OpenLogin()
    {
        if (signupActions != null)
            signupActions.ClearFeedback();

        signupPanel.SetActive(false);
        loginPanel.SetActive(true);
    }
}
