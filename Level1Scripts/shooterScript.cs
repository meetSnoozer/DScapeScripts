using UnityEngine;

public class shooterScript : MonoBehaviour
{
    public GameObject arm;
    public Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void shoot()
    {
        animator.Play("CombinerArm",0,0.25f);
    }
}
