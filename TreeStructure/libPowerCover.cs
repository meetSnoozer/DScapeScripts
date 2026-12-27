using UnityEngine;

public class libPowerCover : MonoBehaviour
{
    public Animator anim;
    bool open=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void closeOpen()
    {
        open = !open;
        anim.SetBool("isOpen",open);
    }
}
