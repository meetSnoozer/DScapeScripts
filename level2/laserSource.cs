using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Text.RegularExpressions;
public class laserSource : MonoBehaviour
{

    Vector3 pos,dir;
    GameObject laserObj;
    LineRenderer laser;
    List<Vector3> laserIndices = new List<Vector3>();
    public mParent parent;
    public string currentCombo = "";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public laserSource(Vector3 pos, Vector3 dir, Material mat)
    {
        this.laser = new LineRenderer();
        this.laserObj = new GameObject();
        this.laserObj.name = "LaserBeam";
        this.pos = pos;
        this.dir=dir;
        this.laser = this.laserObj.AddComponent(typeof(LineRenderer)) as LineRenderer;
        this.laser.startWidth=0.1f;
        this.laser.endWidth = 0.1f;
        this.laser.material = mat;
        this.laser.startColor = Color.red;
        this.laser.endColor=Color.red;
        castLaser(pos,dir,laser);
    }
    void castLaser(Vector3 pos,Vector3 dir, LineRenderer laser)
    {
        laserIndices.Add(pos);
        Ray ray = new Ray(pos,dir);
        RaycastHit hit;
        if(Physics.Raycast(ray,out hit, 30, 1))
        {
            checkObjectHit(hit,dir,laser);
        }
        else
        {
            laserIndices.Add(ray.GetPoint(30));
        }
        
        updateLaser();
        
    }
    void updateLaser()
    {
        int count = 0;
        laser.positionCount = laserIndices.Count;
        foreach(Vector3 ind in laserIndices)
        {
            laser.SetPosition(count,ind);
            count++;
        }
    }
    void checkObjectHit(RaycastHit obj, Vector3 direction, LineRenderer laser)
    {
        if (obj.transform.name.Contains("mirror"))
        {
            mirror mir = obj.transform.GetComponent<mirror>();
            mir.bounced=true;
            Vector3 pos = obj.point;
            Vector3 dir = Vector3.Reflect(direction, obj.normal);
            
            currentCombo +=obj.transform.name;
            int count = Regex.Matches(currentCombo, Regex.Escape(obj.transform.name), RegexOptions.IgnoreCase).Count;
            if (count>1)
            {
                laserIndices.Add(obj.point);
            updateLaser();
            }
            else
            {
                castLaser(pos,dir,laser);
            }
            
        }
        else if (obj.transform.name == "Receiver")
        {
            laserReceiver receiver = obj.transform.GetComponent<laserReceiver>();
            receiver.received = true;
            laserIndices.Add(obj.point);
            updateLaser();
            
        }
        else
        {
            laserIndices.Add(obj.point);
            updateLaser();
        }
    }
}
