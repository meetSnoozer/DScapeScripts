using UnityEngine;

public class StackLineState : MonoBehaviour
{
    public bool holding=false;
    GameObject glowShit;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (glowShit != null)
        {
            glowShit.SetActive(holding);
        }
        
    }
    public void glow(GameObject button)
    {
        glowShit = button;
    }
}
