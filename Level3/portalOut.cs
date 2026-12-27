using UnityEngine;

public class portalOut : MonoBehaviour
{
    bool downScale=false;
    Vector3 startScale;
    float elapsedTime = 0,duration = .2f;
    Vector3 targetScale;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("fadeOut",2f);
        startScale = transform.localScale;
        targetScale = Vector3.zero;
    }

    // Update is called once per frame
    void Update()
    {
        if (downScale)
        {
             transform.localScale = Vector3.Lerp(startScale, targetScale, elapsedTime / duration);
             elapsedTime+=Time.deltaTime;
        }
    }
    void fadeOut()
    {
        downScale = true;
    }
}
