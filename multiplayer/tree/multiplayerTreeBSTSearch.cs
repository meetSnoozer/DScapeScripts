using UnityEngine;
using TMPro;
using Photon.Pun;
public class multiplayerTreeBSTSearch : MonoBehaviour
{
    public TextMeshPro textComponent,indexTxt;
    void Start(){
        GameObject ndObject = GameObject.Find("nodeValue1");
        GameObject inObject = GameObject.Find("nodeIndex");
        
        textComponent = ndObject.GetComponent<TextMeshPro>();
        indexTxt = inObject.GetComponent<TextMeshPro>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter(Collider other){
        if(other.transform.tag=="cube"){

            textComponent.text = transform.name;
            indexTxt.text = transform.GetChild(0).name;
        }
    }
    void OnTriggerExit(Collider other){
        if(other.transform.tag=="cube"){

            textComponent.text = "";
            indexTxt.text = "";
        }
    }
}
