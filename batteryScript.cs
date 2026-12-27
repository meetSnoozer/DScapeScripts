using UnityEngine;

public class batteryScript : MonoBehaviour
{
    int num = 4; // Represents the active index (0 to 4 for 5 children)
    float timer = 1f;

    void Start()
    {
        
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            BatteryBar();
            timer = 1f;
        }
    }

    void BatteryBar()
    {
        // Pick -1 (decrease) or 1 (increase) directly using Random.Range
        int change = UnityEngine.Random.Range(0, 2) == 0 ? -1 : 1;

        // Apply change safely within the 0 to 4 bounds
        num += change;
        num = Mathf.Clamp(num, 0, 4); // Ensures num never goes below 0 or above 4

        // Update UI children visibility based on current 'num' level
        // (Assuming child 0 is empty/depleted up to child 4 being full)
        for (int i = 0; i < transform.childCount; i++)
        {
            // If index is less than or equal to num, turn it on; otherwise turn it off
            transform.GetChild(i).gameObject.SetActive(i <= num);
        }
    }
}