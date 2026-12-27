using UnityEngine;

public class hanoiAnchor : MonoBehaviour
{
    public GameObject block1,block2,block3,block4,block5,block6,block7,block8,block9,block10,block11,block12;
    Vector3 pos1,pos2,pos3,pos4,pos5,pos6,pos7,pos8,pos9,pos10,pos11,pos12;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pos1 = block1.transform.localPosition;
        pos2 = block2.transform.localPosition;
        pos3 = block3.transform.localPosition;
        pos4 = block4.transform.localPosition;
        pos5 = block5.transform.localPosition;
        pos6 = block6.transform.localPosition;
        pos7 = block7.transform.localPosition;
        pos8 = block8.transform.localPosition;
        pos9 = block9.transform.localPosition;
        pos10 = block10.transform.localPosition;
        pos11 = block11.transform.localPosition;
        pos12 = block12.transform.localPosition;
        
    }

    // Update is called once per frame
    void Update()
    {
        float pos1X = block1.transform.localPosition.x- pos1.x;
        float pos4X = block4.transform.localPosition.x- pos4.x; 
        
        block2.transform.localPosition = new Vector3(pos2.x-pos1X,block1.transform.localPosition.y,block1.transform.localPosition.z);
        block3.transform.localPosition = new Vector3(pos3.x-pos4X,block4.transform.localPosition.y,block4.transform.localPosition.z);

        float pos5X = block5.transform.localPosition.x- pos5.x;
        float pos8X = block8.transform.localPosition.x- pos8.x; 
        
        block6.transform.localPosition = new Vector3(pos6.x-pos5X,block5.transform.localPosition.y,block5.transform.localPosition.z);
        block7.transform.localPosition = new Vector3(pos7.x-pos8X,block8.transform.localPosition.y,block8.transform.localPosition.z);

        float pos9X = block9.transform.localPosition.x- pos9.x;
        float pos12X = block12.transform.localPosition.x- pos12.x; 
        
        block10.transform.localPosition = new Vector3(pos10.x-pos9X,block9.transform.localPosition.y,block9.transform.localPosition.z);
        block11.transform.localPosition = new Vector3(pos11.x-pos12X,block12.transform.localPosition.y,block12.transform.localPosition.z);
    }
}
