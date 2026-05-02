using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LobbyActions : MonoBehaviour
{
    [Header("Game Mode")]
    public TMP_Dropdown gameModeDropdown; // NEW

    [Header("CPU")]
    public Toggle cpuToggle;
    public TMP_Dropdown cpuDifficultyDropdown;

    [Header("Timer")]
    public Toggle timerToggle;
    public TMP_Dropdown timerDropdown;

    [Header("Score Target")]
    public Toggle scoreTargetToggle;
    public TMP_Dropdown scoreTargetDropdown;

    [Header("Deck Selection")]
    public TMP_Dropdown deckDropdown;

    void Start()
    {
        RefreshUI();
    }

    public void StartMatch()
    {
        // Game Mode
        if (gameModeDropdown != null)
            MatchSettings.CurrentGameMode = (MatchSettings.GameMode)gameModeDropdown.value;

        // CPU
        MatchSettings.CpuEnabled = cpuToggle != null && cpuToggle.isOn;

        if (cpuDifficultyDropdown != null)
            MatchSettings.CpuLevel = (MatchSettings.CpuDifficulty)(cpuDifficultyDropdown.value + 1);

        // Timer
        MatchSettings.UseTimer = timerToggle != null && timerToggle.isOn;

        if (timerDropdown != null)
            MatchSettings.TimerSeconds = DropdownToTimerSeconds(timerDropdown.value);

        // Score Target (disabled in Match League)
        bool isLeague = MatchSettings.CurrentGameMode == MatchSettings.GameMode.MatchLeague;

        MatchSettings.UseScoreTarget =
            !isLeague && scoreTargetToggle != null && scoreTargetToggle.isOn;

        if (scoreTargetDropdown != null)
            MatchSettings.ScoreTarget = DropdownToScoreTarget(scoreTargetDropdown.value);

        if (deckDropdown != null)
        {
            MatchSettings.SelectedDeckIndex = deckDropdown.value;
        }

        SceneFlow.GoToMatch();
    }

    public void OnGameModeChanged(int index)
    {
        bool isLeague = index == 1;

        if (scoreTargetToggle != null)
            scoreTargetToggle.interactable = !isLeague;

        if (scoreTargetDropdown != null)
            scoreTargetDropdown.interactable = !isLeague && scoreTargetToggle.isOn;
    }

    public void OnCpuToggleChanged(bool isOn)
    {
        if (cpuDifficultyDropdown != null)
            cpuDifficultyDropdown.interactable = isOn;
    }

    public void OnTimerToggleChanged(bool isOn)
    {
        if (timerDropdown != null)
            timerDropdown.interactable = isOn;
    }

    public void OnScoreTargetToggleChanged(bool isOn)
    {
        if (scoreTargetDropdown != null)
            scoreTargetDropdown.interactable = isOn;
    }

    public void RefreshUI()
    {
        if (cpuDifficultyDropdown != null && cpuToggle != null)
            cpuDifficultyDropdown.interactable = cpuToggle.isOn;

        if (timerDropdown != null && timerToggle != null)
            timerDropdown.interactable = timerToggle.isOn;

        if (scoreTargetDropdown != null && scoreTargetToggle != null)
            scoreTargetDropdown.interactable = scoreTargetToggle.isOn;
    }

    float DropdownToTimerSeconds(int index)
    {
        switch (index)
        {
            case 0: return 300f;
            case 1: return 600f;
            case 2: return 900f;
            default: return 300f;
        }
    }

    int DropdownToScoreTarget(int index)
    {
        switch (index)
        {
            case 0: return 5;
            case 1: return 10;
            case 2: return 15;
            case 3: return 20;
            default: return 5;
        }
    }
}