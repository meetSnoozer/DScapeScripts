using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;

public class multiplayerTutorialTrigger : MonoBehaviour
{
    multiplayerManager mng;
    PhotonView pv;

    void Start()
    {
        GameObject mngObj = GameObject.Find("GameStateManager");
        if (mngObj != null)
        {
            mng = mngObj.GetComponent<multiplayerManager>();
        }
        
        pv = GetComponent<PhotonView>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Check if the player that entered the trigger is the local player
            PhotonView playerPV = other.GetComponent<PhotonView>();
            if (playerPV != null && playerPV.IsMine)
            {
                // Destroy the trigger across the network so other players don't hit it twice
                if (pv != null)
                {
                    PhotonNetwork.Destroy(this.gameObject);
                }
                else
                {
                    Destroy(this.gameObject);
                }

                string activeSceneName = SceneManager.GetActiveScene().name;
                if (activeSceneName == "multi")
                {
                    mng.showMechanic(4);
                    Debug.Log("tutorial in...");
                }
                else if(activeSceneName == "multiplayerTree"){
                    if(transform.name=="t2"){
                        mng.showMechanic(1);
                    }
                    if(transform.name=="t3"){
                        mng.showMechanic(2);
                    }
                }
                else if(activeSceneName=="multiplayerStack"){
                    mng.showMechanic(1);
                }   
                else
                {
                    mng.showMechanic(1);
                }
            }
        }
    }
}