using UnityEngine;
using Photon.Pun;
using System.Collections; // Required for Coroutines

public class l1Button1 : MonoBehaviourPun
{
    public Transform d1, d2;
    float offset = 3.5f;
    private bool isOpening = false; // Prevents triggering it multiple times while it's already playing

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void opend1()
    {
        Debug.Log("knock knock");
        // Only trigger if it isn't already opening
        if (!isOpening)
        {
            photonView.RPC("RPC_opend1", RpcTarget.All);
        }
    }

    [PunRPC]
    void RPC_opend1()
    {
        // Start the continuous animation on every client
        if (!isOpening)
        {
            StartCoroutine(OpenDoorsRoutine());
        }
    }

    private IEnumerator OpenDoorsRoutine()
    {
        isOpening = true;

        // Loop while offset is greater than 0
        while (offset > 0)
        {
            // Reduce the offset timer
            offset -= Time.deltaTime;

            // Shrink d1 localScale.x
            if (d1 != null)
            {
                Vector3 scale1 = d1.localScale;
                Vector3 pos = d1.position;
                scale1.x -= Time.deltaTime*4f;
                pos.x-=Time.deltaTime*2f;
                d1.position = pos;
                d1.localScale = scale1;
            }

            // Shrink d2 localScale.x
            if (d2 != null)
            {
                Vector3 scale2 = d2.localScale;
                Vector3 pos2 = d2.position;
                scale2.x -= Time.deltaTime*4f;
                pos2.x+=Time.deltaTime*2f;
                d2.localScale = scale2;
                d2.position = pos2;
            }

            // Wait for the next frame before continuing the loop
            yield return null; 
        }

        // Ensure offset hits absolute zero at the end
        offset = 0;
    }
}