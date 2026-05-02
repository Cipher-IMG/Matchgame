using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MatchGameManager : MonoBehaviour
{
    [Header("Match League")]
    public Color whiteColor = Color.white;
    public Color greenColor = Color.green;
    public Color blueColor = Color.blue;
    public Color purpleColor = new Color(0.6f, 0f, 1f);
    public Color redColor = Color.red;

    private Dictionary<int, int> pairValues = new Dictionary<int, int>();

    [Header("Top Bar - Usernames")]
    public TextMeshProUGUI player1UsernameText;
    public TextMeshProUGUI player2UsernameText;

    [Header("Top Bar - Status")]
    public TextMeshProUGUI player1StatusText;
    public TextMeshProUGUI player2StatusText;

    [Header("XP Rewards")]
    public int playerXPForWin = 100;
    public int playerXPForLoss = 40;
    public int playerXPForDraw = 60;

    public int deckXPForWin = 75;
    public int deckXPForLoss = 25;
    public int deckXPForDraw = 40;

    [Header("End Game XP UI")]
    public Slider playerEndXPBar;
    public TextMeshProUGUI playerEndLevelText;

    public TextMeshProUGUI deckEndNameText;
    public Slider deckEndXPBar;
    public TextMeshProUGUI deckEndLevelText;

    public float rewardStepDelay = 1.0f;

    [Header("Score Panel")]
    public TextMeshProUGUI player1ScoreText;
    public TextMeshProUGUI player2ScoreText;
    public TextMeshProUGUI matchInfoText;

    [Header("Flip Over Timing")]
    public float revealDelay = 1f;
    public float resultSoundDelay = 0.3f;

    [Header("Optional Timer UI")]
    public TextMeshProUGUI timerText;

    [Header("End Game Overlay")]
    public GameObject endGameOverlay;
    public TextMeshProUGUI endGameTitleText;
    public Button restartButton;
    public Button backToLobbyButton;

    [Header("CPU")]
    public bool cpuEnabled = true;
    public float cpuThinkDelay = 1.0f;
    public float cpuPickDelay = 1.5f;
    public MatchSettings.CpuDifficulty cpuDifficulty = MatchSettings.CpuDifficulty.Medium;

    float rememberChance = 0.85f;
    float useKnownMatchChance = 0.85f;
    float mistakeChance = 0.10f;
    float forgetChancePerTurn = 0.05f;
    int maxRememberedCards = 999;

    private readonly Dictionary<int, List<CardView>> cpuMemory = new Dictionary<int, List<CardView>>();
    private readonly List<CardView> allCards = new List<CardView>();
    private Coroutine cpuRoutine;

    [Header("Board Spawning")]
    public Transform cardGridParent;
    public GameObject cardPrefab;
    public int columns = 3;
    public int rows = 4;
    public bool clearExistingCards = true;

    [Header("Special Pair Modifiers")]
    [Range(0f, 1f)] public float extraTurnChancePerPair = 0.10f;
    [Range(0f, 1f)] public float shuffleChancePerPair = 0.10f;
    [Range(0, 10)] public int guaranteedMinimumDynamicPairs = 0;
    public float shufflePause = 0.25f;

    [Header("Reward Reveal Flow")]
    public RectTransform rewardStageRoot;
    public TextMeshProUGUI rewardStageText;

    public GameObject playerXPGroup;
    public TextMeshProUGUI playerXPText;
    public TextMeshProUGUI playerLevelText;
    public Slider playerXPSlider;

    public GameObject deckXPGroup;
    public TextMeshProUGUI deckNameText;
    public TextMeshProUGUI deckXPText;
    public TextMeshProUGUI deckLevelText;
    public Slider deckXPSlider;

    public GameObject finalSummaryGroup;
    public TextMeshProUGUI finalSummaryText;

    [Header("Reward Animation")]
    public float popInDuration = 0.18f;
    public float popOutDuration = 0.14f;
    public float slideUpAmount = 90f;
    public float xpFillDuration = 2.0f;

    [Header("Reward Labels")]
    public RectTransform matchCoinLabel;

    [Header("Reward FX")]
    public AudioSource rewardAudioSource;

    public AudioClip coinTickSFX;
    [Range(0f, 1f)] public float coinTickVolume = 1f;

    public AudioClip playerXPFillSFX;
    [Range(0f, 1f)] public float playerXPFillVolume = 1f;

    public AudioClip deckXPFillSFX;
    [Range(0f, 1f)] public float deckXPFillVolume = 1f;

    public AudioClip coinPopOutSFX;
    [Range(0f, 1f)] public float coinPopOutVolume = 1f;

    public AudioClip playerXPPopOutSFX;
    [Range(0f, 1f)] public float playerXPPopOutVolume = 1f;

    public AudioClip deckXPPopOutSFX;
    [Range(0f, 1f)] public float deckXPPopOutVolume = 1f;

    public AudioClip levelUpSFX;
    [Range(0f, 1f)] public float levelUpVolume = 1f;

    public ParticleSystem coinRewardFX;
    public ParticleSystem playerXPRewardFX;
    public ParticleSystem deckXPRewardFX;
    public ParticleSystem levelUpFX;

    [System.Serializable]
    public class DeckDefinition
    {
        public string deckName;
        public Sprite[] cardFaces;
    }

    [Header("Deck Faces")]
    public DeckDefinition[] decks;
    private int selectedDeckIndex = 0;

    private readonly Dictionary<int, CardView.CardModifierType> pairModifiers =
        new Dictionary<int, CardView.CardModifierType>();

    private int player1Score = 0;
    private int player2Score = 0;
    private bool isPlayerTurn = true;

    private int player1StoredExtraTurns = 0;
    private int player2StoredExtraTurns = 0;

    private string player1Username = "Player 1";
    private string player2Username = "CPU";

    private CardView firstPick;
    private CardView secondPick;
    private bool resolving;
    private bool isCpuActing = false;
    private bool matchEnded = false;
    private bool waitingForRewardClick = false;

    // Deck system
    private readonly List<int> undealtPairIds = new List<int>();
    private int totalDeckCards = 56;
    private int totalPairsInDeck = 28;
    private int matchedPairsCleared = 0;

    // Rules
    private bool useTimer = false;
    private float timerRemaining = 300f;

    private bool useScoreTarget = false;
    private int scoreTarget = 5;

    [Header("Shuffle FX")]
    public float shuffleFxDuration = 0.28f;
    public float shuffleFxScale = 1.08f;
    public float shuffleFxRotateAmount = 10f;

    [Header("Top Bar - MatchCoin")]
    public TextMeshProUGUI matchCoinText;

    [Header("MatchCoin Rewards")]
    public int coinsForWin = 10;
    public int coinsForLoss = 5;
    public int coinsForDraw = 7;

    private bool rewardGranted = false;

    void Start()
    {
        selectedDeckIndex = MatchSettings.SelectedDeckIndex;

        cpuEnabled = MatchSettings.CpuEnabled;
        cpuDifficulty = MatchSettings.CpuLevel;

        useTimer = MatchSettings.UseTimer;
        timerRemaining = MatchSettings.TimerSeconds;

        useScoreTarget = MatchSettings.UseScoreTarget;
        scoreTarget = MatchSettings.ScoreTarget;

        totalDeckCards = MatchSettings.TotalDeckCards;
        if (totalDeckCards % 2 != 0) totalDeckCards++;
        totalPairsInDeck = totalDeckCards / 2;

        columns = MatchSettings.BoardColumns;
        rows = MatchSettings.BoardRows;

        ApplyCpuDifficulty(cpuDifficulty);

        if (endGameOverlay) endGameOverlay.SetActive(false);
        if (restartButton) restartButton.onClick.AddListener(RestartMatch);
        if (backToLobbyButton) backToLobbyButton.onClick.AddListener(BackToLobby);

        InitializePlayers();
        BuildDeck();
        BuildPairModifiers();
        SpawnBoard();
        UpdateScoreUI();
        UpdateTurnUI();
        UpdateMatchInfoUI();
        UpdateTimerUI();
        UpdateMatchCoinUI();
    }

    void Update()
    {
        if (matchEnded) return;

        if (useTimer)
        {
            timerRemaining -= Time.deltaTime;
            if (timerRemaining < 0f) timerRemaining = 0f;

            UpdateTimerUI();

            if (timerRemaining <= 0f)
                EndGame();
        }
    }

    void InitializePlayers()
    {
        if (CurrentUserManager.IsLoggedIn() && CurrentUserManager.CurrentUser != null)
            player1Username = CurrentUserManager.CurrentUser.username;
        else
            player1Username = "Player 1";

        player2Username = cpuEnabled ? "CPU" : "Player 2";

        if (player1UsernameText) player1UsernameText.text = player1Username;
        if (player2UsernameText) player2UsernameText.text = player2Username;
    }

    void UpdateMatchCoinUI()
    {
        if (!matchCoinText) return;

        if (CurrentUserManager.IsLoggedIn())
            matchCoinText.text = "" + CurrentUserManager.GetMatchCoins();
        else
            matchCoinText.text = "0";
    }

    void BuildDeck()
    {
        undealtPairIds.Clear();
        pairValues.Clear();

        for (int i = 1; i <= totalPairsInDeck; i++)
        {
            undealtPairIds.Add(i);

            int roll = Random.Range(0, 100);

            int value =
                roll < 50 ? 5 :
                roll < 75 ? 10 :
                roll < 90 ? 25 :
                roll < 98 ? 35 : 50;

            pairValues[i] = value;
        }

        Shuffle(undealtPairIds);
    }

    void BuildPairModifiers()
    {
        pairModifiers.Clear();

        List<int> normalPairs = new List<int>();
        List<int> dynamicPairsAssigned = new List<int>();

        for (int pairId = 1; pairId <= totalPairsInDeck; pairId++)
        {
            float roll = UnityEngine.Random.value;

            // Roll extra turn first
            if (roll < extraTurnChancePerPair)
            {
                pairModifiers[pairId] = CardView.CardModifierType.ExtraTurn;
                dynamicPairsAssigned.Add(pairId);
                continue;
            }

            // Roll shuffle second
            if (UnityEngine.Random.value < shuffleChancePerPair)
            {
                pairModifiers[pairId] = CardView.CardModifierType.Shuffle;
                dynamicPairsAssigned.Add(pairId);
                continue;
            }

            normalPairs.Add(pairId);
        }

        // Safety net: guarantee at least some dynamic pairs
        int currentDynamicCount = dynamicPairsAssigned.Count;
        int needed = Mathf.Max(0, guaranteedMinimumDynamicPairs - currentDynamicCount);

        if (needed > 0 && normalPairs.Count > 0)
        {
            Shuffle(normalPairs);

            for (int i = 0; i < needed && i < normalPairs.Count; i++)
            {
                int pairId = normalPairs[i];

                // Randomly choose which modifier this guaranteed one gets
                if (UnityEngine.Random.value < 0.5f)
                    pairModifiers[pairId] = CardView.CardModifierType.ExtraTurn;
                else
                    pairModifiers[pairId] = CardView.CardModifierType.Shuffle;
            }
        }
    }

    CardView.CardModifierType GetModifierForPair(int pairId)
    {
        if (pairModifiers.TryGetValue(pairId, out var modifier))
            return modifier;

        return CardView.CardModifierType.None;
    }

    public void SpawnBoard()
    {
        allCards.Clear();
        cpuMemory.Clear();

        if (!cardGridParent)
        {
            Debug.LogError("MatchGameManager: cardGridParent is not assigned.");
            return;
        }

        if (!cardPrefab)
        {
            Debug.LogError("MatchGameManager: cardPrefab is not assigned.");
            return;
        }

        if (clearExistingCards)
        {
            for (int i = cardGridParent.childCount - 1; i >= 0; i--)
                Destroy(cardGridParent.GetChild(i).gameObject);
        }

        int totalBoardCards = columns * rows;

        for (int i = 0; i < totalBoardCards; i++)
        {
            GameObject cardObj = Instantiate(cardPrefab, cardGridParent, false);
            cardObj.name = $"Card_{i:00}";

            var view = cardObj.GetComponent<CardView>();
            if (!view)
            {
                Debug.LogError("Card prefab is missing CardView component.");
                continue;
            }

            allCards.Add(view);
        }

        FillBoardFromDeck();
    }

    void FillBoardFromDeck()
    {
        int totalBoardCards = allCards.Count;
        List<int> boardIds = new List<int>();
        int pairsNeeded = totalBoardCards / 2;

        for (int i = 0; i < pairsNeeded; i++)
        {
            if (undealtPairIds.Count <= 0)
                break;

            int pairId = DrawNextPairId();
            boardIds.Add(pairId);
            boardIds.Add(pairId);
        }

        RefreshAllCardModifierVisuals();
        Shuffle(boardIds);

        for (int i = 0; i < allCards.Count; i++)
        {
            var card = allCards[i];

            if (i < boardIds.Count)
                InitCardFromPair(card, boardIds[i]);
            else
                card.SetEmpty();
        }
    }

    void ApplyLeagueVisual(CardView card)
    {
        if (card == null) return;

        if (MatchSettings.CurrentGameMode != MatchSettings.GameMode.MatchLeague)
        {
            card.ApplyLeagueVisual(Color.clear, 0);
            return;
        }

        if (!pairValues.ContainsKey(card.pairId))
            return;

        int value = pairValues[card.pairId];

        Color color =
            value == 5 ? whiteColor :
            value == 10 ? greenColor :
            value == 25 ? blueColor :
            value == 35 ? purpleColor :
            redColor;

        card.ApplyLeagueVisual(color, value);
    }

    int DrawNextPairId()
    {
        int lastIndex = undealtPairIds.Count - 1;
        int value = undealtPairIds[lastIndex];
        undealtPairIds.RemoveAt(lastIndex);
        return value;
    }

    void RefillMatchedCards(CardView a, CardView b)
    {
        if (a == null || b == null) return;

        RemoveCardFromCpuMemory(a);
        RemoveCardFromCpuMemory(b);

        if (undealtPairIds.Count > 0)
        {
            int newPair = DrawNextPairId();
            AssignCardFromPair(a, newPair, true);

            CardView randomExisting = GetRandomExistingCard(a, b);

            if (randomExisting != null)
                AssignCardFromPair(b, randomExisting.pairId, true);
            else
                AssignCardFromPair(b, newPair, true);
        }
        else
        {
            a.SetEmpty();
            b.SetEmpty();
        }

        RefreshAllCardModifierVisuals();
    }

    CardView GetRandomExistingCard(CardView excludeA, CardView excludeB)
    {
        List<CardView> valid = new List<CardView>();

        foreach (var c in allCards)
        {
            if (c == null) continue;
            if (c == excludeA || c == excludeB) continue;
            if (c.isEmpty) continue;

            valid.Add(c);
        }

        if (valid.Count == 0) return null;
        return valid[Random.Range(0, valid.Count)];
    }

    void UpdateScoreUI()
    {
        if (player1ScoreText) player1ScoreText.text = player1Score.ToString();
        if (player2ScoreText) player2ScoreText.text = player2Score.ToString();
    }

    void UpdateTurnUI()
    {
        if (isPlayerTurn)
        {
            if (player1StatusText)
            {
                player1StatusText.text = player1StoredExtraTurns > 0
                    ? $"Your Turn (+{player1StoredExtraTurns})"
                    : "Your Turn";
            }

            if (player2StatusText) player2StatusText.text = "";
        }
        else
        {
            if (player1StatusText) player1StatusText.text = "";

            if (player2StatusText)
            {
                string baseText = cpuEnabled ? "Thinking..." : "Player 2 Turn";

                if (player2StoredExtraTurns > 0)
                    player2StatusText.text = $"{baseText} (+{player2StoredExtraTurns})";
                else
                    player2StatusText.text = baseText;
            }
        }
    }

    void UpdateMatchInfoUI()
    {
        if (!matchInfoText) return;

        if (useTimer && useScoreTarget)
            matchInfoText.text = $"First to {scoreTarget} or best score at time end";
        else if (useTimer && !useScoreTarget)
            matchInfoText.text = "Best score before timer ends";
        else if (!useTimer && useScoreTarget)
            matchInfoText.text = $"First to {scoreTarget}";
        else
            matchInfoText.text = $"Deck battle - highest score after {totalPairsInDeck} pairs";
    }

    void UpdateTimerUI()
    {
        if (!timerText) return;

        if (!useTimer)
        {
            timerText.text = "";
            return;
        }

        int minutes = Mathf.FloorToInt(timerRemaining / 60f);
        int seconds = Mathf.FloorToInt(timerRemaining % 60f);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    public void OnCardSelected(CardView card)
    {
        if (matchEnded) return;
        if (resolving) return;
        if (!card) return;
        if (card.isEmpty) return;

        if (cpuEnabled && !isPlayerTurn && !isCpuActing) return;

        if (firstPick == null)
        {
            firstPick = card;
            card.RevealAnimated();
            RememberCard(card);
            return;
        }

        if (card == firstPick) return;

        if (secondPick == null)
        {
            secondPick = card;
            card.RevealAnimated();
            RememberCard(card);
            StartCoroutine(ResolvePicks());
        }
    }

    IEnumerator PlayMatchedCardsOut(CardView a, CardView b)
    {
        Coroutine ca = null;
        Coroutine cb = null;

        if (a != null) ca = StartCoroutine(a.PlayMatchedReplaceOutAnimation());
        if (b != null) cb = StartCoroutine(b.PlayMatchedReplaceOutAnimation());

        if (ca != null) yield return ca;
        if (cb != null) yield return cb;
    }

    IEnumerator ShuffleBoardRoutine()
    {
        List<CardView> activeCards = new List<CardView>();
        List<int> targetIndices = new List<int>();

        foreach (var card in allCards)
        {
            if (card == null) continue;
            if (card.isEmpty) continue;

            // IMPORTANT: stop any refill/flip animation so shuffle doesn't fight it
            card.ForceResetVisualState();

            activeCards.Add(card);
            targetIndices.Add(card.transform.GetSiblingIndex());
        }

        if (activeCards.Count <= 1)
            yield break;

        List<RectTransform> rects = new List<RectTransform>();
        List<Vector3> startScales = new List<Vector3>();
        List<Quaternion> startRotations = new List<Quaternion>();
        List<float> randomRotations = new List<float>();

        for (int i = 0; i < activeCards.Count; i++)
        {
            RectTransform rt = activeCards[i].transform as RectTransform;
            rects.Add(rt);
            startScales.Add(Vector3.one);
            startRotations.Add(Quaternion.identity);
            randomRotations.Add(UnityEngine.Random.Range(-shuffleFxRotateAmount, shuffleFxRotateAmount));
        }

        float half = shuffleFxDuration * 0.5f;
        float t = 0f;

        // pop / rotate outward
        while (t < half)
        {
            t += Time.deltaTime;
            float n = Mathf.Clamp01(t / half);

            for (int i = 0; i < rects.Count; i++)
            {
                if (rects[i] == null) continue;

                rects[i].localScale = Vector3.Lerp(Vector3.one, Vector3.one * shuffleFxScale, n);
                rects[i].localRotation = Quaternion.Lerp(
                    Quaternion.identity,
                    Quaternion.Euler(0f, 0f, randomRotations[i]),
                    n
                );
            }

            yield return null;
        }

        // actual shuffle
        targetIndices.Sort();
        Shuffle(activeCards);

        for (int i = 0; i < activeCards.Count; i++)
            activeCards[i].transform.SetSiblingIndex(targetIndices[i]);

        yield return new WaitForSeconds(0.06f);

        // settle back
        t = 0f;
        while (t < half)
        {
            t += Time.deltaTime;
            float n = Mathf.Clamp01(t / half);

            for (int i = 0; i < rects.Count; i++)
            {
                if (rects[i] == null) continue;

                rects[i].localScale = Vector3.Lerp(Vector3.one * shuffleFxScale, Vector3.one, n);
                rects[i].localRotation = Quaternion.Lerp(
                    Quaternion.Euler(0f, 0f, randomRotations[i]),
                    Quaternion.identity,
                    n
                );
            }

            yield return null;
        }

        // hard reset at end so nothing remains warped
        for (int i = 0; i < rects.Count; i++)
        {
            if (rects[i] == null) continue;
            rects[i].localScale = Vector3.one;
            rects[i].localRotation = Quaternion.identity;
        }

        yield return new WaitForSeconds(shufflePause);
    }

    void AwardStoredExtraTurn()
    {
        if (isPlayerTurn)
            player1StoredExtraTurns++;
        else
            player2StoredExtraTurns++;
    }

    bool ConsumeStoredExtraTurnIfAny()
    {
        if (isPlayerTurn)
        {
            if (player1StoredExtraTurns > 0)
            {
                player1StoredExtraTurns--;
                return true;
            }
        }
        else
        {
            if (player2StoredExtraTurns > 0)
            {
                player2StoredExtraTurns--;
                return true;
            }
        }

        return false;
    }

    private IEnumerator PlayMatchResultDelayed(bool isMatch, float delay, CardView a, CardView b)
    {
        yield return new WaitForSeconds(delay);

        if (isMatch)
        {
            MatchSFXManager.Instance?.PlayMatchMade();

            //particle effect same time as sound
            a?.PlayMatchFX();
            b?.PlayMatchFX();
        }
        else
        {
            MatchSFXManager.Instance?.PlayMatchFailed();
        }
    }

    private IEnumerator ResolvePicks()
    {
        resolving = true;
        SetAllCardsInteractable(false);

        bool isMatch = (firstPick && secondPick && firstPick.pairId == secondPick.pairId);

        StartCoroutine(PlayMatchResultDelayed(isMatch, resultSoundDelay, firstPick, secondPick));

        yield return new WaitForSeconds(revealDelay);


        if (isMatch)
        {

            CardView matchedA = firstPick;
            CardView matchedB = secondPick;
            CardView.CardModifierType matchedModifier = GetModifierForPair(matchedA.pairId);

            matchedA.LockMatched();
            matchedB.LockMatched();

            int points = 1;

            if (MatchSettings.CurrentGameMode == MatchSettings.GameMode.MatchLeague)
                points = pairValues[firstPick.pairId];

            if (isPlayerTurn) player1Score += points;
            else player2Score += points;

            matchedPairsCleared++;
            UpdateScoreUI();

            if (matchedModifier == CardView.CardModifierType.ExtraTurn)
                AwardStoredExtraTurn();

            yield return StartCoroutine(PlayMatchedCardsOut(matchedA, matchedB));
            RefillMatchedCards(matchedA, matchedB);

            if (matchedModifier == CardView.CardModifierType.Shuffle)
            {
                PlayShuffleFXOnAllCards();
                yield return StartCoroutine(ShuffleBoardRoutine());
            }

            UpdateTurnUI();

            if (CheckForGameOver())
                yield break;
        }
        else
        {

            if (firstPick) firstPick.HideAnimated();
            if (secondPick) secondPick.HideAnimated();

            yield return new WaitForSeconds(0.2f);

            bool usedStoredTurn = ConsumeStoredExtraTurnIfAny();

            if (!usedStoredTurn)
                isPlayerTurn = !isPlayerTurn;

            UpdateTurnUI();
        }

        firstPick = null;
        secondPick = null;

        yield return new WaitForSeconds(0.2f);

        resolving = false;

        if (cpuEnabled)
        {
            if (isPlayerTurn)
            {
                SetAllCardsInteractable(true);
            }
            else
            {
                if (cpuRoutine != null) StopCoroutine(cpuRoutine);
                cpuRoutine = StartCoroutine(CpuTurnRoutine());
            }
        }
        else
        {
            SetAllCardsInteractable(true);
        }
    }

    bool CheckForGameOver()
    {
        if (matchEnded) return true;

        bool deckFinished = (matchedPairsCleared >= totalPairsInDeck && undealtPairIds.Count == 0 && AllBoardSlotsEmpty());

        if (useScoreTarget)
        {
            if (player1Score >= scoreTarget || player2Score >= scoreTarget)
            {
                EndGame();
                return true;
            }
        }

        if (deckFinished)
        {
            EndGame();
            return true;
        }

        return false;
    }

    bool AllBoardSlotsEmpty()
    {
        foreach (var card in allCards)
        {
            if (card != null && !card.isEmpty)
                return false;
        }
        return true;
    }

    void EndGame()
    {
        if (matchEnded) return;

        matchEnded = true;
        resolving = true;

        string result;
        int coinReward;
        int playerXPReward;
        int deckXPReward;

        if (player1Score > player2Score)
        {
            result = "You Win!";
            coinReward = coinsForWin;
            playerXPReward = playerXPForWin;
            deckXPReward = deckXPForWin;
        }
        else if (player2Score > player1Score)
        {
            result = cpuEnabled ? "CPU Wins!" : "Player 2 Wins!";
            coinReward = coinsForLoss;
            playerXPReward = playerXPForLoss;
            deckXPReward = deckXPForLoss;
        }
        else
        {
            result = "Draw!";
            coinReward = coinsForDraw;
            playerXPReward = playerXPForDraw;
            deckXPReward = deckXPForDraw;
        }

        if (matchInfoText) matchInfoText.text = result;
        if (endGameTitleText) endGameTitleText.text = result;

        ShowEndGameOverlay();
        DisableAllCards();

        if (!rewardGranted && CurrentUserManager.IsLoggedIn())
        {
            rewardGranted = true;
            StartCoroutine(RewardSequence(result, coinReward, playerXPReward, deckXPReward));
        }
    }

    void ShowEndGameOverlay()
    {
        if (!endGameOverlay) return;
        endGameOverlay.SetActive(true);
        endGameOverlay.transform.SetAsLastSibling();
    }

    public void RestartMatch()
    {
        SceneFlow.GoToMatch();
    }

    public void BackToLobby()
    {
        SceneFlow.GoToLobby();
    }

    void DisableAllCards()
    {
        foreach (var card in allCards)
        {
            if (card != null)
                card.SetInteractable(false);
        }
    }

    void SetAllCardsInteractable(bool canClick)
    {
        if (allCards == null) return;

        foreach (var c in allCards)
        {
            if (c == null) continue;
            if (c.isEmpty) { c.SetInteractable(false); continue; }
            if (c.isMatched) { c.SetInteractable(false); continue; }
            c.SetInteractable(canClick);
        }
    }

    void RememberCard(CardView card)
    {
        if (card == null) return;
        if (card.isMatched) return;
        if (card.isEmpty) return;

        if (cpuEnabled && Random.value > rememberChance)
            return;

        if (!cpuMemory.TryGetValue(card.pairId, out var list))
        {
            list = new List<CardView>();
            cpuMemory[card.pairId] = list;
        }

        list.RemoveAll(x => x == null || x.isMatched || x.isEmpty);

        if (!list.Contains(card))
            list.Add(card);

        if (list.Count > 2)
            list.RemoveRange(2, list.Count - 2);

        EnforceMemoryCap();
    }

    void RemoveCardFromCpuMemory(CardView card)
    {
        if (card == null) return;

        foreach (var kvp in cpuMemory)
            kvp.Value.Remove(card);
    }

    void EnforceMemoryCap()
    {
        if (maxRememberedCards >= 999) return;

        List<CardView> all = new List<CardView>();
        foreach (var kvp in cpuMemory)
        {
            kvp.Value.RemoveAll(x => x == null || x.isMatched || x.isEmpty);
            foreach (var c in kvp.Value)
                if (c != null && !all.Contains(c)) all.Add(c);
        }

        while (all.Count > maxRememberedCards)
        {
            int idx = Random.Range(0, all.Count);
            CardView removeCard = all[idx];
            all.RemoveAt(idx);

            foreach (var kvp in cpuMemory)
                kvp.Value.Remove(removeCard);
        }
    }

    void MaybeForgetSomeMemory()
    {
        if (forgetChancePerTurn <= 0f) return;
        if (Random.value > forgetChancePerTurn) return;

        var keys = new List<int>(cpuMemory.Keys);
        if (keys.Count == 0) return;

        int k = keys[Random.Range(0, keys.Count)];
        var list = cpuMemory[k];
        if (list == null || list.Count == 0) return;

        int idx = Random.Range(0, list.Count);
        list.RemoveAt(idx);

        if (list.Count == 0)
            cpuMemory.Remove(k);
    }

    List<CardView> GetAvailableCards()
    {
        var available = new List<CardView>();
        foreach (var c in allCards)
        {
            if (c == null) continue;
            if (c.isEmpty) continue;
            if (c.isMatched) continue;
            if (c.isRevealed) continue;
            available.Add(c);
        }
        return available;
    }

    bool TryGetKnownMatch(out CardView a, out CardView b)
    {
        a = null;
        b = null;

        foreach (var kvp in cpuMemory)
        {
            var list = kvp.Value;
            if (list == null) continue;

            list.RemoveAll(x => x == null || x.isMatched || x.isEmpty);

            if (list.Count >= 2)
            {
                var c1 = list[0];
                var c2 = list[1];

                if (c1 != null && c2 != null &&
                    c1 != c2 &&
                    !c1.isMatched && !c2.isMatched &&
                    !c1.isRevealed && !c2.isRevealed &&
                    !c1.isEmpty && !c2.isEmpty)
                {
                    a = c1;
                    b = c2;
                    return true;
                }
            }
        }

        return false;
    }

    IEnumerator CpuTurnRoutine()
    {
        if (!cpuEnabled) yield break;
        if (isPlayerTurn) yield break;
        if (matchEnded) yield break;

        isCpuActing = true;

        SetAllCardsInteractable(false);
        UpdateTurnUI();
        yield return new WaitForSeconds(cpuThinkDelay);

        MaybeForgetSomeMemory();

        CardView pick1 = null;
        CardView pick2 = null;

        bool hasKnown = TryGetKnownMatch(out var knownA, out var knownB);
        bool useKnown = hasKnown && (Random.value <= useKnownMatchChance);

        if (useKnown && Random.value < mistakeChance)
            useKnown = false;

        if (useKnown)
        {
            pick1 = knownA;
            pick2 = knownB;
        }
        else
        {
            var available = GetAvailableCards();
            if (available.Count < 2)
            {
                isCpuActing = false;
                yield break;
            }

            pick1 = available[Random.Range(0, available.Count)];
            available.Remove(pick1);
            pick2 = available[Random.Range(0, available.Count)];
        }

        if (pick1 != null)
        {
            OnCardSelected(pick1);
            RememberCard(pick1);
        }

        yield return new WaitForSeconds(cpuPickDelay);

        if (pick2 != null && !matchEnded)
        {
            OnCardSelected(pick2);
            RememberCard(pick2);
        }

        isCpuActing = false;
    }

    void ApplyCpuDifficulty(MatchSettings.CpuDifficulty level)
    {
        switch (level)
        {
            case MatchSettings.CpuDifficulty.Easy:
                cpuThinkDelay = 1.5f;
                cpuPickDelay = 2f;
                rememberChance = 0.45f;
                useKnownMatchChance = 0.35f;
                mistakeChance = 0.40f;
                forgetChancePerTurn = 0.25f;
                maxRememberedCards = 6;
                break;

            case MatchSettings.CpuDifficulty.Medium:
                cpuThinkDelay = 1.5f;
                cpuPickDelay = 1.5f;
                rememberChance = 0.80f;
                useKnownMatchChance = 0.75f;
                mistakeChance = 0.15f;
                forgetChancePerTurn = 0.08f;
                maxRememberedCards = 8;
                break;

            case MatchSettings.CpuDifficulty.Hard:
                cpuThinkDelay = 1.5f;
                cpuPickDelay = 1.0f;
                rememberChance = 1.0f;
                useKnownMatchChance = 1.0f;
                mistakeChance = 0.0f;
                forgetChancePerTurn = 0.0f;
                maxRememberedCards = 999;
                break;
        }
    }

    void Shuffle(List<int> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int j = Random.Range(i, list.Count);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    void Shuffle(List<CardView> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int j = Random.Range(i, list.Count);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    void AssignCardFromPair(CardView card, int pairId, bool animateIn = true)
    {
        if (card == null) return;

        CardView.CardModifierType modifier = GetModifierForPair(pairId);

        if (animateIn)
            card.AssignNewCard(pairId, modifier);
        else
            card.AssignNewCard(pairId, modifier, false);

        ApplyLeagueVisual(card);
    }

    void InitCardFromPair(CardView card, int pairId)
    {
        if (card == null) return;

        CardView.CardModifierType modifier = GetModifierForPair(pairId);
        card.Init(this, pairId, modifier);

        ApplyLeagueVisual(card);
    }

    void RefreshAllCardModifierVisuals()
    {
        foreach (var card in allCards)
        {
            if (card == null) continue;
            if (card.isEmpty) continue;

            card.RefreshModifierVisual(GetModifierForPair(card.pairId));
        }
    }
    public void PlayShuffleFXOnAllCards()
    {
        foreach (var card in allCards)
        {
            if (card == null) continue;
            if (card.isEmpty) continue;

            card.PlayShuffleBoardFX();
        }
    }

    public Sprite GetFaceSpriteForPair(int pairId)
    {
        if (decks == null || decks.Length == 0)
            return null;

        int safeDeckIndex = Mathf.Clamp(selectedDeckIndex, 0, decks.Length - 1);
        DeckDefinition deck = decks[safeDeckIndex];

        if (deck == null || deck.cardFaces == null || deck.cardFaces.Length == 0)
            return null;

        int spriteIndex = pairId - 1;

        if (spriteIndex < 0 || spriteIndex >= deck.cardFaces.Length)
            return null;

        return deck.cardFaces[spriteIndex];
    }

    IEnumerator RewardSequence(string result, int coinReward, int playerXPReward, int deckXPReward)
    {
        if (restartButton) restartButton.gameObject.SetActive(false);
        if (backToLobbyButton) backToLobbyButton.gameObject.SetActive(false);

        if (rewardStageText) rewardStageText.gameObject.SetActive(false);
        if (playerXPGroup) playerXPGroup.SetActive(false);
        if (deckXPGroup) deckXPGroup.SetActive(false);
        if (finalSummaryGroup) finalSummaryGroup.SetActive(false);

        if (endGameTitleText)
            endGameTitleText.text = result;

        // -------------------------
        // 1. MatchCoin reward
        // -------------------------
        if (rewardStageText)
            rewardStageText.text = "+0 MatchCoin";

        PlayFX(coinRewardFX);

        if (rewardStageText)
        {
            yield return StartCoroutine(PopIn(rewardStageText.rectTransform));

            if (matchCoinLabel != null)
                yield return StartCoroutine(PopIn(matchCoinLabel));

            yield return StartCoroutine(AnimateMatchCoinReward(coinReward));
            yield return StartCoroutine(WaitForRewardClick());
            yield return StartCoroutine(PopOutAndSlideUp(
                rewardStageText.rectTransform,
                coinPopOutSFX,
                coinPopOutVolume
            ));

            if (matchCoinLabel != null)
            {
                yield return StartCoroutine(PopOutAndSlideUp(
                    matchCoinLabel,
                    null,
                    0f
                ));
            }
        }

        // -------------------------
        // 2. Player XP reward
        // -------------------------
        int playerLevelBefore = CurrentUserManager.GetPlayerLevel();
        int playerXPBefore = CurrentUserManager.GetPlayerXP();
        int playerNeededBefore = CurrentUserManager.GetXPNeededForLevel(playerLevelBefore);

        CurrentUserManager.AddPlayerXP(playerXPReward);

        int playerLevelAfter = CurrentUserManager.GetPlayerLevel();
        int playerXPAfter = CurrentUserManager.GetPlayerXP();
        int playerNeededAfter = CurrentUserManager.GetXPNeededForLevel(playerLevelAfter);

        if (playerXPText)
            playerXPText.text = $"+{playerXPReward} Player XP";

        if (playerLevelText)
            playerLevelText.text = $"Lv. {playerLevelBefore}";

        if (playerXPSlider)
        {
            playerXPSlider.minValue = 0;
            playerXPSlider.maxValue = playerNeededAfter;
            playerXPSlider.value = playerXPBefore;
        }

        PlayFX(playerXPRewardFX);

        RectTransform playerXPRect = playerXPGroup != null ? playerXPGroup.GetComponent<RectTransform>() : null;

        yield return StartCoroutine(PopIn(playerXPRect));
        yield return StartCoroutine(AnimateXPBarWithLevelUps(
            playerXPSlider,
            playerLevelText,
            playerLevelBefore,
            playerXPBefore,
            playerXPReward,
            playerXPFillSFX,
            playerXPFillVolume
        ));

        if (playerLevelText)
            playerLevelText.text = $"Lv. {playerLevelAfter}";

        yield return StartCoroutine(WaitForRewardClick());
        yield return StartCoroutine(PopOutAndSlideUp(
            playerXPRect,
            playerXPPopOutSFX,
            playerXPPopOutVolume
        ));

        // -------------------------
        // 3. Deck XP reward
        // -------------------------
        string deckName = GetSelectedDeckName();

        DeckProgressData deckBefore = CurrentUserManager.GetDeckProgress(deckName);
        int deckLevelBefore = deckBefore != null ? deckBefore.level : 1;
        int deckXPBefore = deckBefore != null ? deckBefore.xp : 0;
        int deckNeededBefore = CurrentUserManager.GetXPNeededForLevel(deckLevelBefore);

        CurrentUserManager.AddDeckXP(deckName, deckXPReward);

        DeckProgressData deckAfter = CurrentUserManager.GetDeckProgress(deckName);
        int deckLevelAfter = deckAfter != null ? deckAfter.level : 1;
        int deckXPAfter = deckAfter != null ? deckAfter.xp : 0;
        int deckNeededAfter = CurrentUserManager.GetXPNeededForLevel(deckLevelAfter);

        if (deckNameText)
            deckNameText.text = deckName;

        if (deckXPText)
            deckXPText.text = $"+{deckXPReward} Deck XP";

        if (deckLevelText)
            deckLevelText.text = $"Lv. {deckLevelBefore}";

        if (deckXPSlider)
        {
            deckXPSlider.minValue = 0;
            deckXPSlider.maxValue = deckNeededAfter;
            deckXPSlider.value = deckXPBefore;
        }

        PlayFX(deckXPRewardFX);

        RectTransform deckXPRect = deckXPGroup != null ? deckXPGroup.GetComponent<RectTransform>() : null;

        yield return StartCoroutine(PopIn(deckXPRect));
        yield return StartCoroutine(AnimateXPBarWithLevelUps(
            deckXPSlider,
            deckLevelText,
            deckLevelBefore,
            deckXPBefore,
            deckXPReward,
            deckXPFillSFX,
            deckXPFillVolume
        ));
        if (deckLevelText)
            deckLevelText.text = $"Lv. {deckLevelAfter}";

        yield return StartCoroutine(WaitForRewardClick());
        yield return StartCoroutine(PopOutAndSlideUp(
            deckXPRect,
            deckXPPopOutSFX,
            deckXPPopOutVolume
        ));

        // -------------------------
        // 4. Final summary
        // -------------------------
        if (finalSummaryText)
        {
            finalSummaryText.text =
                $"REWARDS\n\n" +
                $"+{coinReward} MatchCoin\n" +
                $"+{playerXPReward} Player XP\n" +
                $"+{deckXPReward} {deckName} XP\n\n" +
                $"Player Level: {playerLevelAfter}\n" +
                $"{deckName} Level: {deckLevelAfter}";
        }

        RectTransform finalRect = finalSummaryGroup != null ? finalSummaryGroup.GetComponent<RectTransform>() : null;

        yield return StartCoroutine(PopIn(finalRect));

        if (restartButton) restartButton.gameObject.SetActive(true);
        if (backToLobbyButton) backToLobbyButton.gameObject.SetActive(true);
    }

    string GetSelectedDeckName()
    {
        if (decks == null || decks.Length == 0)
            return "Default Deck";

        int safeIndex = Mathf.Clamp(selectedDeckIndex, 0, decks.Length - 1);

        if (decks[safeIndex] == null || string.IsNullOrEmpty(decks[safeIndex].deckName))
            return "Deck " + safeIndex;

        return decks[safeIndex].deckName;
    }

    private IEnumerator WaitForRewardClick()
    {
        waitingForRewardClick = true;

        while (!Input.GetMouseButtonDown(0) && !Input.GetKeyDown(KeyCode.Space) && !Input.GetKeyDown(KeyCode.Return))
            yield return null;

        waitingForRewardClick = false;
    }

    private void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (rewardAudioSource != null && clip != null)
            rewardAudioSource.PlayOneShot(clip, volume);
    }

    private void PlayFX(ParticleSystem fx)
    {
        if (fx != null)
            fx.Play();
    }

    private IEnumerator PopIn(RectTransform target)
    {
        if (target == null) yield break;

        Vector3 finalScale = GetOriginalRewardScale(target);

        target.gameObject.SetActive(true);
        target.localScale = Vector3.zero;

        float t = 0f;

        while (t < popInDuration)
        {
            t += Time.unscaledDeltaTime;
            float n = Mathf.Clamp01(t / popInDuration);

            float scale = Mathf.Lerp(0f, 1.12f, n);
            target.localScale = finalScale * scale;

            yield return null;
        }

        t = 0f;

        while (t < 0.08f)
        {
            t += Time.unscaledDeltaTime;
            float n = Mathf.Clamp01(t / 0.08f);

            float scale = Mathf.Lerp(1.12f, 1f, n);
            target.localScale = finalScale * scale;

            yield return null;
        }

        target.localScale = finalScale;
    }

    private IEnumerator PopOutAndSlideUp(RectTransform target, AudioClip popOutClip = null, float popOutVolume = 1f)
    {
        if (target == null) yield break;

        Vector3 originalScale = GetOriginalRewardScale(target);

        Vector2 startPos = target.anchoredPosition;
        Vector2 endPos = startPos + new Vector2(0f, slideUpAmount);

        float t = 0f;

        PlaySFX(popOutClip, popOutVolume);

        while (t < popOutDuration)
        {
            t += Time.unscaledDeltaTime;
            float n = Mathf.Clamp01(t / popOutDuration);

            target.anchoredPosition = Vector2.Lerp(startPos, endPos, n);
            target.localScale = Vector3.Lerp(originalScale, Vector3.zero, n);

            yield return null;
        }

        target.gameObject.SetActive(false);
        target.anchoredPosition = startPos;
        target.localScale = originalScale;
    }

    private readonly Dictionary<RectTransform, Vector3> rewardOriginalScales =
    new Dictionary<RectTransform, Vector3>();

    private Vector3 GetOriginalRewardScale(RectTransform target)
    {
        if (target == null) return Vector3.one;

        if (!rewardOriginalScales.TryGetValue(target, out Vector3 scale))
        {
            scale = target.localScale;

            if (scale == Vector3.zero)
                scale = Vector3.one;

            rewardOriginalScales[target] = scale;
        }

        return scale;
    }

    private IEnumerator AnimateXPBarWithLevelUps(
    Slider slider,
    TextMeshProUGUI levelText,
    int startLevel,
    int startXP,
    int xpGained,
    AudioClip fillClip,
    float fillVolume)
    {
        if (slider == null) yield break;

        int currentLevel = startLevel;
        int currentXP = startXP;
        int remainingXP = xpGained;

        while (remainingXP > 0)
        {
            int neededXP = CurrentUserManager.GetXPNeededForLevel(currentLevel);
            int xpToLevel = neededXP - currentXP;
            int xpThisStep = Mathf.Min(remainingXP, xpToLevel);

            int fromXP = currentXP;
            int toXP = currentXP + xpThisStep;

            slider.minValue = 0;
            slider.maxValue = neededXP;
            slider.value = fromXP;

            yield return StartCoroutine(AnimateSliderValue(slider, fromXP, toXP, neededXP, fillClip, fillVolume));

            currentXP = toXP;
            remainingXP -= xpThisStep;

            if (currentXP >= neededXP)
            {
                currentLevel++;
                currentXP = 0;

                if (levelText != null)
                    levelText.text = "Lv. " + currentLevel;

                PlaySFX(levelUpSFX, levelUpVolume);
                PlayFX(levelUpFX);

                yield return StartCoroutine(PulseText(levelText));

                slider.value = 0;
                slider.maxValue = CurrentUserManager.GetXPNeededForLevel(currentLevel);

                yield return new WaitForSecondsRealtime(0.15f);
            }
        }
    }

    private IEnumerator AnimateSliderValue(Slider slider, float from, float to, float max)
    {
        if (slider == null) yield break;

        slider.minValue = 0;
        slider.maxValue = max;
        slider.value = from;

        PlaySFX(playerXPFillSFX, playerXPFillVolume);

        float t = 0f;

        while (t < xpFillDuration)
        {
            t += Time.unscaledDeltaTime;
            float n = Mathf.Clamp01(t / xpFillDuration);

            slider.value = Mathf.Lerp(from, to, n);

            yield return null;
        }

        slider.value = to;
    }

    private IEnumerator AnimateSliderValue(Slider slider, float from, float to, float max, AudioClip fillClip, float fillVolume)
    {
        if (slider == null) yield break;

        slider.minValue = 0;
        slider.maxValue = max;
        slider.value = from;

        PlaySFX(fillClip, fillVolume);

        float t = 0f;

        while (t < xpFillDuration)
        {
            t += Time.unscaledDeltaTime;
            float n = Mathf.Clamp01(t / xpFillDuration);

            slider.value = Mathf.Lerp(from, to, n);

            yield return null;
        }

        slider.value = to;
    }

    private IEnumerator PulseText(TextMeshProUGUI text)
    {
        if (text == null) yield break;

        RectTransform rt = text.rectTransform;
        Vector3 startScale = rt.localScale;
        Vector3 bigScale = startScale * 1.35f;

        float pulseDuration = 0.18f;

        float t = 0f;
        while (t < pulseDuration)
        {
            t += Time.unscaledDeltaTime;
            float n = Mathf.Clamp01(t / pulseDuration);
            rt.localScale = Vector3.Lerp(startScale, bigScale, n);
            yield return null;
        }

        t = 0f;
        while (t < pulseDuration)
        {
            t += Time.unscaledDeltaTime;
            float n = Mathf.Clamp01(t / pulseDuration);
            rt.localScale = Vector3.Lerp(bigScale, startScale, n);
            yield return null;
        }

        rt.localScale = startScale;
    }

    private IEnumerator AnimateMatchCoinReward(int coinReward)
    {
        int startCoins = CurrentUserManager.GetMatchCoins();

        CurrentUserManager.AddMatchCoins(coinReward);

        int endCoins = CurrentUserManager.GetMatchCoins();

        float duration = 2f;

        RectTransform coinTextRect = rewardStageText != null ? rewardStageText.rectTransform : null;
        Vector3 baseScale = coinTextRect != null ? GetOriginalRewardScale(coinTextRect) : Vector3.one;

        int lastShownReward = -1;

        float t = 0f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;

            float n = Mathf.Clamp01(t / duration);

            int shownReward = Mathf.RoundToInt(Mathf.Lerp(0, coinReward, n));
            int shownTotal = Mathf.RoundToInt(Mathf.Lerp(startCoins, endCoins, n));

            if (rewardStageText)
                rewardStageText.text = $"+{shownReward}";

            if (matchCoinText)
                matchCoinText.text = shownTotal.ToString();

            if (shownReward != lastShownReward)
            {
                lastShownReward = shownReward;

                PlaySFX(coinTickSFX, coinTickVolume);

                if (coinTextRect)
                    StartCoroutine(QuickPulse(coinTextRect, baseScale));
            }

            yield return null;
        }

        if (rewardStageText)
            rewardStageText.text = $"+{coinReward}";

        if (matchCoinText)
            matchCoinText.text = endCoins.ToString();
    }

    private IEnumerator QuickPulse(RectTransform target, Vector3 baseScale)
    {
        if (target == null) yield break;

        Vector3 bigScale = baseScale * 1.08f;
        float duration = 0.05f;

        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float n = Mathf.Clamp01(t / duration);
            target.localScale = Vector3.Lerp(baseScale, bigScale, n);
            yield return null;
        }

        t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float n = Mathf.Clamp01(t / duration);
            target.localScale = Vector3.Lerp(bigScale, baseScale, n);
            yield return null;
        }

        target.localScale = baseScale;
    }
}




