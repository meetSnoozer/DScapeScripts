using UnityEngine;

public class lighting : MonoBehaviour
{
    bool lightOn = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.N))
        {
            lights();
            lightOn=!lightOn;
        }
    }
    void lights()
    {
        if (!lightOn)
        {
            //RenderSettings.ambientIntensity = 3f;
            RenderSettings.ambientIntensity = 2f;
            //RenderSettings.ambientLight = new Color(255,255,255);
        }
       if(lightOn)
        {
            //RenderSettings.ambientIntensity = 0f;
            RenderSettings.ambientLight = new Color(36f, 36f, 36f);
            RenderSettings.ambientIntensity = .3f;
        }
    }
}
