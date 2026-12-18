using UnityEngine;

public class LitterPickup : MonoBehaviour
{
    public string displayName = "garbage";
    [Min(1f)] public float visualScaleMultiplier = 1.7f;

    void Start()
    {
        transform.localScale *= visualScaleMultiplier;
    }
}
