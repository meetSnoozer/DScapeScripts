using UnityEngine;
using Photon.Pun;
using System.Collections;
using System.Collections.Generic;

public class QueueMaster : MonoBehaviourPunCallbacks
{
    [SerializeField] private float spawnInterval = 2f; 
    [SerializeField] private float visibleDuration = 5f;
    [SerializeField] private float hiddenDuration = 3f;
    
    private List<queuePlatform> platforms = new List<queuePlatform>();
    
    void Start()
    {
        foreach (Transform child in transform)
        {
            queuePlatform script = child.GetComponent<queuePlatform>();
            if (script != null) platforms.Add(script);
        }

        if (PhotonNetwork.IsMasterClient)
        {
            StartCoroutine(GlobalQueueRoutine());
        }
    }

    IEnumerator GlobalQueueRoutine()
    {       for (int i = 0; i < platforms.Count; i++)
            {
                /*
                if (platforms[i] != null && platforms[i].photonView != null)
                {
                    // Start the cycle for one platform
                    StartCoroutine(SinglePlatformCycle(platforms[i]));
                }
                */
                platforms[i].photonView.RPC("SetPlatformState", RpcTarget.All, false);
                yield return new WaitForSeconds(spawnInterval);
            }
            
            // Wait before starting the whole sequence over if needed
            yield return new WaitForSeconds(1f); 
        // Infinite loop is fine here because it's managed in ONE place
    }

    /*
    IEnumerator SinglePlatformCycle(queuePlatform platform)
    {
        // Show
        platform.photonView.RPC("SetPlatformState", RpcTarget.All, true);
        yield return new WaitForSeconds(visibleDuration);
        
        // Hide
        if (platform != null)
            platform.photonView.RPC("SetPlatformState", RpcTarget.All, false);
        yield return new WaitForSeconds(hiddenDuration);
    }
    */
}