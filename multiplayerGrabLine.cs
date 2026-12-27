using UnityEngine;

public class multiplayerGrabLine : MonoBehaviour
{
      public LineRenderer line;
    public Transform GunPoint;
    public float jitterAmount = 0.3f;
    public float curveHeight = 1.2f;    // Lowered for "less curvy" look
    public float updateFrequency = 0.05f; // Seconds between "flickers" (0.1 is slower)
    string playerType;
    public Transform GrabbedObject;
    public multiplayerMovementScript player;
    int segments = 15; // Fewer segments often looks "sharper" for lightning
    
    private float timer;
    private Vector3[] jitterOffsets;

    void Start()
    {
        line.positionCount = 0;
        jitterOffsets = new Vector3[segments];
        playerType = PlayerPrefs.GetString("type");
        if (playerType == "host")
        {
            line = GameObject.Find("GrabLine (1)").GetComponent<LineRenderer>();
        }
        else
        {
            line = GameObject.Find("GrabLine (2)").GetComponent<LineRenderer>();
        }
    }

    void Update()
    {
        if (player.grabbedrb != null)
        {
            GrabbedObject = player.grabbedobject;
            
            // Only randomize the jitter at a specific frequency
            timer += Time.deltaTime;
            if (timer >= updateFrequency)
            {
                GenerateNewJitter();
                timer = 0;
            }

            DrawLightning();
        }
        else
        {
            line.positionCount = 0;
        }
    }

    void GenerateNewJitter()
    {
        for (int i = 0; i < segments; i++)
        {
            if (i == 0 || i == segments - 1) 
                jitterOffsets[i] = Vector3.zero;
            else
                jitterOffsets[i] = Random.insideUnitSphere * jitterAmount;
        }
    }

    void DrawLightning()
    {
        line.positionCount = segments;
        
        // Use a dynamic Midpoint that isn't always perfectly "Up"
        Vector3 direction = (GrabbedObject.position - GunPoint.position).normalized;
        Vector3 sideStep = Vector3.Cross(direction, Vector3.up).normalized;
        
        // Control Point: Mixes a bit of "Up" and a bit of "Side" for a natural arc
        Vector3 midP = (GunPoint.position + GrabbedObject.position) / 2f;
        Vector3 controlPoint = midP + (Vector3.up * curveHeight) + (sideStep * (curveHeight * 0.5f));

        for (int i = 0; i < segments; i++)
        {
            float t = i / (float)(segments - 1);

            // Bezier Base
            Vector3 basePosition = Mathf.Pow(1 - t, 2) * GunPoint.position + 
                                   2 * (1 - t) * t * controlPoint + 
                                   Mathf.Pow(t, 2) * GrabbedObject.position;

            // Apply the stored jitter (the "Slower" part)
            line.SetPosition(i, basePosition + jitterOffsets[i]);
        }
    }
}
