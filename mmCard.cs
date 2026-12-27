using UnityEngine;

public class mmCard : MonoBehaviour
{
    loadingTrigger lt;
    public bool moving = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lt = transform.parent.GetComponent<loadingTrigger>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position,transform.parent.GetChild(2).position,Time.deltaTime);
        if (Input.GetKeyDown(KeyCode.Q))
        {
            //lt.unload();
            transform.position = transform.parent.GetChild(3).position;
            //Invoke("load",1.7f);
        }
        
    }
    void load()
    {
        lt.loadClue();
    }
}
