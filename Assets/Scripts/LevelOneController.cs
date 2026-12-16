using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class LevelOneController : MonoBehaviour
{
    [Header("Collection")]
    public int pointsPerItem = 10;
    public float interactionDistance = 4.5f;
    public int targetScore = 100;
    public string nextLevelSceneName = "Level2_RecyclingTown";

    private readonly List<LitterPickup> litter = new List<LitterPickup>();
    private PlayerMovement player;
    private int score;
    private int collected;
    private int totalItems;
    private bool levelCompleted;
    private Text objectiveText;
    private Text scoreText;
    private Text promptText;
    private Text completionScoreText;
    private Text completionMessageText;
    private GameObject completionPanel;
    private LitterPickup nearest;
    private Image progressFill;

    void Start()
    {
        player = FindFirstObjectByType<PlayerMovement>();
        litter.AddRange(FindObjectsByType<LitterPickup>(FindObjectsSortMode.None));
        litter.RemoveAll(item => item == null);
        totalItems = litter.Count;
        targetScore = totalItems * pointsPerItem;
        BuildHUD();
        UpdateHUD();
    }

    void Update()
    {
        if (Time.timeScale <= 0f) return;
        nearest = null;
        float nearestDistance = interactionDistance * interactionDistance;

        if (!levelCompleted && player != null)
        {
            Vector3 playerPosition = player.transform.position;
            foreach (var item in litter)
            {
                if (item == null) continue;
                float distance = (item.transform.position - playerPosition).sqrMagnitude;
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = item;
                }
            }
        }

        if (promptText != null)
        {
            promptText.text = nearest != null
                ? $"Collecting {nearest.displayName}..."
                : string.Empty;
        }

        if (nearest != null)
            Collect(nearest);
    }

    void BuildHUD()
    {
        if (EventSystem.current == null)
            new GameObject("UI Event System", typeof(EventSystem), typeof(StandaloneInputModule));

        var canvasObject = new GameObject("Collection HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1280, 720);

        objectiveText = MakeText(canvasObject.transform, "Collected Count", new Vector2(0, 1), new Vector2(24, -24), 27, TextAnchor.UpperLeft);
        scoreText = MakeText(canvasObject.transform, "Player Score", new Vector2(1, 1), new Vector2(-24, -24), 27, TextAnchor.UpperRight);
        progressFill = CreateProgressBar(canvasObject.transform, "Score Progress", new Vector2(320, 18));
        promptText = MakeText(canvasObject.transform, "Interaction Prompt", new Vector2(0.5f, 0), new Vector2(0, 54), 25, TextAnchor.MiddleCenter);
        promptText.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        promptText.rectTransform.sizeDelta = new Vector2(900, 54);
        canvasObject.AddComponent<PauseMenuController>();

        BuildCompletionPanel(canvasObject.transform);
    }

    void BuildCompletionPanel(Transform canvas)
    {
        completionPanel = new GameObject("Level Completed Panel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        completionPanel.transform.SetParent(canvas, false);
        var panelRect = completionPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        completionPanel.GetComponent<Image>().color = new Color(0.02f, 0.07f, 0.06f, 0.88f);

        var title = MakeText(completionPanel.transform, "Completed Title", new Vector2(0.5f, 0.68f), new Vector2(0, 0), 48, TextAnchor.MiddleCenter);
        title.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        title.rectTransform.sizeDelta = new Vector2(900, 70);
        title.text = "LEVEL COMPLETED!";

        completionScoreText = MakeText(completionPanel.transform, "Final Score", new Vector2(0.5f, 0.55f), Vector2.zero, 32, TextAnchor.MiddleCenter);
        completionScoreText.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        completionScoreText.rectTransform.sizeDelta = new Vector2(800, 52);

        completionMessageText = MakeText(completionPanel.transform, "Next Level Message", new Vector2(0.5f, 0.43f), Vector2.zero, 20, TextAnchor.MiddleCenter);
        completionMessageText.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        completionMessageText.rectTransform.sizeDelta = new Vector2(850, 48);

        CreateButton(completionPanel.transform, "Next Level", new Vector2(-125, -95), GoToNextLevel);
        CreateButton(completionPanel.transform, "Restart", new Vector2(125, -95), RestartLevel);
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
        rect.sizeDelta = new Vector2(220, 62);

        var image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.12f, 0.48f, 0.3f, 1f);
        var button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        var labelText = MakeText(buttonObject.transform, label + " Label", new Vector2(0.5f, 0.5f), Vector2.zero, 23, TextAnchor.MiddleCenter);
        labelText.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        labelText.rectTransform.sizeDelta = rect.sizeDelta;
        labelText.text = label;
    }

    Text MakeText(Transform parent, string label, Vector2 anchor, Vector2 position, int size, TextAnchor alignment)
    {
        var go = new GameObject(label, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(anchor.x == 1 ? 1 : 0, anchor.y);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(500, 48);

        var text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.color = Color.white;
        text.alignment = alignment;
        text.fontStyle = FontStyle.Bold;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        var outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0, 0, 0, 0.85f);
        outline.effectDistance = new Vector2(2, -2);
        return text;
    }

    void UpdateHUD()
    {
        if (objectiveText != null)
            objectiveText.text = $"Garbage collected: {collected}/{totalItems}";
        if (scoreText != null)
            scoreText.text = $"Score: {score}/{targetScore}";
        if (progressFill != null)
            progressFill.fillAmount = targetScore > 0 ? Mathf.Clamp01((float)score / targetScore) : 1f;
    }

    static Image CreateProgressBar(Transform parent, string label, Vector2 size)
    {
        var background = new GameObject(label + " Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        background.transform.SetParent(parent, false);
        var bgRect = background.GetComponent<RectTransform>();
        bgRect.anchorMin = bgRect.anchorMax = new Vector2(0.5f, 1f);
        bgRect.pivot = new Vector2(0.5f, 1f);
        bgRect.anchoredPosition = new Vector2(0, -25);
        bgRect.sizeDelta = size;
        background.GetComponent<Image>().color = new Color(0.06f, 0.12f, 0.10f, 0.92f);

        var fill = new GameObject(label + " Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        fill.transform.SetParent(background.transform, false);
        var fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(3, 3);
        fillRect.offsetMax = new Vector2(-3, -3);
        var image = fill.GetComponent<Image>();
        image.color = new Color(0.35f, 0.86f, 0.37f, 1f);
        image.type = Image.Type.Filled;
        image.fillMethod = Image.FillMethod.Horizontal;
        image.fillOrigin = (int)Image.OriginHorizontal.Left;
        image.fillAmount = 0f;
        return image;
    }

    void Collect(LitterPickup item)
    {
        if (item == null) return;
        litter.Remove(item);
        collected++;
        score += pointsPerItem;
        Destroy(item.gameObject);
        UpdateHUD();

        if (!levelCompleted && collected >= totalItems)
            CompleteLevel();
    }

    void CompleteLevel()
    {
        levelCompleted = true;
        PlayerPrefs.SetInt(MainMenuController.LevelTwoUnlockedKey, 1);
        PlayerPrefs.Save();
        completionScoreText.text = $"Final Score: {score}";
        completionMessageText.text = $"All {totalItems} pieces of garbage collected. Ready for Level 2?";
        completionPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void RestartLevel()
    {
        var currentScene = SceneManager.GetActiveScene();
        if (currentScene.buildIndex >= 0)
            SceneManager.LoadScene(currentScene.buildIndex);
        else
            SceneManager.LoadScene(currentScene.path);
    }

    void GoToNextLevel()
    {
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            if (Path.GetFileNameWithoutExtension(scenePath) == nextLevelSceneName)
            {
                SceneManager.LoadScene(i);
                return;
            }
        }

        completionMessageText.text = $"Add {nextLevelSceneName} to Build Settings to continue.";
    }
}
