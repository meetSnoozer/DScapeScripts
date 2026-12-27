using UnityEngine;

public class chairCheck : MonoBehaviour
{
    public int val = 0;
    float radius = 1.5f;
    public LayerMask chairLayer;
    Color gizmoColor = new Color(0, 1, 0, 0.3f);
    void Update()
    {
        val = IsObjectInArea();
    }
   private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
    int IsObjectInArea()
    {

        Collider[] hitColliders = Physics.OverlapSphere(transform.position, radius, chairLayer);
        if (hitColliders.Length > 0)
        {
            for(int i = 0; i < hitColliders.Length; i++)
            {
                if (hitColliders[i].transform.name.Contains(transform.GetChild(0).name))
                {
                    return 1;
                }
            }
        }
        return 0;
    }
}
