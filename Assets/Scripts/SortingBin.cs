using UnityEngine;
using UnityEngine.UI;

public class SortingBin : MonoBehaviour
{
    public WasteCategory category;
    public string displayName = "Recycling Bin";

    void Start()
    {
        CreateCategoryLabel();
    }

    void CreateCategoryLabel()
    {
        // Replace the tiny TextMesh already attached to the front of each bin.
        foreach (TextMesh oldLabel in GetComponentsInChildren<TextMesh>(true))
            oldLabel.gameObject.SetActive(false);

        var canvasObject = new GameObject("Bin Front Category Label", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        canvasObject.transform.SetParent(transform, false);
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 5;

        var canvasRect = canvasObject.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(600f, 220f);
        // The canvas faces the bin's -Z front. A negative X scale cancels the
        // horizontal flip caused by the 180-degree front-facing rotation.
        canvasRect.localScale = new Vector3(-0.0015f, 0.0015f, 0.0015f);
        canvasRect.localPosition = new Vector3(0f, 1f, -0.635f);
        canvasRect.localRotation = Quaternion.Euler(0f, 180f, 0f);

        var background = new GameObject("Label Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        background.transform.SetParent(canvasObject.transform, false);
        var backgroundRect = background.GetComponent<RectTransform>();
        backgroundRect.anchorMin = Vector2.zero;
        backgroundRect.anchorMax = Vector2.one;
        backgroundRect.offsetMin = Vector2.zero;
        backgroundRect.offsetMax = Vector2.zero;
        background.GetComponent<Image>().color = CategoryColor();

        var label = new GameObject("Category Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        label.transform.SetParent(background.transform, false);
        var labelRect = label.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(8f, 4f);
        labelRect.offsetMax = new Vector2(-8f, -4f);

        var text = label.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = category.ToString().ToUpperInvariant();
        text.fontSize = 90;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        var outline = label.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(3f, -3f);
    }

    Color CategoryColor()
    {
        switch (category)
        {
            case WasteCategory.Plastic: return new Color(0.08f, 0.48f, 0.25f, 0.96f);
            case WasteCategory.Paper: return new Color(0.12f, 0.34f, 0.72f, 0.96f);
            case WasteCategory.Metal: return new Color(0.68f, 0.36f, 0.08f, 0.96f);
            default: return new Color(0.12f, 0.12f, 0.12f, 0.96f);
        }
    }
}
