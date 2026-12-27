using UnityEngine;
using TMPro;
using Photon.Pun;
public class multiplayerBSTIndex : MonoBehaviour
{
    TextMeshPro textComponent;
    public int cVal = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject nodeObj = transform.GetChild(0).gameObject;
        textComponent = nodeObj.GetComponent<TextMeshPro>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void adjustNodeIndex(string nm){
        Debug.Log(nm);
        if(nm.Contains("Left")&&cVal>0){
            cVal--;
            textComponent.text = $"{cVal}";
        }
        if(nm.Contains("Right")&&cVal<12){
            cVal++;
            textComponent.text = $"{cVal}";
        }
        Debug.Log(cVal);
        multiplayerTreeBSTCodeCheck checkerSc = transform.parent.GetComponent<multiplayerTreeBSTCodeCheck>();
        checkerSc.checkCombo();
    }
}
