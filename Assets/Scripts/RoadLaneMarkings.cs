using UnityEngine;

/// <summary>Creates visible dashed center markings on the long axis of a road.</summary>
public class RoadLaneMarkings : MonoBehaviour
{
    public float dashLength = 2.4f;
    public float gapLength = 2.8f;
    public float lineWidth = 0.14f;
    public float surfaceOffset = 0.012f;

    void Start()
    {
        Vector3 roadScale = transform.lossyScale;
        var roadCollider = GetComponent<BoxCollider>();
        float roadLengthLocal = roadCollider != null ? roadCollider.size.z : 1f;
        float roadTopLocal = roadCollider != null
            ? roadCollider.center.y + roadCollider.size.y * 0.5f
            : 0.5f;
        if (roadLengthLocal <= 0f || roadScale.x == 0f || roadScale.y == 0f || roadScale.z == 0f)
            return;

        Shader lineShader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
        if (lineShader == null)
            return;
        var lineMaterial = new Material(lineShader);
        lineMaterial.color = Color.white;

        float localDashLength = dashLength / Mathf.Abs(roadScale.z);
        float localHalfLength = roadLengthLocal * 0.5f;
        float localWidth = lineWidth / Mathf.Abs(roadScale.x);
        float localHeight = 0.012f / Mathf.Abs(roadScale.y);
        float localCenterY = roadTopLocal + (surfaceOffset + 0.006f) / Mathf.Abs(roadScale.y);
        float roadLengthWorld = roadLengthLocal * Mathf.Abs(roadScale.z);
        int dashCount = Mathf.Max(1, Mathf.FloorToInt((roadLengthWorld - dashLength) / (dashLength + gapLength)) + 1);
        float localStep = dashCount > 1
            ? (roadLengthLocal - localDashLength) / (dashCount - 1)
            : 0f;

        for (int i = 0; i < dashCount; i++)
        {
            float z = -localHalfLength + localDashLength * 0.5f + localStep * i;
            GameObject dash = GameObject.CreatePrimitive(PrimitiveType.Cube);
            dash.name = "Road Center Line Dash";
            dash.transform.SetParent(transform, false);
            dash.transform.localPosition = new Vector3(roadCollider != null ? roadCollider.center.x : 0f, localCenterY, z);
            dash.transform.localRotation = Quaternion.identity;
            dash.transform.localScale = new Vector3(localWidth, localHeight, localDashLength);

            var collider = dash.GetComponent<Collider>();
            if (collider != null)
                Destroy(collider);

            var renderer = dash.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = lineMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }
    }
}
