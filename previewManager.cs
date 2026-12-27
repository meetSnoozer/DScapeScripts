using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using System.Collections.Generic;
using TMPro;
public class previewManager : MonoBehaviour
{
    public playerMovement player;
    public Quaternion target,arrowDir;
    public Text moveTxt;
    public GameObject movearrow,arrowTarget,target1,target2,target3;
    Vector3 targetPos;
    bool arrowActive = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ArrowOn(target1);
        moveTxt.text = "This is the skin preview stage. This is where you can test the animations of the skins you want to buy. Follow the arrow and have fun!";
    }

    // Update is called once per frame
    void Update()
    {
        if (arrowActive)
        {
            GuideArrow();
        }
    }
    public void jumpQueue(){
        moveTxt.text = "Press Space to jump";
        ArrowOn(target2);

    }
    public void grabQueue(){
        moveTxt.text = "Hold right click to drag a moveable object. Take it to the target location.";
        ArrowOn(target3);
    }
    public void FinishQueue(){
moveTxt.text = "Congratulations! You finished the skin preview!";
ArrowOff();
    }
    void ArrowOn(GameObject trg)
    {
        movearrow.SetActive(true);
        arrowActive = true;
        arrowTarget = trg;
    }
    void ArrowOff()
    {
        movearrow.SetActive(false);
        arrowActive = false;
    }
    void GuideArrow()
    {
        targetPos = arrowTarget.transform.position;
        targetPos.y = movearrow.transform.position.y;
        Vector3 direction = targetPos - movearrow.transform.position;
        arrowDir = Quaternion.LookRotation(direction);
        movearrow.transform.rotation = Quaternion.Slerp(movearrow.transform.rotation, arrowDir, Time.deltaTime*5);
    }
}
