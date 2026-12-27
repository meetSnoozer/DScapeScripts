using UnityEngine;
using UnityEngine.UI;
public class laserReceiver : MonoBehaviour
{
    public ShootLaser laser;
    public level1Tutorial tutorial;
    public mParent parent;
    public bool received = false;
    int phase =0;
    public Animator ani1,ani2,ani3,ani4;
    Renderer renderer;
    public GameObject check;
    public Text score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        renderer = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (phase == 2 && parent.val<8)
        {
            received = false;
        }
        if (received)
        {
            renderer.material.color = Color.green;
        }
        else
        {
            renderer.material.color = Color.grey;
        }
        
        
    }
    public void claim()
    {
        if (phase == 0 && received)
        {
            phase=1;
            ani1.Play("bat1",0,.25f);
             ani2.Play("New Animation",0,.25f);
            laser.bouncesRemaining=2;
            parent.maxBounce=2;
            //ani2.Play("New Animation",0,.25f);
            //ani3.Play("bat3",0,.25f);
            score.text = "1/2";
            tutorial.mirrorReset();
            received=false;
        }
        if (phase == 1 && received)
        {
            phase=2;
           
            ani3.Play("bat3",0,.25f);
            ani4.Play("New Animation",0,.25f);
            parent.vec=true;
            received=false;
            score.text = "";
            check.SetActive(true);
        }
        if (phase == 2 && received)
        {
            phase=3;
            ani4.Play("New Animation",0,.25f);
            received=false;
        }
    }
}
