using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class skipScript : MonoBehaviour
{
    string sceneName;
    public level1Tutorial l1;
    public level2Tutorial l2;
    public level3Tutorial l3;
    public level4Tutorial l4;
    public level5Tutorial l5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        sceneName = currentScene.name;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void skipPuzzle(){
        switch(sceneName){
            case "ListLevel":
                l1.trySkip();
                break;
            case "StackDTLevel":
                l2.trySkip();
                break;
            case "QueueDTLevel":
                l3.trySkip();
                break;
            case "TreeDTLevel":
                l4.trySkip();
                break;
            case "ComplexityLevel":
                l5.trySkip();
                break;
            default:
                Debug.Log("wrong scene name");
                break;
        }
    }
}
