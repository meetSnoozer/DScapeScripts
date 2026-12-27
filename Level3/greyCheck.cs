using UnityEngine;
using System.Linq;
using System.Collections.Generic;
public class greyCheck : MonoBehaviour
{
    public bool allGrey=false;
    public int yel=0;
    public int count = 0;
    List<string> names=new List<string>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        count = 0;
        names = new List<string>();
        yel=0;
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, 3f);
        hitColliders = hitColliders
            .OrderBy(c => c.transform.position.y)
            .ToArray();
foreach (Collider hit in hitColliders)
{

    GameObject target = hit.gameObject;
            if (target.name.Contains("Grey")&&target.transform.tag=="ladder")
            {
                names.Add(target.name);
                statueBlocks statue = target.GetComponent<statueBlocks>();
                if (!statue.onHold)
                {
                    yel++;
                }
                
            }
    // Perform checks or actions on target
}
        if (yel == 4&&names[0]=="Grey Bottom"&&names[1]=="Grey Middle"&&names[2]=="Grey Chest"&&names[3]=="Grey Head")
        {
            allGrey=true;
        }
        if (names[0]=="Grey Bottom")
        {
            count++;
        }
        if (names[1]=="Grey Middle")
        {
            count++;
        }
        if (names[2]=="Grey Chest")
        {
            count++;
        }
        if (names[3]=="Grey Head")
        {
            count++;
        }
        
    }
}
