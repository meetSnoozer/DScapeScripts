using UnityEngine;
using UnityEngine.UI;
public class cartBlockerScript : MonoBehaviour
{
    departingSchedule schedule;
    Rigidbody rb;
    GameObject carSlam,carStart;
    private Quaternion _initialRotation;
    Vector3 position;
    Text errorTxt;
    GameObject errorObj;
    AudioSource src;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _initialRotation = transform.rotation;
        position = transform.position;
        GameObject err = GameObject.Find("error");
        errorObj = err.transform.GetChild(0).gameObject;
        errorTxt = errorObj.transform.GetChild(1).GetComponent<Text>();
        carSlam = GameObject.Find("car crash");
        carStart = GameObject.Find("car start");
        src = carStart.GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeAll;
        GameObject scheduler = GameObject.Find("indicators");
        schedule = scheduler.GetComponent<departingSchedule>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void resetPosition()
    {
        transform.rotation = _initialRotation;
        transform.position = position;
    }
    public void tryMove()
    {
        if(schedule.checkCart(transform.name))
        {
            switch (transform.tag)
            {
                case "queueCart":
                    moveCart();
                    break;
                case "queueCart2":
                    moveCartSide();
                    break;
                case "queueCart3":
                    moveCartSide2();
                    break;
                case "queueCart4":
                    moveCart2();
                    break;
                
            }
        }
        else
        {
            errorObj.SetActive(true);
            errorTxt.text="Invalid move. That car is not scheduled to move yet.";
            Invoke("killText",4f);
        }
    }
    void playSlam()
    {
        carSlam.SetActive(true);
        Invoke("stopSlam",2f);
    }
    void stopSlam()
    {
        carSlam.SetActive(false);
    }
    public void moveCart()
    {
        rb.constraints = RigidbodyConstraints.None;
        rb.AddForce(Vector3.forward*50f,ForceMode.Impulse);
        carStart.SetActive(true);
        src.Stop();
        src.time=1.2f;
        src.Play();
        //carStart.SetActive(false);
        //carStart.SetActive(true);
    }
    public void moveCart2()
    {
        rb.constraints = RigidbodyConstraints.None;
        rb.AddForce(Vector3.forward*-50f,ForceMode.Impulse);
        carStart.SetActive(true);
        src.Stop();
        src.time=1.2f;
        src.Play();
        //carStart.SetActive(false);
        //carStart.SetActive(true);
    }
    public void moveCartSide()
    {
        rb.constraints = RigidbodyConstraints.None;
        rb.AddForce(Vector3.right*50f,ForceMode.Impulse);
        carStart.SetActive(true);
        src.Stop();
        src.time=1.2f;
        src.Play();
        //carStart.SetActive(false);
        //carStart.SetActive(true);
    }
    public void moveCartSide2()
    {
        rb.constraints = RigidbodyConstraints.None;
        rb.AddForce(Vector3.right*-50f,ForceMode.Impulse);
        carStart.SetActive(true);
        src.Stop();
        src.time=1.2f;
        src.Play();
        //carStart.SetActive(false);
        //carStart.SetActive(true);
    }
    void OnCollisionEnter(Collision collission)
    {
        Rigidbody rb1= collission.gameObject.GetComponent<Rigidbody>();
        rb1.constraints = RigidbodyConstraints.FreezeAll;
        rb1.linearVelocity=Vector3.zero;
        rb1.angularVelocity = Vector3.zero;
        rb.constraints = RigidbodyConstraints.FreezeAll;
        rb.linearVelocity=Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        carStart.SetActive(false);
        src.Stop();
        playSlam();
    }
    void killText()
    {
        errorObj.SetActive(false);
        errorTxt.text="";
    }
}
