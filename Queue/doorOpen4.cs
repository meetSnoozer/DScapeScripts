using UnityEngine;

public class doorOpen4 : MonoBehaviour
{
    private string colorOrder = "";
    public GameObject b1, b2, b3, b4, b5;
    public GameObject door1, door2, door3, door4;
    private playerMovement player;
    private level1Tutorial tutorial;
    int dCount = 0;
    public bool complete = false,c1=false,c2=false,c3=false,c4=false;

    void Start()
    {
        GameObject playerObj = GameObject.Find("Player");
        if (playerObj != null) 
            player = playerObj.GetComponent<playerMovement>();

        GameObject stateManager = GameObject.Find("GameStateManager");
        if (stateManager != null) 
            tutorial = stateManager.GetComponent<level1Tutorial>();
    }

    // Removed Update() entirely! No more string creation every frame.

    public void tryOpen()
    {
        // Cancel any pending invoke to avoid stacking calls
        CancelInvoke(nameof(logit));
        Invoke(nameof(logit), 0.2f);
    }

    void logit()
    {
        // Null checks to prevent crashes
        if (b1 == null || b2 == null || b3 == null || b4 == null || b5 == null) return;

        // Build the string ONLY when tryOpen/logit is actually triggered
        colorOrder = b1.name + b2.name + b3.name + b4.name + b5.name;

        if (!colorOrder.Contains("indexed security block"))
        {
            complete = true;
        }

        Debug.Log(colorOrder);

        switch (colorOrder)
        {
            case "redyellowblueredyellow":
                if (door1 != null && tutorial != null && !c1)
                {
                    tutorial.doorIndicator(door1.transform);
                    door1.SetActive(false);
                    c1=true;
                    dCount++;
                    tutorial.progressIndicator(1.25f,.25f);
                }
                break;
            case "blueredyellowbluered":
                if (door2 != null && tutorial != null&& !c2)
                {
                    tutorial.doorIndicator(door2.transform);
                    door2.SetActive(false);
                    c2=true;
                    dCount++;
                    tutorial.progressIndicator(1.25f,.25f);
                }
                break;
            case "yellowblueredyellowblue":
                if (door3 != null && tutorial != null&& !c3)
                {
                    tutorial.doorIndicator(door3.transform);
                    door3.SetActive(false);
                    c3=true;
                    dCount++;
                    tutorial.progressIndicator(1.25f,.25f);
                }
                break;
            case "redblueyellowblueyellow":
                if (door4 != null && tutorial != null&& !c4)
                {
                    tutorial.doorIndicator(door4.transform);
                    door4.SetActive(false);
                    c4=true;
                    dCount++;
                    tutorial.progressIndicator(1.25f,.25f);
                }
                break;
        }
    }

    void freeRotation()
    {
        if (player != null) player.rotateFree = true;
    }
}//