using UnityEngine;
using TMPro;
public class multiplayerStackPlatforms : MonoBehaviour
{
    public int selected = 0;
    public int lm = 1;
    public TextMeshPro textComponent;
    public GameObject stair;
    public Transform loc,colors;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void customRemove(){
        multiplayerStackManip sc = transform.GetChild(selected).GetComponent<multiplayerStackManip>();
        sc.removeLayer();
        Debug.Log("stack Manager engaged");
    }
    public void customAdd(){
        multiplayerStackManip sc = transform.GetChild(selected).GetComponent<multiplayerStackManip>();
        sc.addLayer();
        Debug.Log("stack Manager engaged");
    }
    public void updateColor(int ind){
        foreach(Transform color in colors){
            color.gameObject.SetActive(false);
        }
        colors.GetChild(ind).gameObject.SetActive(true);
    }
    public void updateDisplay(){
        
        lm++;
        foreach (Transform item in transform)
        {
            multiplayerStackManip st = item.GetComponent<multiplayerStackManip>();
            st.limit = lm;
        }
        if(lm==7){
            stair.SetActive(true);
            foreach(Transform child in loc){
                child.gameObject.SetActive(false);
            }
        }
        textComponent.text = $"{lm}";
    }
}
