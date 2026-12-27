using UnityEngine;

public class bri : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        // Use a standard for-loop to avoid foreach enumerator garbage
        int childCount = transform.childCount;

        for (int i = 0; i < childCount; i++)
        {
            Transform child = transform.GetChild(i);
            float offset = i + 1; // 1-based offset matching your logic

            // Position calculation
            child.position = transform.position + new Vector3(-6.5f * offset, 0f, 0f);

            // Fetch component safely
            mergeBox box = child.GetComponent<mergeBox>();
            if (box != null)
            {
                box.updateIndex(i); // i is equivalent to ((int)offset - 1)
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // CompareTag avoids string garbage allocation
        if (other.CompareTag("mergeBox"))
        {
            // Safely set kinematic or destroy rigidbody
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true; // Instantly stops physics calculations
                Destroy(rb);
            }

            other.transform.SetParent(transform);
        }
    }
}