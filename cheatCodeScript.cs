using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class cheatCodeScript : MonoBehaviour
{
    string sceneName,passcode;
    public InputField passTxt;
    public GameObject skipButton,congratzScreen,nopeScreen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        sceneName = currentScene.name;
        switch(sceneName){
            case "ListLevel":
                passcode="index0";
                break;
            case "StackDTLevel":
                passcode = "filo21";
                break;
            case "QueueDTLevel":
                passcode = "fifo12";
                break;
            case "TreeDTLevel":
                passcode = "trav123";
                break;
            case "ComplexityLevel":
                passcode = "step12";
                break;
            default:
                Debug.Log("wrong scene name");
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void scanCode(){
        string inputPass = passTxt.text;
        if(inputPass==passcode){
            congratzScreen.SetActive(true);
            skipButton.SetActive(true);
        }
        else{
            nopeScreen.SetActive(true);
        }
    }
    public void closeCodeScreen(){
        passTxt.text = "";
        transform.gameObject.SetActive(false);
    }
    public void closeCongratz(){
        congratzScreen.SetActive(false);
    }
    public void closeNope(){
        nopeScreen.SetActive(false);
    }
}
