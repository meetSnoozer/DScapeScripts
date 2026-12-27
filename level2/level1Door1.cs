using UnityEngine;

public class level1Door1 : MonoBehaviour
{
    public Animator anim;
    public bool open=false,powered=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //anim=GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void openDoor(){
        if (!open&&powered)
        {
            anim.Play("open",0,.25f);
            open=true;
        }
    }
}
