using UnityEngine;

public class l1door1 : MonoBehaviour
{
    public Level1Manager manager;
    public GameObject shelf;
    bool opened=false;
    bool unlocked = false;
    bool blueBlock=false,redBlock=false,yellowBlock=false,whiteBlock=false;
    float timer = 1f;
    Material mat;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        checkItems();
        indicator();
    }
    void checkItems()
    {
        foreach(Transform child in shelf.transform)
        {
            if (child.name == "BlueBlock")
            {
                blueBlock=true;
            }
            if (child.name == "RedBlock")
            {
                redBlock=true;
            }
            if (child.name == "YellowBlock")
            {
                yellowBlock=true;
            }
            if (child.name == "WhiteBlock")
            {
                whiteBlock=true;
            }
        }
        if (blueBlock && redBlock && yellowBlock && whiteBlock)
        {
            unlocked=true;
        }
    }
    void indicator()
    {
        foreach(Transform child in transform)
        {
            if (child.name=="BlueB"&&blueBlock)
            {
                //child.gameObject.SetActive(blueBlock);
                mat = child.gameObject.GetComponent<Renderer>().material;
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", Color.blue * 20f);

            }
            if (child.name=="RedB"&&redBlock)
            {
                 mat = child.gameObject.GetComponent<Renderer>().material;
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", Color.red * 20f);
            }
            if (child.name=="YellowB"&&yellowBlock)
            {
                 mat = child.gameObject.GetComponent<Renderer>().material;
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", Color.yellow * 20);
            }
            if (child.name=="WhiteB"&&whiteBlock)
            {
                 mat = child.gameObject.GetComponent<Renderer>().material;
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", Color.white * 20f);
            }
        }
    }
    public void move()
    {
        
        if (unlocked)
        {
            if (opened)
            {
                Debug.Log("Close the door");
                opened = false;
                closeAnim();
            }
            else
            {
                Debug.Log("Open the door");
                opened = true;
                openAnim();
            }
        }
    }
    void openAnim()
    {
        while (timer >= 0f)
        {
            //transform.position.x-=.01f;
            Vector3 pos = transform.position;
            pos.x -=.01f;
            transform.position = pos;
            timer-=0.01f;
        }
    }
    void closeAnim()
    {
        while (timer <= 1f)
        {
            //transform.position.x+=.01f;
            Vector3 pos = transform.position;
            pos.x +=.01f;
            transform.position = pos;
            timer+=.01f;
        }
    }
}
