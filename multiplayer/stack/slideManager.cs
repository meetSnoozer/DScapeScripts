using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using Photon.Pun;
public class slideManager : MonoBehaviour
{
    [Header("References")]
    [Tooltip("The prefab or GameObject to instantiate.")]
    [SerializeField] private GameObject slideObj;
    [Tooltip("Reference to the button object that should stay at the end.")]
    [SerializeField] private GameObject buttonObj;
    public Transform playerPos;
    [Header("Movement & Cooldown Settings")]
    [Tooltip("How fast the button glides to its new position.")]
    [SerializeField] private float smoothSpeed = 20f;
    [Tooltip("Cooldown time in seconds before push or pop can be called again.")]
    [SerializeField] private float pushCooldown = .3f;

    // Keep track of instantiated slides so we can pop them later
    private readonly Stack<GameObject> spawnedSlides = new Stack<GameObject>();
    private float initialHeight;
    private Coroutine moveCoroutine;
    private float nextPushTime = 0f;
    private Collider buttonCollider;
    public Transform resetSpot;
    public slidePush spush;
    public slidePop spop;

    void Start()
    {
        if (buttonObj != null)
        {
            initialHeight = buttonObj.transform.position.y;
            buttonCollider = buttonObj.transform.GetChild(0).GetChild(0).GetComponent<Collider>();
        }
    }

    public void pushSlide()
    {
        if (Time.time < nextPushTime)
        {
            Debug.Log("Cooldown active! Please wait.");
            return;
        }

        if (slideObj == null)
        {
            Debug.LogWarning("Slide Object reference is missing!");
            return;
        }

        nextPushTime = Time.time + pushCooldown;

        // 1. Instantiate the slide as a child of this GameObject
        GameObject newSlide = Instantiate(slideObj, transform);

        // 2. Position it right before the button object
        if (buttonObj != null)
        {
            int buttonIndex = buttonObj.transform.GetSiblingIndex();
            newSlide.transform.SetSiblingIndex(buttonIndex);
        }
        else
        {
            newSlide.transform.SetAsLastSibling();
        }

        // 3. Keep track of it in our stack
        spawnedSlides.Push(newSlide);

        // 4. Calculate target position and smoothly move the button
        UpdateSlideButtonPosition(1f);
    }

    public void popSlide()
    {
        // Guard: Check if the 1-second cooldown has passed for popping as well
        if (Time.time < nextPushTime)
        {
            Debug.Log("Cooldown active! Please wait.");
            return;
        }

        if (spawnedSlides.Count > 0)
        {
            nextPushTime = Time.time + pushCooldown;

            GameObject slideToRemove = spawnedSlides.Pop();
            if (slideToRemove != null)
            {
                Destroy(slideToRemove);
            }

            UpdateSlideButtonPosition(-1);
        }
        else
        {
            Debug.Log("No slides to pop!");
        }
    }

    /*
    private void UpdateSlideButtonPosition(float multi)
    {
        if (buttonObj == null) return;

        // Calculate target position using your exact formula
        Vector3 targetPos = buttonObj.transform.position;
        targetPos.y = initialHeight + (2.5f * transform.childCount);
        buttonObj.transform.position = targetPos;
        Vector3 p1Pos = playerPos.position;
        CharacterController cc = playerPos.GetComponent<CharacterController>();
        cc.enabled = false;
        p1Pos.y+=2.5f*multi;
        playerPos.position = p1Pos;
        cc.enabled = true;
        //moveCoroutine = StartCoroutine(SmoothMoveButton(targetPos));
    }
    
    */
    private void UpdateSlideButtonPosition(float multi)
{
    if (buttonObj == null || playerPos == null) return;

    // 1. Move the button
    Vector3 targetPos = buttonObj.transform.position;
    targetPos.y = initialHeight + (2.5f * transform.childCount);
    buttonObj.transform.position = targetPos;

    // 2. Get the PhotonView attached to the player entering the trigger
    PhotonView targetPV = playerPos.GetComponent<PhotonView>();

    if (targetPV != null)
    {
        // Option A: If this code runs on the player who owns the avatar
        if (targetPV.IsMine)
        {
            ApplyPlayerOffset(multi);
        }
        // Option B: If the trigger is detected by the host/room, tell the owner to offset themselves
        else
        {
            targetPV.RPC(nameof(RPC_ApplyPlayerOffset), targetPV.Owner, multi);
        }
    }
}

private void ApplyPlayerOffset(float multi)
{
    CharacterController cc = playerPos.GetComponent<CharacterController>();
    if (cc != null) cc.enabled = false;

    Vector3 p1Pos = playerPos.position;
    p1Pos.y += 2.5f * multi;
    playerPos.position = p1Pos;

    if (cc != null) cc.enabled = true;
}

[PunRPC]
private void RPC_ApplyPlayerOffset(float multi)
{
    ApplyPlayerOffset(multi);
}
    private IEnumerator SmoothMoveButton(Vector3 targetPos)
    {
        // Temporarily turn off the collider so it doesn't fight the player standing on it
        if (buttonCollider != null)
        {
            buttonCollider.enabled = false;
        }

        while (Vector3.Distance(buttonObj.transform.position, targetPos) > 0.001f)
        {
            buttonObj.transform.position = Vector3.Lerp(buttonObj.transform.position, targetPos, Time.deltaTime * smoothSpeed);
            yield return null;
        }

        // Snap cleanly at the end
        buttonObj.transform.position = targetPos;

        // Re-enable the collider once the movement is finished
        if (buttonCollider != null)
        {
            buttonCollider.enabled = true;
        }
    }
    public void resetSlides()
    {
        //UpdateSlideButtonPosition(0);
        Vector3 targetPos = buttonObj.transform.position;
        targetPos.y = initialHeight;
        buttonObj.transform.position = targetPos;
        //Vector3 p1Pos = playerPos.position;
        
        CharacterController cc = playerPos.GetComponent<CharacterController>();
        cc.enabled = false;
        //p1Pos.y+=1.5f*multi;
        //playerPos.SetParent(resetSpot);
        playerPos.position = new Vector3(resetSpot.position.x,2f,resetSpot.position.z);
        multiplayerMovementScript playerSc = playerPos.GetComponent<multiplayerMovementScript>();
        playerSc.gravityMultiplier = 1f;
        //playerPos.localPosition = new
        playerPos.SetParent(null);

        cc.enabled = true;
        spush.isActive=false;
        spop.isActive = false;
        
    }
}