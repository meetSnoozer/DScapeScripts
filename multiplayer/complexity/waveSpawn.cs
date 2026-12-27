using UnityEngine;
using System.Collections; // Required for Coroutines

public class waveSpawn : MonoBehaviour
{
    public GameObject laserFab;
    public Transform respawnSpot;
    public float spawnInterval = 3f; // Time in seconds between spawns

    void Start()
    {
        string dif = PlayerPrefs.GetString("dif","");
        
        switch (dif)
        {
            case "Easy":
                spawnInterval = 6f;
                break;
            case "Normal":
                spawnInterval = 3f;
                break;
            case "Hard":
                spawnInterval = 1.2f;
                break;
            case "Impossible":
                spawnInterval = .5f;
                break;
            default:
                Debug.Log("Can't find dif value");
                break;
        }
        // Start the background loop when the game begins
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        // Infinite loop to keep spawning over time
        while (true)
        {
            // Check if the prefab is assigned to avoid errors
            if (laserFab != null)
            {
                // Instantiate the prefab at this spawner's position and rotation
                GameObject obj = Instantiate(laserFab, transform.position, transform.rotation);
                multiplayerLaserMove laserSc = obj.GetComponent<multiplayerLaserMove>();
                laserSc.respSpot = respawnSpot;
            }

            // Wait for 3 seconds before running the loop again
            yield return new WaitForSeconds(spawnInterval);
        }
    }
}