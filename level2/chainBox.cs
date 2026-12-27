using UnityEngine;
using TMPro;
public class chainBox : MonoBehaviour
{
    public bool onConnect = false;
    public int selfIndex=0;
    Vector3 originalPosition;
    TextMeshPro tmp;
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalPosition = transform.position;
        rb = GetComponent<Rigidbody>();
        //tmp = GetComponentInChildren<TextMeshPro>();
        
    }

    // Update is called once per frame
    void Update()
    {
        foreach (Transform item in transform)
        {
            tmp=item.GetComponent<TextMeshPro>();
            tmp.text=$"{selfIndex}";
        }
        
    }
    
}
