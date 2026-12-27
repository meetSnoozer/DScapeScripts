using UnityEngine;

public class multiplayerLaserMove : MonoBehaviour
{
    public Transform respSpot;
    float speed;
    void Start(){
        string dif = PlayerPrefs.GetString("dif","");
        
        switch (dif)
        {
            case "Easy":
                speed = 5f;
                break;
            case "Normal":
                speed = 10f;
                break;
            case "Hard":
                speed = 15f;
                break;
            case "Impossible":
                speed = 30f;
                break;
            default:
                Debug.Log("Can't find dif value");
                break;
        }
    }
    void FixedUpdate(){
        Vector3 ps = transform.position;
        transform.position = new Vector3(ps.x,ps.y,ps.z-Time.deltaTime*speed);
    }
    void OnTriggerEnter(Collider other){
        if(other.transform.name.Contains("Despawn")){
            Destroy(this.gameObject);
        }
        if(other.transform.tag=="Player"){
            CharacterController controller = other.transform.GetComponent<CharacterController>();
            controller.enabled=false;
        other.transform.position = respSpot.position;
        controller.enabled=true;
        }
    }
}
