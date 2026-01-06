using UnityEngine;

public class ListShooter : MonoBehaviour
{
    public Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ListShoot()
    {
        animator.Play("Level2Arm",0,.25f);
    }
}
