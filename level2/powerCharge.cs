using UnityEngine;

public class powerCharge : MonoBehaviour
{
    public GameObject flashLight,wall;
    bool charged = false;
    public float charge=0f;
    float display=5f;
    float offset=0f;
    public level1Door1 door;
    public Animator anim;
    public level1Tutorial tutorial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.localScale = new Vector3(1f,.6f,.1f);
    }

    // Update is called once per frame
    void Update()
    {

        if (charge >= 0.7f&&!charged)
        {
            RenderSettings.ambientIntensity = 2f;
            door.powered=true;
            wall.SetActive(false);
            tutorial.FindObj();
            charged=true;
            flashLight.SetActive(false);
           // 
           //anim.Play("New Animation",0,.25f);
           //anim.SetBool("good",true);
        }
        transform.localScale = new Vector3(1f,.6f,.1f+charge);
        
    }
    public void chargeUp()
    {
        charge+=.24f;
            //offset+=.025f;
        transform.position=new Vector3(transform.position.x,transform.position.y,transform.position.z+.63f);
    }
}
