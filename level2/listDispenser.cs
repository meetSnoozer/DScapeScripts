using UnityEngine;

public class listDispenser : MonoBehaviour
{
    public GameObject intBlock, charBlock, boolBlock, stringBlock,spawner;
    int iblock=4,cblock=4,bblock=0,sblock=5,iter=0,counter=0;
    GameObject[] intblocks,charBlocks,boolBlocks,stringBlocks;
    public yellowCharge yellow;
    public whiteCharge white;
    public redCharge red;
    public blueCharge blue;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instantiate(intBlock,spawner.transform.position,Quaternion.identity);
        iter=1;
    }

    // Update is called once per frame
    void Update()
    {
        boolBlocks=GameObject.FindGameObjectsWithTag("boolBlock");
        charBlocks=GameObject.FindGameObjectsWithTag("charBlock");
        intblocks=GameObject.FindGameObjectsWithTag("intBlock");
        stringBlocks=GameObject.FindGameObjectsWithTag("stringBlock");
        counter = boolBlocks.Length+charBlocks.Length+intblocks.Length+stringBlocks.Length;
        if (counter == 0)
        {
            dispenseBlock();
        }
    }
    public void Reset()
    {
        iblock=4;
        cblock=4;
        sblock=5;
        blue.count=0;
        red.count=0;
        white.count=0;
        yellow.count=0;
        blue.turnedOn=false;
        red.turnedOn=false;
        white.turnedOn=false;
        yellow.turnedOn=false;
    }
    public void dispenseBlock()
    {
        if (iter == 0 && iblock!=0)
        {
            Instantiate(intBlock,spawner.transform.position,Quaternion.identity);
            if (cblock == 0)
            {
                iter=3;
            }
            else
            {
                iter=1;
            }
            iblock--;
        }
        else if (iter == 1 && cblock!=0)
        {
            Instantiate(charBlock,spawner.transform.position,Quaternion.identity);
            if (bblock == 0)
            {
                iter=3;
            }
            else
            {
                iter=2;
            }
            cblock--;
        }
        else if (iter == 2 && bblock!=0)
        {
            Instantiate(boolBlock,spawner.transform.position,Quaternion.identity);
            iter=3;
            bblock--;
        }
        else if (iter == 3 && sblock!=0)
        {
            Instantiate(stringBlock,spawner.transform.position,Quaternion.identity);
            iter=0;
            sblock--;
        }
        
    }
}
