using UnityEngine;
using Photon.Pun;

public class multiplayerSkinManager : MonoBehaviourPun, IPunObservable
{
    public multiplayerCelebrationHandle celeb;
    public GameObject headHolder, s1, s2, s3, s4;
    public int skinIndex = 0;
    public Animator defaultAnim, detectiveAnim, gangAnim, policeAnime;
    public multiplayerMovementScript playerSc;
    string activeSkin;
    Animator activeAnim;
    bool grabbing, jumping, landing, running;

    void Start()
    {
        activeSkin = PlayerPrefs.GetString("favSkin","nSkin");
        activeAnim = defaultAnim;
        switch(activeSkin){
            case "nSkin":
                setSkin2Normal();
                break;
            case "gSkin":
                setSkin2Gangsta();
                break;
            case "dSkin":
                setSkin2Detective();
                break;
            case "pSkin":
                setSkin2Police();
                break;
            
        }
        
    }

    void Update()
    {
        // Owner reads the real input state
        if (photonView.IsMine && playerSc != null)
        {
            running  = playerSc.running;
            grabbing = playerSc.grabbing;
            landing  = playerSc.landing;
            jumping  = playerSc.jumping;
        }

        // Everyone (owner AND remote) applies it to the active skin's animator
        if (activeAnim != null && activeAnim.isActiveAndEnabled)
        {
            activeAnim.SetBool("running", running);
            activeAnim.SetBool("grabbing", grabbing);
            activeAnim.SetBool("land", landing);
            activeAnim.SetBool("jumping", jumping);
        }
    }

    // Sync the bools to remote clients
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            stream.SendNext(running);
            stream.SendNext(grabbing);
            stream.SendNext(landing);
            stream.SendNext(jumping);
        }
        else
        {
            running  = (bool)stream.ReceiveNext();
            grabbing = (bool)stream.ReceiveNext();
            landing  = (bool)stream.ReceiveNext();
            jumping  = (bool)stream.ReceiveNext();
        }
    }

    // --- Skin buttons ---
    public void setSkin2Normal()    => RequestSkin(1);
    public void setSkin2Gangsta()   => RequestSkin(2);
    public void setSkin2Police()    => RequestSkin(3);
    public void setSkin2Detective() => RequestSkin(4);

    void RequestSkin(int ind)
    {
        if (photonView.IsMine)
            photonView.RPC("RPC_SetSkin", RpcTarget.AllBuffered, ind);
    }

    [PunRPC]
    void RPC_SetSkin(int ind)
    {
        string skinName;
        Animator target;
        switch (ind)
        {
            case 2:  skinName = "Gangsta Scientist"; target = gangAnim;     break;
            case 3:  skinName = "Police";            target = policeAnime;  break;
            case 4:  skinName = "Detective";         target = detectiveAnim; break;
            default: skinName = "Regular Scientist"; target = defaultAnim;  break;
        }

        // 1) Activate the right skin object FIRST
        setSkin(skinName, ind);

        // 2) Then enable/rebind its animator (object is now active)
        activeAnim = target;
        if (playerSc != null) playerSc.anim = target;

        if (defaultAnim != null) defaultAnim.enabled = (defaultAnim == target);
        if (gangAnim != null)    gangAnim.enabled    = (gangAnim == target);
        if (policeAnime != null) policeAnime.enabled = (policeAnime == target);
        if (detectiveAnim != null) detectiveAnim.enabled = (detectiveAnim == target);

        target.Rebind();
        target.Update(0f);
    }

    void setSkin(string skinName, int ind)
    {
        skinIndex = ind;

        headHolder.SetActive(true);
        foreach (Transform child in headHolder.transform)
            child.gameObject.SetActive(child.name == skinName);

        s1.SetActive(false);
        s2.SetActive(false);
        s3.SetActive(false);
        s4.SetActive(false);

        if (ind < transform.childCount)
            transform.GetChild(ind).gameObject.SetActive(true);

        if (celeb != null)
        {
            celeb.setCurrentSkin(ind);
            if (photonView.IsMine) celeb.disableCelebs();
        }
    }
}