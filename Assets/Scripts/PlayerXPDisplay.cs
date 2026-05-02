using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerXPDisplay : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI levelText;
    public Slider xpSlider;
    public TextMeshProUGUI xpText;

    private void OnEnable()
    {
        Refresh();
    }

    private void Update()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (!CurrentUserManager.IsLoggedIn())
        {
            if (levelText) levelText.text = "Lv. 1";
            if (xpSlider) xpSlider.value = 0f;
            if (xpText) xpText.text = "0 / 100";
            return;
        }

        int level = CurrentUserManager.GetPlayerLevel();
        int xp = CurrentUserManager.GetPlayerXP();
        int needed = CurrentUserManager.GetXPNeededForLevel(level);

        if (levelText) levelText.text = "Lv. " + level;

        if (xpSlider)
        {
            xpSlider.minValue = 0f;
            xpSlider.maxValue = needed;
            xpSlider.value = xp;
        }

        if (xpText) xpText.text = xp + " / " + needed;
    }
}
