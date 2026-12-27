using UnityEngine;

public class multiplayerCompCannonBullet : MonoBehaviour
{
    [Tooltip("1: O(1), 2: O(log n), 3: O(n), 4: O(n^2), 5+: O(2^n)")]
    public int val = 3; 

    public float moveSpeed = 150f;

    [Tooltip("Multiplier to make the Big O growth scale faster over time")]
    public float scaleMultiplier = 10f; // <--- Added this variable

    [Tooltip("The primary direction the bullet travels (e.g., Vector3.forward or custom Vector3)")]
    public Vector3 moveDirection = Vector3.forward;

    [Tooltip("The direction the Big O growth curve applies to (e.g., Vector3.up for gravity/height)")]
    public Vector3 growthDirection = Vector3.up;

    private float timeElapsed = 0f;
    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
        moveDirection = moveDirection.normalized;
        growthDirection = growthDirection.normalized;
        if(transform.name.Contains("Blue Sphere")){
            val = 1;
        }
        if(transform.name.Contains("Red Sphere")){
            val = 2;
        }
        if(transform.name.Contains("Green Sphere")){
            val = 3;
        }
        if(transform.name.Contains("Yellow Sphere")){
            val = 4;
        }
        if(transform.name.Contains("Pink Sphere")){
            val = 5;
        }
        if(transform.name.Contains("White Sphere")){
            val = 6;
        }
        
        /*
        switch(transform.name){
            case "Blue Sphere": val = 1; break;
            case "Red Sphere": val = 2; break;
            case "Green Sphere": val = 3; break;
            case "Yellow Sphere": val = 4; break;
            case "White Sphere": val = 6; break;
            case "Pink Sphere": val = 5; break;
        }
        */
        Invoke("poof",10f);
    }

    void FixedUpdate()
    {
        timeElapsed += Time.fixedDeltaTime;

        // Apply scaleMultiplier to speed up how fast 'time' affects the growth curve
        float scaledTime = timeElapsed * scaleMultiplier;

        // Calculate the growth factor based on Big O notation using scaled time
        float growthFactor = CalculateBigOFactor(scaledTime, val);

        float forwardDistance = timeElapsed * moveSpeed;
        Vector3 newPosition = startPosition + (moveDirection * forwardDistance) + (growthDirection * growthFactor);

        transform.position = newPosition;
    }

    float CalculateBigOFactor(float t, int complexityType)
    {
        switch (complexityType)
        {
            case 1:
                return 1f;
            case 2:
                return Mathf.Pow(t, 0.65f) * 3f;
            case 3:
                return t;
            case 4:
                return t * t;
            case 5:
                float clampedT = Mathf.Clamp(t, 0f, 10f);
                return Mathf.Pow(2f, clampedT) - 1f;
            case 6:
                float clampedT2 = Mathf.Clamp(t, 1f, 10f);
                float E = 2.7182818f;
                float factorialVal = Mathf.Sqrt(2f * Mathf.PI * clampedT2) * Mathf.Pow(clampedT2 / E, clampedT2);
                return factorialVal;    
                //return clampedT2;
            default:
                return t;
        }
    }
    void poof(){
        Destroy(this.gameObject);
    }
}