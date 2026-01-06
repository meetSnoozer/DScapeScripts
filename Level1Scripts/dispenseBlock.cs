using UnityEngine;

public class dispenseBlock : MonoBehaviour
{
    public GameObject blueBlock,blackBlock,yellowBlock,redBlock,whiteBlock,spawnSlot;
    bool canSpawn=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void spawnBlock(string buttonName)
    {
        if (canSpawn)
        {
            switch (buttonName)
        {
            case "Blue Dispenser":
                Instantiate(blueBlock,spawnSlot.transform.position,Quaternion.identity);
                break;
            case "Black Dispenser":
                Instantiate(blackBlock,spawnSlot.transform.position,Quaternion.identity);
                break;
            case "Yellow Dispenser":
                Instantiate(yellowBlock,spawnSlot.transform.position,Quaternion.identity);
                break;
            case "Red Dispenser":
                Instantiate(redBlock,spawnSlot.transform.position,Quaternion.identity);
                break;
            case "White Dispenser":
                Instantiate(whiteBlock,spawnSlot.transform.position,Quaternion.identity);
                break;
        }
        }
    }
    public void switchOn()
    {
        canSpawn=true;
    }
}
