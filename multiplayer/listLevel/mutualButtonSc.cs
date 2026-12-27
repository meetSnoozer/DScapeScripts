using UnityEngine;
using Photon.Pun;
using System.Collections;

public class mutualButtonSc : MonoBehaviourPun
{
    [Header("Door References")]
    public Transform d1;
    public Transform d2;
    
    [Header("Animation Settings")]
    public float animationDuration = 3.5f;
    
    [Header("References")]
    public mutualDoorHandler parentCounter; 
    public MeshRenderer buttonMeshRenderer; 
    public GameObject grnBtn;
    private bool isOpening = false;
    private bool isPressed = false;

    void Start()
    {
        if (buttonMeshRenderer == null)
        {
            buttonMeshRenderer = GetComponent<MeshRenderer>();
        }
    }

    public void buttonPress()
    {
        if (!isPressed && !isOpening)
        {
            isPressed = true;
            
            // 1. Hide the mesh across all network clients
            photonView.RPC("RPC_ToggleMesh", RpcTarget.AllBuffered, false);

            // 2. Tell the handler to add to the counter (Use RPC so anyone can trigger it)
            if (parentCounter != null)
            {
                parentCounter.RequestAddCounter();
            }
        }
    }

    public void opend1()
    {
        if (!isOpening)
        {
            photonView.RPC("RPC_OpenDoors", RpcTarget.All);
        }
    }

    [PunRPC]
    void RPC_ToggleMesh(bool isVisible)
    {
        if (buttonMeshRenderer != null)
        {
            buttonMeshRenderer.enabled = isVisible;
            if(grnBtn != null) grnBtn.SetActive(true);
        }
    }

    [PunRPC]
    void RPC_OpenDoors()
    {
        if (!isOpening)
        {
            StartCoroutine(OpenDoorsRoutine());
        }
    }

    private IEnumerator OpenDoorsRoutine()
    {
        isOpening = true;
        float currentTimer = animationDuration;

        while (currentTimer > 0f)
        {
            float deltaTime = Time.deltaTime;
            currentTimer -= deltaTime;

            if (d1 != null)
            {
                Vector3 scale1 = d1.localScale;
                Vector3 pos1 = d1.position;
                scale1.x -= deltaTime * 4f;
                pos1.x -= deltaTime * 2f;
                d1.position = pos1;
                d1.localScale = scale1;
            }

            if (d2 != null)
            {
                Vector3 scale2 = d2.localScale;
                Vector3 pos2 = d2.position;
                scale2.x -= deltaTime * 4f;
                pos2.x += deltaTime * 2f;
                d2.position = pos2;
                d2.localScale = scale2;
            }

            yield return null; 
        }
    }
}