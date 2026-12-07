using UnityEngine;

public class Line : MonoBehaviour
{
    public LineRenderer lineRenderer;

    public float offsetSpeed = 0.1f;

    private void Update()
    {
        if (lineRenderer != null)
        {
            // Get the offset of the texture
            var offset = lineRenderer.material.mainTextureOffset;
            // Update the offset based on time and offsetSpeed
            offset.x -= Time.deltaTime * offsetSpeed;
            lineRenderer.material.mainTextureOffset = offset;
        }
    }
}
