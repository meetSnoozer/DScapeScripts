
using UnityEngine;

public class outputWave : MonoBehaviour
{
    public LineRenderer line;
    public Transform GunPoint;
    public Transform GrabbedObject;

    [Header("Wave Settings")]
    public int segments = 100;          // Increased for a smoother, less blocky curve
    public float curveHeight = 2f;    // Arcs the entire beam towards a control point
    
    [Header("Waving Animation")]
    public float waveAmplitude = 1f;  // How tall/wide the individual waves are
    public float waveFrequency = 1f;    // How many wave crests fit along the beam
    public float waveSpeed = 5f;        // How fast the waves travel down the beam
    public float tempWave=1f;
    void Start()
    {
        // No longer need jitter arrays or timers!
        line.positionCount = segments;
    }

    void Update()
    {
        // Safety check to prevent errors if targets are missing
        if (GunPoint == null || GrabbedObject == null)
        {
            line.positionCount = 0;
            return;
        }
        if (waveFrequency * 3 > 100f)
        {
            segments = (int)waveFrequency*3;
        }
        else
        {
            segments=100;
        }
        if (segments > 4000)
        {
            segments=4000;
        }
        DrawSmoothWave();
    }

    void DrawSmoothWave()
    {
        line.positionCount = segments;

        // 1. Establish the orientation of the beam
        Vector3 startPos = GunPoint.position;
        Vector3 endPos = GrabbedObject.position;
        Vector3 direction = (endPos - startPos).normalized;
        
        // Calculate a "perpendicular" vector so the waves move sideways/up relative to the beam
        Vector3 waveDirection = Vector3.Cross(direction, Vector3.up).normalized;
        if (waveDirection == Vector3.zero) // Fallback if aiming straight up
        {
            waveDirection = Vector3.forward;
        }

        // 2. Control Point for the overarching Bezier Arc
        Vector3 midP = (startPos + endPos) / 2f;
        Vector3 controlPoint = midP + (Vector3.up * curveHeight);

        // 3. Calculate positions for each segment
        for (int i = 0; i < segments; i++)
        {
            float t = i / (float)(segments - 1);

            // Calculate the core Bezier curve path
            Vector3 basePosition = Mathf.Pow(1 - t, 2) * startPos + 
                                   2 * (1 - t) * t * controlPoint + 
                                   Mathf.Pow(t, 2) * endPos;

            // Calculate the Sine Wave offset
            // We use (t * waveFrequency) to spread waves across the distance
            // We use (Time.time * waveSpeed) to make the waves move over time
            float waveValue = Mathf.Sin((t * waveFrequency * Mathf.PI * 2) - (Time.time * waveSpeed));
            
            // Fade out the wave amplitude at the exact start and end points so it stays attached to the guns
            float Klamper = Mathf.Sin(t * Mathf.PI); // 0 at t=0, 1 at t=0.5, 0 at t=1
            Vector3 waveOffset = waveDirection * waveValue * waveAmplitude * Klamper;

            // Combine the base curve and the wave offset
            line.SetPosition(i, basePosition + waveOffset);
        }
    }
}
