using UnityEngine;

public class glowSpawn : MonoBehaviour
{
    public GameObject obj;
    float timer = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer+=Time.deltaTime;
        if (timer >= 1f)
        {
            Instantiate(obj,transform.position,Quaternion.identity);
            timer=0f;
        }
    }
}
