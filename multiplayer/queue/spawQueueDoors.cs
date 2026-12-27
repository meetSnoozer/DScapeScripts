using UnityEngine;
using Photon.Pun;
using System.Collections.Generic;

public class spawQueueDoors : MonoBehaviourPun
{
    float cd = 7f,difcd=0f;
    public GameObject doorFab; // Standard local prefab, no PhotonView required
    void Start(){
        string dif = PlayerPrefs.GetString("dif","");
        
        switch (dif)
        {
            case "Easy":
                cd = 12f;
                difcd = 12f;
                break;
            case "Normal":
                cd = 10f;
                difcd = 10f;
                break;
            case "Hard":
                cd = 7f;
                difcd = 7f;
                break;
            case "Impossible":
                cd = 5f;
                difcd = 5f;
                break;
            default:
                Debug.Log("Can't find dif value");
                break;
        }
        Debug.Log(dif);
    }
    void FixedUpdate()
    {
        // Only the Master Client manages the timing and triggers the spawn
        if (!PhotonNetwork.IsMasterClient) return;

        if (cd <= 0f)
        {
            // 1. Generate the 3 unique random numbers on the Host/Master Client
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
            for (int i = 0; i < numbers.Count; i++)
            {
                int temp = numbers[i];
                int randomIndex = Random.Range(i, numbers.Count);
                numbers[i] = numbers[randomIndex];
                numbers[randomIndex] = temp;
            }

            int num1 = numbers[0];
            int num2 = numbers[1];
            int num3 = numbers[2];

            // 2. Broadcast the instruction and the exact numbers to all players (including self)
            photonView.RPC("RPC_SpawnAndSetupDoors", RpcTarget.All, num1, num2, num3);
            
            cd = difcd;
        }
        cd -= Time.deltaTime;
    }

    [PunRPC]
    void RPC_SpawnAndSetupDoors(int num1, int num2, int num3)
    {
        // 3. Every device locally spawns the prefab offline
        GameObject spawnedDoors = Instantiate(doorFab, transform.position, Quaternion.identity);

        // 4. Pass the synchronized numbers straight to the door script
        queueDoors doorScript = spawnedDoors.GetComponent<queueDoors>();
        if (doorScript != null)
        {
            doorScript.SetupWithNumbers(num1, num2, num3);
        }
    }
}