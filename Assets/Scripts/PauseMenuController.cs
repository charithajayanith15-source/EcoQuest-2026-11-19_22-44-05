using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenuController : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    public string mainMenuScene = "MainMenu";
    private GameObject pausePanel;
    private bool paused;

    void Awake()
    {
        IsPaused = false;
        BuildPauseMenu();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (paused) Resume();
            else Pause();
        }
    }

    void BuildPauseMenu()
    {
        if (EventSystem.current == null)
            new GameObject("UI Event System", typeof(EventSystem), typeof(StandaloneInputModule));

        var canvasObject = new GameObject("Pause Menu Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);

        pausePanel = new GameObject("Pause Menu Panel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        pausePanel.transform.SetParent(canvasObject.transform, false);
        var panelRect = pausePanel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        pausePanel.GetComponent<Image>().color = new Color(0.015f, 0.045f, 0.04f, 0.9f);

        MakeText(pausePanel.transform, "Paused Title", "PAUSED", new Vector2(0.5f, 0.68f), Vector2.zero, new Vector2(800, 80), 48);
        CreateButton(pausePanel.transform, "Resume", new Vector2(0, 80), Resume);
        CreateButton(pausePanel.transform, "Restart", new Vector2(0, -5), Restart);
        CreateButton(pausePanel.transform, "Main Menu", new Vector2(0, -90), ReturnToMenu);
        pausePanel.SetActive(false);
    }

    void Pause()
    {
        paused = true;
        IsPaused = true;
        Time.timeScale = 0f;
        BackgroundMusicController.Pause();
        pausePanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Resume()
    {
        paused = false;
        IsPaused = false;
        Time.timeScale = 1f;
        BackgroundMusicController.Resume();
        pausePanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Restart()
    {
        paused = false;
        IsPaused = false;
        Time.timeScale = 1f;
        BackgroundMusicController.Resume();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void ReturnToMenu()
    {
        paused = false;
        IsPaused = false;
        Time.timeScale = 1f;
        BackgroundMusicController.Stop();
        SceneManager.LoadScene(mainMenuScene);
    }

    static Text MakeText(Transform parent, string objectName, string value, Vector2 anchor, Vector2 position, Vector2 size, int fontSize)
    {
        var go = new GameObject(objectName, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        var text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = value;
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.fontStyle = FontStyle.Bold;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        var outline = go.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(2, -2);
        return text;
    }

    static void CreateButton(Transform parent, string label, Vector2 position, UnityAction action)
    {
        var go = new GameObject(label + " Button", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(300, 60);
        var image = go.GetComponent<Image>();
        image.color = new Color(0.14f, 0.45f, 0.28f, 1f);
        var button = go.GetComponent<Button>();
        button.targetGraphic = image;
        UIButtonClickSound.AddTo(button);
        button.onClick.AddListener(action);
        MakeText(go.transform, "Button Label", label, new Vector2(0.5f, 0.5f), Vector2.zero, rect.sizeDelta, 23);
    }

    void OnDisable()
    {
        if (paused) Time.timeScale = 1f;
        if (paused) BackgroundMusicController.Resume();
        paused = false;
        IsPaused = false;
    }
}
