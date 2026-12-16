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
}
