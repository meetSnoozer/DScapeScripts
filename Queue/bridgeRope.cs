using UnityEngine;

public class bridgeRope : MonoBehaviour
{public LineRenderer line;
    public Transform t1,t2;
    public float curveHeight = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        line.positionCount = 15;
        DrawRope();
    }

     void DrawRope()
    {
        // Use a dynamic Midpoint that isn't always perfectly "Up"
        Vector3 direction = (t1.position - t2.position).normalized;
        // Control Point: Mixes a bit of "Up" and a bit of "Side" for a natural arc
        Vector3 midP = (t1.position + t2.position) / 2f;
        Vector3 controlPoint = midP - (Vector3.up * curveHeight);

        for (int i = 0; i < 15; i++)
        {
            float t = i / (float)(15 - 1);

            // Bezier Base
            Vector3 basePosition = Mathf.Pow(1 - t, 2) * t1.position + 
                                   2 * (1 - t) * t * controlPoint + 
                                   Mathf.Pow(t, 2) * t2.position;

            // Apply the stored jitter (the "Slower" part)
            line.SetPosition(i, basePosition);
        }
    }
}
