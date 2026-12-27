using UnityEngine;

public class roomButton : MonoBehaviour
{
    public doorScanner scanner;
    public Level1Manager manager;
    public GameObject door;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OpenDoor()
    {
        if (scanner.open)
        {
            door.SetActive(false);
            manager.currentMaxPages++;
        }
    }
}
