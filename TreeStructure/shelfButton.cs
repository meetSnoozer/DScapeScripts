using UnityEngine;

public class shelfButton : MonoBehaviour
{
    public Transform shelf,transferLocation;
    float timer=0f;
    //bool transfer=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timer > 0f)
        {
            shelf.position = new Vector3(shelf.position.x,shelf.position.y-Time.deltaTime*5f,shelf.position.z);
            timer-=Time.deltaTime;
        }
    }
    void transferShelf()
    {
        shelf.position = transferLocation.position;
    }
    public void moveShelf()
    {
        timer=.55f;
        Invoke("transferShelf",.55f);
    }
    
}
