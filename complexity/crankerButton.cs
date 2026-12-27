using UnityEngine;

public class crankerButton : MonoBehaviour
{public GameObject refWheel,gearSlot;
public GameObject b1,b2,b3,b4;
public crankerButton other;
public blkManager mng;
public int val = 0,spd=1;
public float cd = 0f;

bool moving = false;

float startX;
float endX;
float t = 0f;
void Start()
    {
    }
public void WheelRotation()
{
    if (cd > 0f) return;

    startX = val * 30f;

    if (transform.name == "Right")
    {
        val--;
        other.val--;

        cd = 1f;
        other.cd = 1f;

        endX = val * 30f;
        t = 0f;
        moving = true;
        if(gearSlot.transform.GetChild(0)==null){return;}
            if (spd == 1)
            {
                spd=12;
                other.spd=12;
            }
            else
            {
                spd--;
                other.spd--;
            }
    }
    
    if (transform.name == "Left")
    {
        val++;
        other.val++;

        cd = 1f;
        other.cd = 1f;

        endX = val * 30f;
        t = 0f;
        moving = true;
        if(gearSlot.transform.GetChild(0)==null){return;}
            if (spd == 12)
            {
                spd=1;
                other.spd=1;
            }
            else
            {
                spd++;
                other.spd++;
            }
    }
    
    mng.adjustSpeed(spd);
}
void Update()
{
    if (cd > 0f)
        cd -= Time.deltaTime;

    if (moving)
    {
        t += Time.deltaTime / 1f; // 1 second rotation

        float xx = Mathf.Lerp(startX, endX, t);
        refWheel.transform.rotation = Quaternion.Euler(
            xx,
            90f,
            90f
        );
            if (gearSlot.transform.childCount != 0)
            {
                gearSlot.transform.rotation = Quaternion.Euler(
            0f,
            0f,
            xx
        );
            }
        
        if (t >= 1f)
        {
            moving = false;
            t = 0f;
        }
    }
}
}
