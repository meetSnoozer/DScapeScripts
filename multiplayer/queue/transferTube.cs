using UnityEngine;
using Photon.Pun;

public class transferTube : MonoBehaviourPun
{
    public bool pressed = false;
    public Transform otherPos, tube;
    public transferTube otherButton;

    // Cache the original color and renderer
    private Color originalColor;
    private Renderer buttonRenderer;

    void Start()
    {
        // Get the Renderer component attached to this button GameObject
        buttonRenderer = GetComponent<Renderer>();
        
        if (buttonRenderer != null)
        {
            // Store the initial color at Start
            originalColor = buttonRenderer.material.color;
        }
        if (pressed)
        {
            buttonRenderer.material.color = Color.gray;
        }
    }

    public void moveTube()
    {
        // Check if a PhotonView exists and call the RPC across all clients
        if (photonView != null)
        {
            // RpcTarget.AllBuffered ensures everyone (and anyone who joins later) gets the update
            photonView.RPC("ExecuteMoveTube", RpcTarget.AllBuffered);
        }
        else
        {
            // Fallback if not using networking locally
            ExecuteMoveTube();
        }
    }

    [PunRPC]
    void ExecuteMoveTube()
    {
        if (!pressed)
        {
            tube.position = otherPos.position;
            pressed = true;

            // Turn this button gray when pressed
            if (buttonRenderer != null)
            {
                buttonRenderer.material.color = Color.gray;
            }

            if (otherButton != null)
            {
                otherButton.pressed = false;

                // Reset the other button back to its original color
                otherButton.ResetColor();
            }
        }
    }

    // Helper method to reset this button's color back to original
    public void ResetColor()
    {
        if (buttonRenderer != null)
        {
            buttonRenderer.material.color = originalColor;
        }
    }
}