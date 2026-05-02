using TMPro;
using UnityEngine;

public class MatchCoinDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI matchCoinText;
    [SerializeField] private string prefix = "MatchCoin: ";

    private void Awake()
    {
        if (matchCoinText == null)
            matchCoinText = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void Update()
    {
        // Keeps it always current even if coins change while scene is open
        Refresh();
    }

    public void Refresh()
    {
        if (matchCoinText == null)
            return;

        if (CurrentUserManager.IsLoggedIn())
            matchCoinText.text = prefix + CurrentUserManager.GetMatchCoins().ToString();
        else
            matchCoinText.text = prefix + "0";
    }
}
