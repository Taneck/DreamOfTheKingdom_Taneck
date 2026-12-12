using UnityEngine;

public class DragArrow : MonoBehaviour
{
    private LineRenderer lineRenderer;
    public int pointsCount;
    public float arcModifier;
    private Vector3 mousePos;
    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    private void Update()
    {
        mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10.0f));

        SetArrowPosition();
    }

    public void SetArrowPosition()
    {
        Vector3 cardPosition = transform.position; // Card Position
        Vector3 direction = mousePos - cardPosition; // Direction from card to mouse
        Vector3 normalizedDirection = direction.normalized; // Normalized direction

        // Calculate the vector perpendicular to the direction from card to mouse
        Vector3 perpendicular = new(-normalizedDirection.y, normalizedDirection.x, normalizedDirection.z);

        // Set the offset for the control point
        Vector3 offset = perpendicular * arcModifier; // You can adjust this value to change the shape of the curve

        Vector3 controlPoint = (cardPosition + mousePos) / 2 + offset; // Control point


        lineRenderer.positionCount = pointsCount; // Set the number of points for the LineRenderer

        for (int i = 0; i < pointsCount; i++)
        {
            float t = i / (float)(pointsCount - 1);
            Vector3 point = CalculateQuadraticBezierPoint(t, cardPosition, controlPoint, mousePos);
            lineRenderer.SetPosition(i, point);
        }
    }

    // Calculate the point on a quadratic Bezier curve
    Vector3 CalculateQuadraticBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2)
    {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;

        Vector3 p = uu * p0; // First term
        p += 2 * u * t * p1; // Second term
        p += tt * p2; // Third term

        return p;
    }

}