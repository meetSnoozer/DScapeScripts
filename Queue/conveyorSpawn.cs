using UnityEngine;
using System.Collections.Generic;
public class conveyorSpawn : MonoBehaviour
{
    public GameObject by,br,bg,bb,bp,engine;
    float tm = 1f;
    public bool canSpawn=true,clean=false;
    public int index=0;
    List<GameObject> blocks = new List<GameObject>();
    List<int> order = new List<int>{
    // 1: The Setup - Introduce 1 "broken" set (Green)
    
    // 2: The Double Clog - Managing 2 slots at once (Red and Blue)
    1,1,       // Red(2) -> Slot 1
    3,3,       // Blue(2) -> Slot 2
    1,1,1,     // Red(3) -> Finishes Red
    3,3,3,     // Blue(3) -> Finishes Blue
    2,2,2,2,2, // Green(5)
    0,0,0,0,0, // Yellow(5)
    4,4,4,4,4, // Purple(5)

    // 3: The Flow State - Rhythmic Alternating (Purple and Red)
    4,4,4,     // Purple(3) -> Slot 1
    2,2,2,2,2, // Green(5) -> Passes through
    4,4,       // Purple(2) -> Finishes Purple
    1,1,1,     // Red(3) -> Slot 1
    3,3,3,3,3, // Blue(5) -> Passes through
    1,1,       // Red(2) -> Finishes Red
    0,0,0,0,0, // Yellow(5)

    // 4: The Pressure Test - The "Triple Threat" (All 3 slots full)
    4,         // Purple(1) -> Slot 1
    1,         // Red(1)    -> Slot 2
    2,         // Green(1)  -> Slot 3 (CRITICAL: Slots are now 100% full)
    4,4,4,4,   // Purple(4) -> Clears Slot 1
    1,1,1,1,   // Red(4)    -> Clears Slot 2
    2,2,2,2,   // Green(4)  -> Clears Slot 3
    0,0,0,0,0, // Yellow(5)
    3,3,3,3,3, // Blue(5)
};
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        blocks.Add(by);
        blocks.Add(br);
        blocks.Add(bg);
        blocks.Add(bb);
        blocks.Add(bp);
    }

    // Update is called once per frame
    void Update()
    {
        tm -= Time.deltaTime;
        if (tm <= 0f&&canSpawn&&index<=130)
        {
            GameObject cube = Instantiate(blocks[order[index]],transform.position,Quaternion.identity);
            cube.name+=$"{index}";
            tm=1f;
            index++;
        }
        if (index >= 130)
        {
            clean=true;
        }
    }

}
