using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    public const string LevelTwoUnlockedKey = "EcoQuest.Level2Unlocked";

    public string levelOneScene = "Level1_CleanupTown";
    public string levelTwoScene = "Level2_RecyclingTown";

    void Start()
    {
        Time.timeScale = 1f;
        BackgroundMusicController.Play();
        if (EventSystem.current == null)
            new GameObject("UI Event System", typeof(EventSystem), typeof(StandaloneInputModule));

        var canvasObject = new GameObject("Main Menu Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);

        var background = new GameObject("Menu Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
        background.transform.SetParent(canvasObject.transform, false);
        var bgRect = background.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;
        var backgroundImage = background.GetComponent<RawImage>();
        Texture2D townBackground = Resources.Load<Texture2D>("EcoQuestTownBackground");
        if (townBackground != null)
        {
            backgroundImage.texture = townBackground;
            backgroundImage.color = Color.white;
        }
        else
        {
            backgroundImage.color = new Color(0.035f, 0.12f, 0.10f, 1f);
        }

        var shade = new GameObject("Background Shade", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        shade.transform.SetParent(canvasObject.transform, false);
        var shadeRect = shade.GetComponent<RectTransform>();
        shadeRect.anchorMin = Vector2.zero;
        shadeRect.anchorMax = Vector2.one;
        shadeRect.offsetMin = Vector2.zero;
        shadeRect.offsetMax = Vector2.zero;
        var shadeImage = shade.GetComponent<Image>();
        shadeImage.color = new Color(0f, 0f, 0f, 0.38f);
        shadeImage.raycastTarget = false;

        var introPanel = CreatePanel(canvasObject.transform, "Intro Panel");
        var levelSelectPanel = CreatePanel(canvasObject.transform, "Level Select Panel");

        var introTitle = MakeText(introPanel.transform, "Intro Title", "ECOQUEST", new Vector2(0.5f, 0.72f), Vector2.zero, new Vector2(900, 100), 68);
        introTitle.color = new Color(0.55f, 0.92f, 0.48f);
        var introSubtitle = MakeText(introPanel.transform, "Intro Subtitle", "A cleaner town starts with you", new Vector2(0.5f, 0.57f), Vector2.zero, new Vector2(900, 60), 30);
        introSubtitle.color = new Color(0.90f, 0.95f, 0.90f);
        CreateButton(introPanel.transform, "START GAME", new Vector2(0, -20), () =>
        {
            introPanel.SetActive(false);
            levelSelectPanel.SetActive(true);
        });

        var title = MakeText(levelSelectPanel.transform, "EcoQuest Title", "ECOQUEST", new Vector2(0.5f, 0.75f), new Vector2(0, 0), new Vector2(900, 90), 64);
        title.color = new Color(0.55f, 0.92f, 0.48f);
        var subtitle = MakeText(levelSelectPanel.transform, "Menu Subtitle", "Choose a level", new Vector2(0.5f, 0.62f), Vector2.zero, new Vector2(700, 52), 28);
        subtitle.color = new Color(0.90f, 0.95f, 0.90f);

        CreateButton(levelSelectPanel.transform, "Level 1  |  Polluted Town", new Vector2(0, 70), () => LoadLevel(levelOneScene));
        bool levelTwoUnlocked = PlayerPrefs.GetInt(LevelTwoUnlockedKey, 0) == 1;
        var levelTwoButton = CreateButton(levelSelectPanel.transform, "Level 2  |  Recycling Town", new Vector2(0, -20), () => LoadLevel(levelTwoScene));
        levelTwoButton.interactable = levelTwoUnlocked;
        var controls = MakeText(levelSelectPanel.transform, "Controls", "WASD Move  •  Shift Sprint  •  Space Jump  •  Mouse Look  •  Walk near waste to collect  •  E Sort", new Vector2(0.5f, 0.20f), Vector2.zero, new Vector2(1100, 48), 20);
        controls.color = new Color(0.78f, 0.86f, 0.80f);

        levelSelectPanel.SetActive(false);
    }

    static GameObject CreatePanel(Transform parent, string name)
    {
        var panel = new GameObject(name, typeof(RectTransform));
        panel.transform.SetParent(parent, false);
        var rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return panel;
    }

    void LoadLevel(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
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
        text.alignment = TextAnchor.MiddleCenter;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        var outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0, 0, 0, 0.8f);
        outline.effectDistance = new Vector2(2, -2);
        return text;
    }

    static Button CreateButton(Transform parent, string label, Vector2 position, UnityAction action)
    {
        var go = new GameObject(label + " Button", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(420, 68);
        var image = go.GetComponent<Image>();
        image.color = new Color(0.16f, 0.48f, 0.30f, 1f);
        var button = go.GetComponent<Button>();
        button.targetGraphic = image;
        UIButtonClickSound.AddTo(button);
        button.onClick.AddListener(action);
        var labelText = MakeText(go.transform, "Button Label", label, new Vector2(0.5f, 0.5f), Vector2.zero, rect.sizeDelta, 25);
        return button;
    }
}
