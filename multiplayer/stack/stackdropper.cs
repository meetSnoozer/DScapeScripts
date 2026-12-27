using UnityEngine;
using System.Collections;

public class stackdropper : MonoBehaviour
{
    public GameObject b1, b2, b3, b4, b5;
    public float range = 30f;
    float dropTimer;
    private GameObject[] dropObjects;

    void Start()
    {   
        dropObjects = new GameObject[] { b1, b2, b3, b4, b5 };
        // Store the objects in an array for easy random indexing
        string dif = PlayerPrefs.GetString("dif","");
        
        switch (dif)
        {
            case "Easy":
                dropTimer = .7f;
                break;
            case "Normal":
                dropTimer = .5f;
                break;
            case "Hard":
                dropTimer = .3f;
                break;
            case "Impossible":
                dropTimer = .15f;
                break;
            default:
                Debug.Log("Can't find dif value");
                break;
        }
        Debug.Log(dif);
        // Start the repeating drop routine
        StartCoroutine(DropRoutine());
    }

    IEnumerator DropRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(dropTimer);
            DropRandomObject();
        }
    }

    void DropRandomObject()
    {
        // 1. Pick a random object index (0 to 4)
        int randomIndex = Random.Range(0, dropObjects.Length);
        GameObject selectedPrefab = dropObjects[randomIndex];

        if (selectedPrefab != null)
        {
            // 2. Generate a random Z position within the range (-140 to 140)
            float randomZ = Random.Range(-range, range);

            // 3. Set spawn position (keeping current X and Y, randomizing Z)
            Vector3 spawnPosition = new Vector3(transform.position.x, transform.position.y, transform.position.z+randomZ);

            // 4. Instantiate (drop) the object at the calculated position
            Instantiate(selectedPrefab, spawnPosition, Quaternion.identity);
        }
    }
}
