using UnityEngine;
using UnityEngine.UI;
public class StackLines : MonoBehaviour
{
    public GameObject Parent;
    public StackLineState sState;
    stackTube parentTube;
    bool holdState;
    public GameObject spawn;
    level2Tutorial tutorial;
    GameObject glowingShit,manager;
    Text errorTxt;
    GameObject effects,errorObject,error;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        glowingShit= transform.GetChild(0).gameObject;
        parentTube = Parent.GetComponent<stackTube>();
        manager = GameObject.Find("Manager");
        tutorial = manager.GetComponent<level2Tutorial>();
        error = GameObject.Find("error");
        errorObject = error.transform.GetChild(0).gameObject;
        //clip = effects.transform.GetChild(0).GetComponent<AudioSource>();
        errorTxt=errorObject.transform.GetChild(1).GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        holdState = sState.holding;
        if (parentTube.ready&&Parent.transform.childCount==6)
        {
            transform.GetChild(1).gameObject.SetActive(true);
        }
        else
        {
             transform.GetChild(1).gameObject.SetActive(false);
        }
    }
    public void pullush()
    {
        if (parentTube.ready&&Parent.transform.childCount==6)
        {
            foreach(Transform child in Parent.transform)
            {
                Destroy(child.gameObject);
            }
            return;
        }
        if (holdState)
        {
            Debug.Log("hi");
            if (Parent.transform.childCount<6)
            {
            sState.transform.GetChild(0).gameObject.SetActive(true);
            sState.transform.GetChild(0).SetParent(Parent.transform);
            sState.holding = false;
            }
            else
            {
                errorTxt.text="Error: Stack limit reached";
                errorObject.SetActive(true);
                Invoke("killText",2f);
            }
            //glowingShit.SetActive(false);
        }
        else
        {
            Debug.Log("hello");
            Transform currentChild = Parent.transform.GetChild(Parent.transform.childCount-1);
            
            if (currentChild.name == "key")
            {
                Transform key=Instantiate(currentChild, spawn.transform.position,Quaternion.identity);
                key.tag="collectibleItem";
                tutorial.getTubeKey();
                Destroy(currentChild.gameObject);
                return;
            }
            currentChild.gameObject.SetActive(false);
            //Parent.transform.GetChild(0).SetParent(sState.transform);
            Parent.transform.GetChild(Parent.transform.childCount-1).SetParent(sState.transform);
            sState.holding=true;
            sState.glow(glowingShit);
            //glowingShit.SetActive(true);
        }
    }
    void killText()
    {
        errorObject.SetActive(false);
        errorTxt.text="";
    }
}
