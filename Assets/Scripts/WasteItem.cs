using UnityEngine;

public enum WasteCategory
{
    Plastic,
    Paper,
    Metal
}

public class WasteItem : MonoBehaviour
{
    public string displayName = "Waste";
    public WasteCategory category;
    [Min(1f)] public float visualScaleMultiplier = 1.7f;

    void Start()
    {
        transform.localScale *= visualScaleMultiplier;
    }
}
