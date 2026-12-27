using UnityEngine;
using Photon.Pun;

public class bridgeScript : MonoBehaviourPun
{
    public int myID; // Assign this in the Inspector for each block (0, 1, 2...)
    private Rigidbody rb;
    private PhotonTransformView ptv;
    bool grabbed = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        ptv = GetComponent<PhotonTransformView>();
        if (transform.childCount > 0)
        {
            string childName = transform.GetChild(0).name;
            if (int.TryParse(childName, out int parsedID))
            {
                myID = parsedID;
                // Debug.Log($"Block {gameObject.name} assigned ID: {myID}");
            }
            else
            {
                Debug.LogError($"Child(0) name '{childName}' is not a number on {gameObject.name}!");
            }
        }
        // STARTUP: Turn network sync off to save bandwidth, but DO NOT freeze
        // physics yet — the block still needs to fall under gravity and land
        // on the floor normally. It only becomes kinematic once it actually
        // settles (via OnCollisionEnter with "floor") or gets merged.
        if (ptv != null) ptv.enabled = false;
    }

    // Call this from your PickUp/Drop script.
    // held = true  -> player just grabbed it: physics-driven (non-kinematic) + synced
    // held = false -> player just released it: STILL physics-driven + synced so it
    //                 can fall naturally. It does NOT freeze here — only Freeze()
    //                 (called on floor contact or merge) makes it kinematic.
    public void SetNetworkSync(bool held)
    {
        grabbed = held;

        if (ptv != null) ptv.enabled = true;   // keep syncing while held AND while falling
        if (rb != null) rb.isKinematic = false; // keep simulating while held AND while falling
    }

    // Actually freezes the block: stops physics simulation and network sync.
    // Called when it lands on the floor (unheld) or gets merged to another block.
    void Freeze()
    {
        grabbed = false;
        if (ptv != null) ptv.enabled = false;
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // RULE: Only the player holding the block runs the logic.
        // This prevents 2 players from triggering the same snap.
        if (!photonView.IsMine) return;

        // Check if the other trigger is part of a block
        if (other.name == "next" || other.name == "last")
        {
            bridgeScript otherScript = other.GetComponentInParent<bridgeScript>();
            if (otherScript != null)
            {
                // VALIDATION: Check the order (e.g., Block 5 looks for Block 4)
                if (this.myID == otherScript.myID + 1)
                {
                    // Snap found! Send one RPC to finalize for everyone.
                    photonView.RPC("RPC_MergeBlocks", RpcTarget.All, otherScript.photonView.ViewID);
                    Debug.Log("snap");
                }
            }
        }
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.transform.tag == "floor" && !grabbed)
        {
            Freeze();
        }
    }

    [PunRPC]
    void RPC_MergeBlocks(int parentViewID)
    {
        PhotonView parentPV = PhotonView.Find(parentViewID);

        if (parentPV != null)
        {
            // 1. Ignore Collisions
            Collider myCol = GetComponent<Collider>();
            Collider parentCol = parentPV.GetComponent<Collider>();
            if (myCol && parentCol) Physics.IgnoreCollision(myCol, parentCol, true);

            // 2. Snap and Parent
            transform.SetParent(parentPV.transform);
            transform.localPosition = new Vector3(0, 0, 1.1f);
            transform.localRotation = Quaternion.identity;

            // 3. KILL THE BANDWIDTH + STOP PHYSICS
            // Once snapped, this block doesn't need to sync or simulate physics
            // anymore. It will move automatically because it's a kinematic
            // child of the parent.
            Freeze();

            // 4. Update Physics
            Rigidbody parentRB = parentPV.GetComponent<Rigidbody>();
            if (parentRB != null) parentRB.mass += 1.0f;
        }
    }
}