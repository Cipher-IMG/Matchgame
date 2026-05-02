using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public enum CardModifierType
    {
        None = 0,
        ExtraTurn = 1,
        Shuffle = 2
    }

    [Header("References")]
    public GameObject front;
    public GameObject back;
    public Button button;

    [Header("Match League")]
    public UnityEngine.UI.Image leagueBorderImage;
    public TextMeshProUGUI leagueValueText;

    [Header("Front Face UI")]
    public UnityEngine.UI.Image faceImage;

    [Header("Optional Debug Label")]
    public TextMeshProUGUI pairLabel;
    public bool showDebugPairNumber = false;

    [Header("Modifier UI (front only)")]
    public UnityEngine.UI.Image modifierIcon;
    public Sprite extraTurnSprite;
    public Sprite shuffleSprite;

    [Header("Flip Settings")]
    public float flipDuration = 0.18f;
    public AnimationCurve flipCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Replace Animation")]
    public float matchedPopDuration = 0.10f;
    public float matchedShrinkDuration = 0.16f;
    public float refillGrowDuration = 0.18f;
    public float matchedPopScale = 1.12f;
    public float refillStartScale = 0.15f;

    [Header("Hover Animation")]
    public float hoverScale = 1.08f;
    public float hoverScaleSpeed = 12f;

    [Header("Card Particle FX")]
    public Transform particleSpawnPoint;
    public GameObject shuffleBoardFxPrefab;
    public GameObject matchFxPrefab;
    public GameObject shuffleIconFxPrefab;
    public GameObject extraTurnIconFxPrefab;
    public float particleLifetime = 2f;

    private bool isHovering;
    private GameObject activeModifierFx;

    [HideInInspector] public int pairId;
    [HideInInspector] public bool isRevealed;
    [HideInInspector] public bool isMatched;
    [HideInInspector] public bool isEmpty;
    [HideInInspector] public CardModifierType cardModifier = CardModifierType.None;

    private MatchGameManager manager;
    private Coroutine flipRoutine;
    private Coroutine scaleRoutine;

    private RectTransform CachedRectTransform
    {
        get
        {
            RectTransform rt = transform as RectTransform;
            if (rt == null) rt = GetComponent<RectTransform>();
            return rt;
        }
    }

    void Update()
    {
        RectTransform rt = CachedRectTransform;

        bool shouldBeLarge = isHovering || isRevealed;
        Vector3 targetScale = shouldBeLarge ? Vector3.one * hoverScale : Vector3.one;

        if (isEmpty || isMatched || flipRoutine != null || scaleRoutine != null)
            targetScale = Vector3.one;

        rt.localScale = Vector3.Lerp(rt.localScale, targetScale, Time.unscaledDeltaTime * hoverScaleSpeed);
    }

    public void Init(MatchGameManager mgr, int id)
    {
        Init(mgr, id, CardModifierType.None);
    }

    public void Init(MatchGameManager mgr, int id, CardModifierType modifier)
    {
        manager = mgr;
        AssignNewCard(id, modifier, false);
    }

    public void AssignNewCard(int id)
    {
        AssignNewCard(id, CardModifierType.None, true);
    }

    public void AssignNewCard(int id, bool animateIn)
    {
        AssignNewCard(id, CardModifierType.None, animateIn);
    }

    public void AssignNewCard(int id, CardModifierType modifier)
    {
        AssignNewCard(id, modifier, true);
    }

    public void AssignNewCard(int id, CardModifierType modifier, bool animateIn)
    {
        StopModifierFX();

        pairId = id;
        cardModifier = modifier;
        isMatched = false;
        isEmpty = false;
        isRevealed = false;
        isHovering = false;

        RefreshFaceVisual();
        RefreshModifierVisual();

        if (button == null) button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClicked);
            button.interactable = true;
        }

        gameObject.SetActive(true);
        ShowBackInstant();

        if (scaleRoutine != null)
            StopCoroutine(scaleRoutine);

        if (animateIn)
            scaleRoutine = StartCoroutine(GrowInRoutine());
        else
            CachedRectTransform.localScale = Vector3.one;
    }

    public void ApplyLeagueVisual(Color color, int value)
    {
        if (leagueBorderImage != null)
        {
            leagueBorderImage.color = color;
            leagueBorderImage.enabled = value > 0;
        }

        if (leagueValueText != null)
        {
            leagueValueText.text = value > 0 ? value.ToString() : "";
            leagueValueText.gameObject.SetActive(value > 0);
        }
    }

    private void RefreshFaceVisual()
    {
        if (pairLabel != null)
        {
            pairLabel.text = showDebugPairNumber ? pairId.ToString() : "";
            pairLabel.gameObject.SetActive(showDebugPairNumber);
        }

        if (faceImage != null)
        {
            Sprite selectedDeckSprite = manager != null
                ? manager.GetFaceSpriteForPair(pairId)
                : null;

            if (selectedDeckSprite != null)
            {
                faceImage.sprite = selectedDeckSprite;
                faceImage.enabled = true;
            }
            else
            {
                faceImage.sprite = null;
                faceImage.enabled = false;
                Debug.LogWarning($"CardView on {name}: No deck sprite found for pairId {pairId}.");
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isEmpty || isMatched || isRevealed) return;
        if (button != null && !button.interactable) return;

        isHovering = true;
        MatchSFXManager.Instance?.PlayHighlight();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
    }

    public void RefreshModifierVisual()
    {
        if (modifierIcon == null)
            return;

        Sprite spriteToUse = null;

        switch (cardModifier)
        {
            case CardModifierType.ExtraTurn:
                spriteToUse = extraTurnSprite;
                break;

            case CardModifierType.Shuffle:
                spriteToUse = shuffleSprite;
                break;
        }

        modifierIcon.sprite = spriteToUse;
        modifierIcon.enabled = spriteToUse != null;
    }

    public void RefreshModifierVisual(CardModifierType modifier)
    {
        cardModifier = modifier;
        RefreshModifierVisual();
    }

    public void ForceResetVisualState()
    {
        StopModifierFX();

        if (flipRoutine != null)
        {
            StopCoroutine(flipRoutine);
            flipRoutine = null;
        }

        if (scaleRoutine != null)
        {
            StopCoroutine(scaleRoutine);
            scaleRoutine = null;
        }

        RectTransform rt = CachedRectTransform;
        if (rt != null)
            rt.localScale = Vector3.one;

        if (isEmpty)
        {
            if (front != null) front.SetActive(false);
            if (back != null) back.SetActive(false);
            return;
        }

        if (isRevealed)
        {
            if (front != null) front.SetActive(true);
            if (back != null) back.SetActive(false);

            PlayCurrentModifierIconFX();
        }
        else
        {
            if (front != null) front.SetActive(false);
            if (back != null) back.SetActive(true);
        }

        RefreshFaceVisual();
        RefreshModifierVisual();
    }

    public void SetEmpty()
    {
        StopModifierFX();

        isEmpty = true;
        isMatched = false;
        isRevealed = false;
        isHovering = false;
        cardModifier = CardModifierType.None;

        if (pairLabel != null)
        {
            pairLabel.text = "";
            pairLabel.gameObject.SetActive(false);
        }

        if (faceImage != null)
        {
            faceImage.sprite = null;
            faceImage.enabled = false;
        }

        if (modifierIcon != null)
        {
            modifierIcon.sprite = null;
            modifierIcon.enabled = false;
        }

        if (front != null) front.SetActive(false);
        if (back != null) back.SetActive(false);

        if (button != null) button.interactable = false;

        CachedRectTransform.localScale = Vector3.zero;
    }

    void OnClicked()
    {
        if (isEmpty) return;
        if (isMatched) return;
        if (isRevealed) return;
        if (flipRoutine != null) return;

        MatchSFXManager.Instance?.PlaySelect();

        manager.OnCardSelected(this);
    }

    public void SetInteractable(bool canClick)
    {
        if (button != null)
            button.interactable = canClick && !isEmpty && !isMatched;
    }

    public void RevealAnimated()
    {
        if (isEmpty || isMatched || isRevealed) return;

        if (flipRoutine != null)
            StopCoroutine(flipRoutine);

        flipRoutine = StartCoroutine(FlipRoutine(true));
    }

    public void HideAnimated()
    {
        if (isEmpty || isMatched || !isRevealed) return;

        if (flipRoutine != null)
            StopCoroutine(flipRoutine);

        isHovering = false;
        flipRoutine = StartCoroutine(FlipRoutine(false));
    }

    public void LockMatched()
    {
        isMatched = true;
        isRevealed = true;

        if (button != null)
            button.interactable = false;
    }

    public IEnumerator PlayMatchedReplaceOutAnimation()
    {
        RectTransform rt = CachedRectTransform;

        if (scaleRoutine != null)
            StopCoroutine(scaleRoutine);

        Vector3 start = Vector3.one;
        Vector3 pop = Vector3.one * matchedPopScale;
        Vector3 end = Vector3.zero;

        float t = 0f;
        while (t < matchedPopDuration)
        {
            t += Time.deltaTime;
            float n = Mathf.Clamp01(t / matchedPopDuration);
            rt.localScale = Vector3.Lerp(start, pop, n);
            yield return null;
        }

        t = 0f;
        while (t < matchedShrinkDuration)
        {
            t += Time.deltaTime;
            float n = Mathf.Clamp01(t / matchedShrinkDuration);
            rt.localScale = Vector3.Lerp(pop, end, n);
            yield return null;
        }

        rt.localScale = Vector3.zero;
    }

    void ShowBackInstant()
    {
        StopModifierFX();

        isRevealed = false;
        isHovering = false;

        if (front != null) front.SetActive(false);
        if (back != null) back.SetActive(true);

        CachedRectTransform.localScale = Vector3.one;
    }

    private IEnumerator GrowInRoutine()
    {
        RectTransform rt = CachedRectTransform;
        Vector3 start = Vector3.one * refillStartScale;
        Vector3 end = Vector3.one;

        rt.localScale = start;

        float t = 0f;
        while (t < refillGrowDuration)
        {
            t += Time.deltaTime;
            float n = Mathf.Clamp01(t / refillGrowDuration);
            rt.localScale = Vector3.Lerp(start, end, n);
            yield return null;
        }

        rt.localScale = Vector3.one;
        scaleRoutine = null;
    }

    private IEnumerator FlipRoutine(bool reveal)
    {
        SetInteractable(false);

        MatchSFXManager.Instance?.PlayFlip();

        RectTransform rt = CachedRectTransform;
        float half = flipDuration * 0.5f;

        for (float t = 0f; t < half; t += Time.unscaledDeltaTime)
        {
            float n = Mathf.Clamp01(t / half);
            float eased = flipCurve.Evaluate(n);
            float sx = Mathf.Lerp(1f, 0f, eased);
            rt.localScale = new Vector3(sx, rt.localScale.y, 1f);
            yield return null;
        }

        rt.localScale = new Vector3(0f, rt.localScale.y, 1f);

        if (reveal)
        {
            if (back != null) back.SetActive(false);
            if (front != null) front.SetActive(true);
            isRevealed = true;

            PlayCurrentModifierIconFX();
        }
        else
        {
            StopModifierFX();

            if (front != null) front.SetActive(false);
            if (back != null) back.SetActive(true);
            isRevealed = false;
        }

        for (float t = 0f; t < half; t += Time.unscaledDeltaTime)
        {
            float n = Mathf.Clamp01(t / half);
            float eased = flipCurve.Evaluate(n);
            float sx = Mathf.Lerp(0f, 1f, eased);
            rt.localScale = new Vector3(sx, rt.localScale.y, 1f);
            yield return null;
        }

        rt.localScale = new Vector3(1f, rt.localScale.y, 1f);

        SetInteractable(true);
        flipRoutine = null;
    }

    public void PlayShuffleBoardFX()
    {
        SpawnTimedParticle(shuffleBoardFxPrefab, true);
    }

    public void PlayMatchFX()
    {
        SpawnTimedParticle(matchFxPrefab);
    }

    public void PlayCurrentModifierIconFX()
    {
        switch (cardModifier)
        {
            case CardModifierType.Shuffle:
                PlayShuffleIconFX();
                break;

            case CardModifierType.ExtraTurn:
                PlayExtraTurnIconFX();
                break;
        }
    }

    public void PlayShuffleIconFX()
    {
        PlayModifierFX(shuffleIconFxPrefab, true);
    }

    public void PlayExtraTurnIconFX()
    {
        PlayModifierFX(extraTurnIconFxPrefab);
    }

    private void PlayModifierFX(GameObject prefab, bool usePrefabTransform = false)
    {
        StopModifierFX();

        if (prefab == null) return;

        Transform spawnParent = particleSpawnPoint != null ? particleSpawnPoint : transform;

        activeModifierFx = Instantiate(prefab, spawnParent);

        if (!usePrefabTransform)
        {
            activeModifierFx.transform.localPosition = Vector3.zero;
            activeModifierFx.transform.localRotation = Quaternion.identity;
            activeModifierFx.transform.localScale = Vector3.one;
        }
    }

    public void StopModifierFX()
    {
        if (activeModifierFx != null)
        {
            Destroy(activeModifierFx);
            activeModifierFx = null;
        }
    }

    private void SpawnTimedParticle(GameObject prefab, bool usePrefabTransform = false)
    {
        if (prefab == null) return;

        Transform spawnParent = particleSpawnPoint != null ? particleSpawnPoint : transform;

        GameObject fx = Instantiate(prefab, spawnParent);

        if (!usePrefabTransform)
        {
            fx.transform.localPosition = Vector3.zero;
            fx.transform.localRotation = Quaternion.identity;
            fx.transform.localScale = Vector3.one;
        }

        Destroy(fx, particleLifetime);
    }
}