using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelTwoSortingController : MonoBehaviour
{
    [Header("Gameplay")]
    public float pickupDistance = 3.5f;
    public float binDistance = 3.5f;
    public int pointsPerCorrectSort = 20;
    public int requiredSortedItems = 14;
    public float timeLimitSeconds = 180f;

    private readonly List<WasteItem> wasteItems = new List<WasteItem>();
    private readonly List<SortingBin> bins = new List<SortingBin>();
    private PlayerMovement player;
    private WasteCategory carriedCategory;
    private string carriedItemName = "";
    private bool hasCarriedItem;
    private int score;
    private int sortedCount;
    private int totalItems;
    private bool levelCompleted;
    private float timeRemaining;
    private float feedbackUntil;
    private string feedbackMessage = "";
    private Color feedbackColor = Color.white;
    private Text scoreText;
    private Text timerText;
    private Text progressText;
    private Text collectedText;
    private Text carriedText;
    private Text promptText;
    private Text feedbackText;
    private Text pointsPopupText;
    private float pointsPopupUntil;
    private Text finalScoreText;
    private Text completionTitleText;
    private Text completionSubtitleText;
    private GameObject completionPanel;
    private RectTransform timerBarFill;
    private float timerBarFullWidth;

    void Start()
    {
        if (PlayerPrefs.GetInt(MainMenuController.LevelTwoUnlockedKey, 0) != 1)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
            return;
        }

        player = FindFirstObjectByType<PlayerMovement>();
        BackgroundMusicController.Play();
        wasteItems.AddRange(FindObjectsByType<WasteItem>(FindObjectsSortMode.None));
        bins.AddRange(FindObjectsByType<SortingBin>(FindObjectsSortMode.None));
        wasteItems.RemoveAll(item => item == null);
        bins.RemoveAll(bin => bin == null);
        totalItems = wasteItems.Count;
        if (requiredSortedItems <= 0 || requiredSortedItems > totalItems)
            requiredSortedItems = totalItems;
        timeRemaining = Mathf.Max(1f, timeLimitSeconds);
        BuildHUD();
        UpdateHUD();
    }

    void Update()
    {
        UpdatePointsPopup();
        if (feedbackText != null)
        {
            feedbackText.text = Time.time <= feedbackUntil ? feedbackMessage : "";
            feedbackText.color = feedbackColor;
        }
        if (Time.timeScale <= 0f) return;
        if (levelCompleted || player == null) return;

        timeRemaining -= Time.deltaTime;
        UpdateTimerHUD();
        if (timeRemaining <= 0f)
        {
            TimeExpired();
            return;
        }

        if (!hasCarriedItem)
            UpdatePickup();
        else
            UpdateSorting();
    }

    void UpdatePickup()
    {
        WasteItem nearest = FindNearest(wasteItems, pickupDistance);
        if (nearest == null)
        {
            promptText.text = "Walk close to waste to pick it up";
            return;
        }

        promptText.text = $"Close to {nearest.displayName} — collecting automatically";
        PickupSoundEffect.Play(nearest.transform.position);
        wasteItems.Remove(nearest);
        carriedCategory = nearest.category;
        carriedItemName = nearest.displayName;
        hasCarriedItem = true;
        feedbackMessage = $"Picked up {nearest.displayName}. Take it to the {nearest.category} bin.";
        feedbackColor = new Color(0.9f, 0.95f, 1f);
        feedbackUntil = Time.time + 3f;
        Destroy(nearest.gameObject);
        UpdateHUD();
    }

    void UpdateSorting()
    {
        SortingBin nearest = FindNearest(bins, binDistance);
        if (nearest == null)
        {
            promptText.text = $"Carrying: {carriedItemName} — approach a recycling bin";
            return;
        }

        promptText.text = $"Press E to place {carriedItemName} in the {nearest.displayName}";
        if (Input.GetKeyDown(KeyCode.E))
            SortInto(nearest);
    }

    T FindNearest<T>(List<T> candidates, float range) where T : Component
    {
        T nearest = null;
        float bestDistance = range * range;
        Vector3 playerPosition = player.transform.position;
        foreach (var candidate in candidates)
        {
            if (candidate == null) continue;
            float distance = (candidate.transform.position - playerPosition).sqrMagnitude;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearest = candidate;
            }
        }
        return nearest;
    }

    void SortInto(SortingBin bin)
    {
        PickupSoundEffect.PlaySort(bin.transform.position, bin.category == carriedCategory);
        if (bin.category != carriedCategory)
        {
            feedbackMessage = $"Wrong bin! {carriedItemName} belongs in the {carriedCategory} bin.";
            feedbackColor = new Color(1f, 0.38f, 0.3f);
            feedbackUntil = Time.time + 3.5f;
            return;
        }

        hasCarriedItem = false;
        carriedItemName = "";
        sortedCount++;
        score += pointsPerCorrectSort;
        ShowPointsPopup(pointsPerCorrectSort);
        feedbackMessage = $"Correct! +{pointsPerCorrectSort} points";
        feedbackColor = new Color(0.35f, 1f, 0.55f);
        feedbackUntil = Time.time + 2.5f;
        UpdateHUD();

        if (sortedCount >= requiredSortedItems)
            CompleteLevel();
    }

    void ShowPointsPopup(int points)
    {
        if (pointsPopupText == null) return;
        pointsPopupText.text = $"+{points}";
        pointsPopupText.rectTransform.anchoredPosition = new Vector2(0, 48);
        pointsPopupUntil = Time.unscaledTime + 1.1f;
        pointsPopupText.color = new Color(0.35f, 1f, 0.5f, 1f);
    }

    void UpdatePointsPopup()
    {
        if (pointsPopupText == null || string.IsNullOrEmpty(pointsPopupText.text)) return;
        float remaining = pointsPopupUntil - Time.unscaledTime;
        if (remaining <= 0f)
        {
            pointsPopupText.text = string.Empty;
            return;
        }

        float elapsed = 1.1f - remaining;
        pointsPopupText.rectTransform.anchoredPosition = new Vector2(0, 48 + elapsed * 34f);
        Color color = pointsPopupText.color;
        color.a = Mathf.Clamp01(remaining / 1.1f);
        pointsPopupText.color = color;
    }

    void BuildHUD()
    {
        if (EventSystem.current == null)
            new GameObject("UI Event System", typeof(EventSystem), typeof(StandaloneInputModule));

        var canvasObject = new GameObject("Level 2 Sorting HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        canvasObject.AddComponent<PauseMenuController>();

        progressText = MakeText(canvasObject.transform, "Sorting Progress", new Vector2(0, 1), new Vector2(24, -24), 25, TextAnchor.UpperLeft, new Vector2(500, 48));
        scoreText = MakeText(canvasObject.transform, "Sorting Score", new Vector2(1, 1), new Vector2(-24, -24), 25, TextAnchor.UpperRight, new Vector2(400, 48));
        timerText = MakeText(canvasObject.transform, "Time Remaining", new Vector2(1, 1), new Vector2(-24, -62), 22, TextAnchor.UpperRight, new Vector2(400, 40));
        collectedText = MakeText(canvasObject.transform, "Collected Count", new Vector2(0, 1), new Vector2(24, -64), 20, TextAnchor.UpperLeft, new Vector2(420, 40));
        carriedText = MakeText(canvasObject.transform, "Carrying Item", new Vector2(0, 1), new Vector2(24, -104), 20, TextAnchor.UpperLeft, new Vector2(650, 40));
        timerBarFill = CreateProgressBar(canvasObject.transform, out timerBarFullWidth);
        promptText = MakeText(canvasObject.transform, "Sorting Prompt", new Vector2(0.5f, 0), new Vector2(0, 76), 22, TextAnchor.MiddleCenter, new Vector2(1000, 48));
        feedbackText = MakeText(canvasObject.transform, "Sorting Feedback", new Vector2(0.5f, 0), new Vector2(0, 35), 24, TextAnchor.MiddleCenter, new Vector2(1050, 48));
        pointsPopupText = MakeText(canvasObject.transform, "Points Popup", new Vector2(0.5f, 0.5f), new Vector2(0, 48), 48, TextAnchor.MiddleCenter, new Vector2(320, 80));
        pointsPopupText.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        pointsPopupText.color = new Color(0.35f, 1f, 0.5f, 0f);
        BuildCompletionPanel(canvasObject.transform);
    }

    Text MakeText(Transform parent, string name, Vector2 anchor, Vector2 position, int size, TextAnchor alignment, Vector2 dimensions)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(anchor.x == 1 ? 1 : anchor.x == 0.5f ? 0.5f : 0, anchor.y);
        rect.anchoredPosition = position;
        rect.sizeDelta = dimensions;
        var text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.color = Color.white;
        text.alignment = alignment;
        text.fontStyle = FontStyle.Bold;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        var outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0, 0, 0, 0.9f);
        outline.effectDistance = new Vector2(2, -2);
        return text;
    }

    void UpdateHUD()
    {
        if (progressText != null) progressText.text = $"Sorted: {sortedCount}/{requiredSortedItems}";
        if (scoreText != null) scoreText.text = $"Score: {score}";
        if (collectedText != null) collectedText.text = $"Garbage collected: {totalItems - wasteItems.Count}/{totalItems}";
        if (carriedText != null) carriedText.text = hasCarriedItem ? $"Carrying: {carriedItemName} ({carriedCategory})" : "Carrying: Nothing";
        UpdateTimerHUD();
    }

    void UpdateTimerHUD()
    {
        if (timerText == null) return;
        int seconds = Mathf.CeilToInt(Mathf.Max(0f, timeRemaining));
        timerText.text = $"Time: {seconds / 60:00}:{seconds % 60:00}";
        timerText.color = seconds <= 30 ? new Color(1f, 0.4f, 0.32f) : Color.white;
        if (timerBarFill != null)
        {
            float remainingFraction = timeLimitSeconds > 0f ? Mathf.Clamp01(timeRemaining / timeLimitSeconds) : 0f;
            Vector2 fillSize = timerBarFill.sizeDelta;
            fillSize.x = timerBarFullWidth * remainingFraction;
            timerBarFill.sizeDelta = fillSize;
        }
    }

    static RectTransform CreateProgressBar(Transform parent, out float fullWidth)
    {
        var background = new GameObject("Time Remaining Bar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        background.transform.SetParent(parent, false);
        var bgRect = background.GetComponent<RectTransform>();
        bgRect.anchorMin = bgRect.anchorMax = new Vector2(0.5f, 1f);
        bgRect.pivot = new Vector2(0.5f, 1f);
        bgRect.anchoredPosition = new Vector2(0f, -25f);
        bgRect.sizeDelta = new Vector2(360f, 18f);
        background.GetComponent<Image>().color = new Color(0.06f, 0.12f, 0.10f, 0.92f);

        var fill = new GameObject("Time Remaining Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        fill.transform.SetParent(background.transform, false);
        var fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = fillRect.anchorMax = new Vector2(0f, 0.5f);
        fillRect.pivot = new Vector2(0f, 0.5f);
        fillRect.anchoredPosition = new Vector2(3f, 0f);
        fillRect.sizeDelta = new Vector2(bgRect.sizeDelta.x - 6f, bgRect.sizeDelta.y - 6f);
        fullWidth = fillRect.sizeDelta.x;
        var image = fill.GetComponent<Image>();
        image.color = new Color(0.35f, 0.86f, 0.37f, 1f);
        image.type = Image.Type.Simple;
        return fillRect;
    }

    void BuildCompletionPanel(Transform canvas)
    {
        completionPanel = new GameObject("Level Completed Panel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        completionPanel.transform.SetParent(canvas, false);
        var rect = completionPanel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        completionPanel.GetComponent<Image>().color = new Color(0.02f, 0.07f, 0.06f, 0.9f);

        completionTitleText = MakeText(completionPanel.transform, "Completed Title", new Vector2(0.5f, 0.68f), Vector2.zero, 48, TextAnchor.MiddleCenter, new Vector2(900, 70));
        completionTitleText.text = "LEVEL COMPLETED!";
        finalScoreText = MakeText(completionPanel.transform, "Final Score", new Vector2(0.5f, 0.55f), Vector2.zero, 32, TextAnchor.MiddleCenter, new Vector2(800, 55));
        completionSubtitleText = MakeText(completionPanel.transform, "Completion Subtitle", new Vector2(0.5f, 0.44f), Vector2.zero, 22, TextAnchor.MiddleCenter, new Vector2(900, 48));
        completionSubtitleText.text = "All required waste has been sorted correctly.";
        CreateButton(completionPanel.transform, "Level Select", new Vector2(-125, -90), ReturnToMenu);
        CreateButton(completionPanel.transform, "Restart Level", new Vector2(125, -90), RestartLevel);
        completionPanel.SetActive(false);
    }

    void CreateButton(Transform parent, string label, Vector2 position, UnityAction action)
    {
        var buttonObject = new GameObject(label + " Button", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        var rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(240, 62);
        var image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.12f, 0.48f, 0.3f, 1f);
        var button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        UIButtonClickSound.AddTo(button);
        button.onClick.AddListener(action);
        var labelText = MakeText(buttonObject.transform, label + " Label", new Vector2(0.5f, 0.5f), Vector2.zero, 23, TextAnchor.MiddleCenter, rect.sizeDelta);
        labelText.text = label;
    }

    void CompleteLevel()
    {
        levelCompleted = true;
        completionTitleText.text = "LEVEL COMPLETED!";
        completionSubtitleText.text = "All required waste has been sorted correctly.";
        finalScoreText.text = $"Final Score: {score}";
        completionPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void TimeExpired()
    {
        levelCompleted = true;
        completionTitleText.text = "TIME'S UP!";
        completionSubtitleText.text = "The time limit ended before all required waste was sorted.";
        finalScoreText.text = $"Final Score: {score}";
        completionPanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
