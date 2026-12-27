using UnityEngine;

public class libraryLock : MonoBehaviour
{
    public bool unlocked = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void fixKey(Transform key)
    {
        key.localPosition = new Vector3(0f,0f,.003f);
        key.localRotation = Quaternion.Euler(90f, 90f, 90f);
    }
}
