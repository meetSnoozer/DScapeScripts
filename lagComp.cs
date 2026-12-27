
using UnityEngine;
using Photon.Pun;

public class lagComp : MonoBehaviourPun, IPunObservable
{
    private Vector3 latestPos;
    private Quaternion latestRot;

    private float currentTime = 0f;
    private double currentPacketTime = 0;
    private double lastPacketTime = 0;
    private Vector3 positionAtLastPacket = Vector3.zero;
    private Quaternion rotationAtLastPacket = Quaternion.identity;
private float nextSyncTime = 0f;
private const float syncInterval = 0.05f;
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            stream.SendNext(transform.position);
            stream.SendNext(transform.rotation);
        }
        else
        {
            latestPos = (Vector3)stream.ReceiveNext();
            latestRot = (Quaternion)stream.ReceiveNext();

            // Store timing for interpolation
            lastPacketTime = currentPacketTime;
            currentPacketTime = info.SentServerTime;
            positionAtLastPacket = transform.position;
            rotationAtLastPacket = transform.rotation;
            currentTime = 0f;
        }
    }

    void Update()
    {  if (photonView.IsMine && Time.time > nextSyncTime)
    {
        // Send position via OnPhotonSerializeView (automatic)
        nextSyncTime = Time.time + syncInterval;
    }
        if (!photonView.IsMine)
        {
            // Interpolate over the time between packets
            float timeToReachGoal = (float)(currentPacketTime - lastPacketTime);
            currentTime += Time.deltaTime;

            float t = currentTime / timeToReachGoal;
            transform.position = Vector3.Lerp(positionAtLastPacket, latestPos, t);
            transform.rotation = Quaternion.Lerp(rotationAtLastPacket, latestRot, t);
        }
      
    }
}   