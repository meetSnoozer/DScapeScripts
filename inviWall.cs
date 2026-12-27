using UnityEngine;
using System.Collections.Generic;

public class inviWall : MonoBehaviour
{
    public Transform target;
    public LayerMask ignoreLayers; // Assign in Inspector (e.g., set to ignore 'uuii')
    
    private Transform obstraction;
    private List<Transform> obstractedList = new List<Transform>();

    void LateUpdate()
    {
        seeThrough();
    }

    void seeThrough()
    {
        if (target == null) return;

        RaycastHit hit;
        Vector3 direction = target.position - transform.position;

        // ~ignoreLayers flips the mask bitwise
        if (Physics.Raycast(transform.position, direction, out hit, 10f, ~ignoreLayers))
        {
            if (!hit.collider.CompareTag("Player"))
            {
                obstraction = hit.transform;

                // Only set and add if it's NOT already in our list (prevents duplicate spam!)
                if (!obstractedList.Contains(obstraction))
                {
                    MeshRenderer renderer = obstraction.GetComponent<MeshRenderer>();
                    if (renderer != null)
                    {
                        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
                        obstractedList.Add(obstraction);
                    }
                }
            }
            else
            {
                // Restore shadow mode for all hidden objects
                for (int i = 0; i < obstractedList.Count; i++)
                {
                    if (obstractedList[i] != null)
                    {
                        MeshRenderer renderer = obstractedList[i].GetComponent<MeshRenderer>();
                        if (renderer != null)
                        {
                            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                        }
                    }
                }

                // Clear the list without creating a new object (No Memory Leak!)
                obstractedList.Clear();
            }
        }
    }
}