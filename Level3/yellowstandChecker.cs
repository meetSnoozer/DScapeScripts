using UnityEngine;
using System.Linq;
using System.Collections.Generic;
public class yellowstandChecker : MonoBehaviour
{
    public bool allYel=false;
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
        names = new List<string>();
        yel=0;
        count = 0;
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, 3f);
        hitColliders = hitColliders
            .OrderBy(c => c.transform.position.y)
            .ToArray();
foreach (Collider hit in hitColliders)
{

    GameObject target = hit.gameObject;
            if (target.name.Contains("Yellow")&&target.transform.tag=="ladder")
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
        if (yel == 4&&names[0]=="Yellow Bottom"&&names[1]=="Yellow Middle"&&names[2]=="Yellow Chest"&&names[3]=="Yellow Head")
        {
            allYel=true;
        }
        if (names[0]=="Yellow Bottom")
        {
            count++;
        }
        if (names[1]=="Yellow Middle")
        {
            count++;
        }
        if (names[2]=="Yellow Chest")
        {
            count++;
        }
        if (names[3]=="Yellow Head")
        {
            count++;
        }
    }
}
