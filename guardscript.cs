using UnityEngine;
using UnityEngine.AI;
public class guardscript : MonoBehaviour
{
    NavMeshAgent nav;
    bool onStartRoute = true;
    public GameObject route1, route2;
    Vector3 route1pos, route2pos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nav = GetComponent<UnityEngine.AI.NavMeshAgent>();
        route1pos = route1.transform.position;
        route2pos = route2.transform.position;
        route1pos.y = transform.position.y;
        route2pos.y = transform.position.y;

    }

    // Update is called once per frame
    void Update()
    {normalRouting();
        checkRoute();
        
        
    }
    void normalRouting(){
        if(onStartRoute){

            nav.SetDestination(route1pos);
        }
        else
        {
            nav.SetDestination(route2pos);
        }
    }
    void checkRoute(){
        if(onStartRoute && Vector3.Distance(transform.position,route1pos)<=1.5f){
            
            onStartRoute=false;

        }
        if(!onStartRoute && Vector3.Distance(transform.position,route2pos)<=1.5f){
            onStartRoute=true;
    
        }
    }
}
