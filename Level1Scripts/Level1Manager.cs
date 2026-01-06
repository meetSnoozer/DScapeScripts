using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
public class Level1Manager : MonoBehaviour
{
    string currentSceneName;
    public float timer = 900f;
    public float gameSpeed = 10f;
    public Text timerTxt;
    bool paused = false,showInventory=false,showHints=false;
    Text txt;
    public GameObject inventoryScreen,hintScreen,hintFiles,pauseScreen;
    public bool[] unlockedDoors= {false,false,false,false};
    int page=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentSceneName = SceneManager.GetActiveScene().name;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.E))
        {
            displayInventory();
        }
        if (Input.GetKeyUp(KeyCode.Q))
        {
            displayHints();
        }
        if (Input.GetKeyUp(KeyCode.Z) && showHints)
        {
            prevPage();
        }
        if (Input.GetKeyUp(KeyCode.C) && showHints)
        {
            nextPage();
        }
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            displayPause();
        }
        if (timer > 0f)
        {
            timer-=Time.deltaTime;
        }
        if (timer <= 0f)
        {
            timer=0f;
            resetLevel();
        }
        updateTimer();
    }
    public void unlockDoor(int index)
    {
        unlockedDoors[index]=true;
    }
    public bool getDoorStatus(int index)
    {
        return unlockedDoors[index];
    }
    void displayInventory()
    {
        showInventory=!showInventory;
        inventoryScreen.SetActive(showInventory);
    }
    void displayHints()
    {
        showHints=!showHints;
        hintScreen.SetActive(showHints);
    }
    void nextPage()
    {
        if (page < 2)
        {
            page++;
        }
        foreach(Transform child in hintFiles.transform)
        {
            child.gameObject.SetActive(false);
        }
        hintFiles.transform.GetChild(page).gameObject.SetActive(true);
    }
    void prevPage()
    {
        if (page > 0)
        {
            page--;
        }
        foreach(Transform child in hintFiles.transform)
        {
            child.gameObject.SetActive(false);
        }
        hintFiles.transform.GetChild(page).gameObject.SetActive(true);
    }
    public void unlockPage(int pageNumber)
    {
        txt = hintFiles.transform.GetChild(pageNumber).gameObject.GetComponent<Text>();
        switch (pageNumber)
        {
            case 0:
                txt.text = " \n [ Blue, Yellow, Red ] = 3 \n[ Blue, Blue, Blue ] = 1 \n[ Unlock ] => 4";
                break;
            case 1:
                txt.text = "2 \n \nw*x*y*z = n \n \n ps: dont use duplicate numbers";
                break;
            case 2:
                txt.text="3 \n \n not yet found\n:(";
                break;
            default:
                break;
        }
    }
    public void menu()
    {
        Debug.Log("Menu Button");
    }
    public void controls()
    {
        Debug.Log("Control Config");
    }
    public void restart()
    {
        Debug.Log("Restart Button");
    }
    void displayPause()
    {   
        
        paused=!paused;
        Cursor.visible = paused;
        pauseScreen.SetActive(paused);
    }
    void resetLevel()
    {
        SceneManager.LoadScene(currentSceneName);

    }
    void updateTimer()
    {
        int min = (int)Mathf.Floor(timer/60);
        float sec = timer - min*60f;
        timerTxt.text = $"{min}:{sec}";
    }
}
