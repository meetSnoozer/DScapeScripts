using UnityEngine;

public class pistonScript : MonoBehaviour
{
    public bool moveable=true,pivot=false;
    Rigidbody rb;
    GameObject indicators;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Invoke("startFreeze",1.5f);
        indicators = transform.GetChild(1).gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 pos = transform.position;
        //pos.y = Mathf.Clamp(pos.y, 0f, .3f);
        transform.position = pos;
        if (moveable||pivot)
        {
            UnfreezePiston();
            foreach(Transform child in indicators.transform)
            {
                child.gameObject.SetActive(false);
            }
            if (pivot)
            {
                indicators.transform.GetChild(2).gameObject.SetActive(true);
            }
            else
            {
                indicators.transform.GetChild(0).gameObject.SetActive(true);
            }
        }
        if (!moveable&&!pivot)
        {
            FreezePiston();
            foreach(Transform child in indicators.transform)
            {
                child.gameObject.SetActive(false);
            }
            indicators.transform.GetChild(1).gameObject.SetActive(true);
        }
    }
    void FreezePiston()
    {
        rb.constraints = RigidbodyConstraints.FreezeAll;
    }
    void UnfreezePiston()
    {
        rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezeRotation;
    }
    void startFreeze()
    {
        moveable=false;
    }
}
