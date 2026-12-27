using UnityEngine;

public class postOrderTreeSlot : MonoBehaviour
{
    string dNum;
    public bool correctGear=false,activated=false;
    public GameObject rep;
    public int indicator=0;
    public Material outlineMat;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dNum = transform.GetChild(0).name;
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.childCount > 1&&!activated&&transform.parent.name!="BSTab")
        {
            transform.GetChild(1).rotation = Quaternion.Euler(90f,0,0);
            transform.GetChild(1).position = new Vector3(transform.position.x,transform.position.y,transform.position.z+.4f);
            //correctGear = transform.GetChild(1).GetChild(0).name==dNum;
            transform.GetChild(1).localScale = new Vector3(1f, .2f, 1f);
            transform.GetChild(1).GetChild(1).gameObject.SetActive(true);
            int activeChild = int.Parse(transform.GetChild(1).GetChild(0).name);
            rep.transform.GetChild(1).GetChild(activeChild-1).gameObject.SetActive(true);
            activated=true;
        }
        /*
        if (transform.childCount == 1)
        {
            correctGear = false;
            

        }
        */
        //indicator = correctGear ? 1 : 0;
    }

    void OnMouseDown()
    {
        if (transform.parent.name == "BSTab")
        {
            Debug.Log("Clicked: " + gameObject.name);
            removeHighlights remover = transform.parent.GetComponent<removeHighlights>();
            remover.unlight(transform.name);
            GameObject lt = GameObject.Find("levelTutorial");
            level4Tutorial l4 = lt.GetComponent<level4Tutorial>();
            l4.activePost = transform.GetSiblingIndex();
        }
        
    }

}
