using UnityEngine;

public class multiplayerSpawnLaser : MonoBehaviour
{
    public GameObject laser;
    
    private float spawnTimer = 0f;
    private float spawnInterval = 5f; // Time in seconds between spawns

    void Start()
    {
        string dif = PlayerPrefs.GetString("dif","");
        
        switch (dif)
        {
            case "Easy":
                spawnInterval = 7f;
                break;
            case "Normal":
                spawnInterval = 5f;
                break;
            case "Hard":
                spawnInterval = 4f;
                break;
            case "Impossible":
                spawnInterval = 2f;
                break;
            default:
                Debug.Log("Can't find dif value");
                break;
        }
    }

    void Update()
    {
        // Add the time passed since the last frame to our timer
        spawnTimer += Time.deltaTime;

        // Check if 3 seconds have passed
        if (spawnTimer >= spawnInterval)
        {
            SpawnLaser();
            
            // Reset the timer for the next spawn
            spawnTimer = 0f;
        }
    }

    void SpawnLaser()
    {
        // Make sure the laser prefab is assigned in the Inspector
        if (laser != null)
        {
            // Instantiates the laser at this object's position and rotation
            Instantiate(laser, transform.position, transform.rotation);
        }
        else
        {
            Debug.LogWarning("Laser prefab is not assigned!");
        }
    }
}