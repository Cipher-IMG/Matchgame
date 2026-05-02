using UnityEngine;

public class MatchSettings : MonoBehaviour
{
    public static MatchSettings Instance { get; private set; }

    public enum CpuDifficulty { Easy = 1, Medium = 2, Hard = 3 }
    public enum GameMode { Classic = 0, MatchLeague = 1 } // NEW

    [Header("Game Mode")]
    public GameMode gameMode = GameMode.Classic;

    [Header("CPU")]
    public bool cpuEnabled = true;
    public CpuDifficulty cpuDifficulty = CpuDifficulty.Medium;

    [Header("Timer Rule")]
    public bool useTimer = false;
    public float timerSeconds = 300f;

    [Header("Score Target Rule")]
    public bool useScoreTarget = false;
    public int scoreTarget = 5;

    [Header("Deck / Board")]
    public int totalDeckCards = 56;
    public int boardColumns = 3;
    public int boardRows = 4;

    [Header("Selected Deck")]
    public int selectedDeckIndex = 0;


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public static GameMode CurrentGameMode
    {
        get => Instance != null ? Instance.gameMode : GameMode.Classic;
        set { if (Instance != null) Instance.gameMode = value; }
    }

    public static bool CpuEnabled
    {
        get => Instance != null ? Instance.cpuEnabled : true;
        set { if (Instance != null) Instance.cpuEnabled = value; }
    }

    public static CpuDifficulty CpuLevel
    {
        get => Instance != null ? Instance.cpuDifficulty : CpuDifficulty.Medium;
        set { if (Instance != null) Instance.cpuDifficulty = value; }
    }

    public static bool UseTimer
    {
        get => Instance != null && Instance.useTimer;
        set { if (Instance != null) Instance.useTimer = value; }
    }

    public static float TimerSeconds
    {
        get => Instance != null ? Instance.timerSeconds : 300f;
        set { if (Instance != null) Instance.timerSeconds = Mathf.Max(10f, value); }
    }

    public static bool UseScoreTarget
    {
        get => Instance != null && Instance.useScoreTarget;
        set { if (Instance != null) Instance.useScoreTarget = value; }
    }

    public static int ScoreTarget
    {
        get => Instance != null ? Instance.scoreTarget : 5;
        set { if (Instance != null) Instance.scoreTarget = Mathf.Max(1, value); }
    }

    public static int TotalDeckCards
    {
        get => Instance != null ? Instance.totalDeckCards : 56;
        set
        {
            if (Instance != null)
            {
                int clamped = Mathf.Max(2, value);
                if (clamped % 2 != 0) clamped++;
                Instance.totalDeckCards = clamped;
            }
        }
    }

    public static int SelectedDeckIndex
    {
        get => Instance != null ? Instance.selectedDeckIndex : 0;
        set { if (Instance != null) Instance.selectedDeckIndex = Mathf.Max(0, value); }
    }

    public static int BoardColumns
    {
        get => Instance != null ? Instance.boardColumns : 3;
        set { if (Instance != null) Instance.boardColumns = Mathf.Max(2, value); }
    }

    public static int BoardRows
    {
        get => Instance != null ? Instance.boardRows : 4;
        set { if (Instance != null) Instance.boardRows = Mathf.Max(2, value); }
    }
}