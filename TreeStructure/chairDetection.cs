using UnityEngine;
using System.Collections.Generic;
using TMPro;
public class chairDetection : MonoBehaviour
{
    public chairCheck c1,c2,c3,c4,c5,c6,c7,c8,c9,c10,c11,c12,c13,c14,c15,c16,c17,c18,c19,c20,c21,c22,c23,c24;
    public List<chairCheck> chairList = new List<chairCheck>();
    public int res = 0;
    public TMP_Text countTxt;
    GameObject tutorialHandle;
    level4Tutorial tutorial;
    void Start()
    {
        chairList = new List<chairCheck>
        {
            c1,c2,c3,c4,c5,c6,c7,c8,c9,c10,c11,c12,c13,c14,c15,c16,c17,c18,c19,c20,c21,c22,c23,c24
        };
        tutorialHandle = GameObject.Find("levelTutorial");
        tutorial = tutorialHandle.GetComponent<level4Tutorial>();
    }
    void Update()
    {
        res = 0;
        for(int i = 0; i < 24; i++)
        {
            res+=chairList[i].val;
            //Debug.Log(res);
        }
        countTxt.text = $"{res}";
        if (res == 24)
        {
            tutorial.postOrderDone();
            Destroy(this.gameObject);
        }
    }
}
