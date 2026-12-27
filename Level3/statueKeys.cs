using UnityEngine;

public class statueKeys : MonoBehaviour
{
    public bool keyIn = false;
    Renderer renderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        renderer=GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void unlockPedestal(GameObject key)
    {
        if (!keyIn)
        {
            keyIn = true;
            transform.GetChild(0).gameObject.SetActive(true);
            Destroy(key);
            //renderer.material.color = Color.green;
        }
    }
}
