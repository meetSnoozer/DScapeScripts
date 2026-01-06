using UnityEngine;

public class ShootLaser : MonoBehaviour
{
    public Material material;
    laserSource laser;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Destroy(GameObject.Find("LaserBeam"));
        laser = new laserSource(transform.position,transform.forward,material);
    }
}
