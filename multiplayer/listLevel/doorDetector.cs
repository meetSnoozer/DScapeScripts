using UnityEngine;
using System.Collections.Generic;

public class doorDetector : MonoBehaviour
{
    [Header("Settings")]
    public l1Button1 doorSc;
    public string playerTag = "Player"; // Make sure your player prefabs have this tag
    public int requiredPlayers = 2;

    [Header("Target Script to Call")]
    //public MonoBehaviour targetScript; // Drag the script you want to trigger here

    // Tracks player objects currently inside the zone
    private HashSet<GameObject> playersInArea = new HashSet<GameObject>();
    private bool hasTriggered = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            if (playersInArea.Add(other.gameObject))
            {
                CheckPlayerCount();
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            if (playersInArea.Remove(other.gameObject))
            {
                if (playersInArea.Count < requiredPlayers)
                {
                    hasTriggered = false; // Reset if someone leaves
                }
            }
        }
    }

    void CheckPlayerCount()
    {
        if (!hasTriggered && playersInArea.Count >= requiredPlayers)
        {
            hasTriggered = true;
            doorSc.opend1();
        }
    }
}