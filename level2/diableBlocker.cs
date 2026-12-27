using UnityEngine;

public class diableBlocker : MonoBehaviour
{
    //public GameObject Spawner;
    public Animator ani1, ani2;
    //public AudioSource source;
    //public AudioClip clip;
    //bool played=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void StopIt()
    {
        //Destroy(Spawner.gameObject);
         ani1.Play("exitDoor1",0,.25f);
        ani2.Play("exitDoor2",0,.25f);
        //source.PlayOneShot(clip);
    }
}
