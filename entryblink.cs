using UnityEngine;

public class entryblink : MonoBehaviour
{
    Vector3 targetScale = Vector3.one * 0.25f;
    Vector3 origScale;
    float timer=0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     origScale = transform.localScale;   
    }

    // Update is called once per frame
    void Update()
    {
        timer+=Time.deltaTime;
        if (timer <= 1f)
        {
            transform.localScale = Vector3.Lerp(origScale, targetScale, 1);
        }
        if (timer > 1f)
        {
            transform.localScale = Vector3.Lerp(targetScale, origScale, 1);
        }
        if (timer >= 2f)
        {
            timer=0f;
        }
    }
}
