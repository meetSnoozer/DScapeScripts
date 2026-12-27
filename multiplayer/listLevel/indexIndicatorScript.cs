using UnityEngine;
using TMPro;
using System.Collections.Generic;
public class indexIndicatorScript : MonoBehaviour
{
    public int currentIndex=0;
    public Transform indexes;
    TextMeshPro indicatorTxt;
    public List<string> colorOrder = new List<string>{"White","White","White","White","White","White","White"};
    public List<string> targetOrder = new List<string>{"Purple","Green","Yellow","Blue","Red","Yellow","Green"};
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        indicatorTxt = transform.GetChild(0).GetComponent<TextMeshPro>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void changeIndexColor(string colorName)
    {
        Transform childObject = indexes.GetChild(currentIndex);
        foreach(Transform child in childObject)
        {
            if (child.name != colorName)
            {
                child.gameObject.SetActive(false);
            }
            if (child.name == colorName)
            {
                child.gameObject.SetActive(true);
            }
        }
    }
    public void changeIndexValue()
    {
        indicatorTxt.text = $"{currentIndex}";
    }
}
