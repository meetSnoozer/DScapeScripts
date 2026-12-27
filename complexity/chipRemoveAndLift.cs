using UnityEngine;

public class chipRemoveAndLift : MonoBehaviour
{
    public GameObject chipObj,endCanvas,beam,lvlCanvas;
    public Camera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam.enabled = false;
        lvlCanvas.SetActive(false);
        Invoke("despawnChip",5.5f);
        Invoke("respawnChip",10f);
        Invoke("endDialogues",12f);
    }
    void despawnChip()
    {
        chipObj.SetActive(false);
        beam.SetActive(false);
    }
    void respawnChip()
    {
        chipObj.SetActive(true);
        chipObj.transform.position = new Vector3(1.62f,70.4f,-81.96f);
        Invoke("despawnChip",.5f);
    }
    void endDialogues()
    {
        endCanvas.SetActive(true); 
    }
}
