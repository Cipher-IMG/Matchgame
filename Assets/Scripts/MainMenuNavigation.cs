using UnityEngine;
using UnityEngine.UI;

public class MainMenuNavigation : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject arenaPanel;
    [SerializeField] private GameObject communityPanel;
    [SerializeField] private GameObject marketplacePanel;
    [SerializeField] private GameObject safeBoxPanel;
    [SerializeField] private GameObject defaultPanel;

    [SerializeField] private GameObject profilePanel; // NEW

    [Header("Bottom Bar Button Images")]
    [SerializeField] private Image arenaButtonImage;
    [SerializeField] private Image communityButtonImage;
    [SerializeField] private Image marketplaceButtonImage;
    [SerializeField] private Image safeBoxButtonImage;

    [Header("Top Bar Button Images")]
    [SerializeField] private Image profileButtonImage; // NEW

    [Header("Colors")]
    [SerializeField] private Color normalColor = Color.white;

    [SerializeField] private Color arenaSelectedColor = Color.red;
    [SerializeField] private Color communitySelectedColor = Color.cyan;
    [SerializeField] private Color marketplaceSelectedColor = Color.yellow;
    [SerializeField] private Color safeBoxSelectedColor = Color.green;

    [SerializeField] private Color profileSelectedColor = Color.white; // NEW (set in inspector)

    private GameObject _currentPanel;

    private void Start()
    {
        if (defaultPanel == null)
            defaultPanel = arenaPanel;

        ShowOnly(defaultPanel, null, Color.clear);
    }

    public void ToggleArena() => Toggle(arenaPanel, arenaButtonImage, arenaSelectedColor);
    public void ToggleCommunity() => Toggle(communityPanel, communityButtonImage, communitySelectedColor);
    public void ToggleMarketplace() => Toggle(marketplacePanel, marketplaceButtonImage, marketplaceSelectedColor);
    public void ToggleSafeBox() => Toggle(safeBoxPanel, safeBoxButtonImage, safeBoxSelectedColor);

    public void ToggleProfile() => Toggle(profilePanel, profileButtonImage, profileSelectedColor); // NEW

    private void Toggle(GameObject panel, Image buttonImage, Color selectedColor)
    {
        if (panel == null)
        {
            Debug.LogWarning("Tried to toggle a panel, but it was not assigned.");
            return;
        }

        if (_currentPanel == panel)
        {
            // Close panel then if nothing else go back to default
            ShowOnly(defaultPanel, null, Color.clear);
        }
        else
        {
            ShowOnly(panel, buttonImage, selectedColor);
        }
    }

    private void ShowOnly(GameObject panelToShow, Image buttonToHighlight, Color selectedColor)
    {
        // Panels
        SetActiveSafe(arenaPanel, false);
        SetActiveSafe(communityPanel, false);
        SetActiveSafe(marketplacePanel, false);
        SetActiveSafe(safeBoxPanel, false);
        SetActiveSafe(defaultPanel, false);
        SetActiveSafe(profilePanel, false); // NEW

        SetActiveSafe(panelToShow, true);
        _currentPanel = panelToShow;

        // Button colors
        ResetAllButtonColors();

        if (buttonToHighlight != null)
            buttonToHighlight.color = selectedColor;
    }

    private void ResetAllButtonColors()
    {
        SetColorSafe(arenaButtonImage, normalColor);
        SetColorSafe(communityButtonImage, normalColor);
        SetColorSafe(marketplaceButtonImage, normalColor);
        SetColorSafe(safeBoxButtonImage, normalColor);
        SetColorSafe(profileButtonImage, normalColor); // NEW
    }

    private void SetActiveSafe(GameObject go, bool active)
    {
        if (go != null) go.SetActive(active);
    }

    private void SetColorSafe(Image img, Color color)
    {
        if (img != null) img.color = color;
    }
}





