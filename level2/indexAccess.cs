using UnityEngine;

public class indexAccess : MonoBehaviour
{
    public AudioSource clickSoundFxSource;
    public AudioClip clickSoundFxClip;
   public indexHandle handler;
    public void updateIndex()
    {
        clickSoundFxSource.PlayOneShot(clickSoundFxClip);
        if (transform.name == "up")
        {
            handler.UpdateIndexDisplay(1);
        }
        if (transform.name == "down")
        {
            handler.UpdateIndexDisplay(-1);
        }
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
