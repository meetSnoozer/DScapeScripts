using UnityEngine;
using System.Collections; // Required for Coroutines

public class checkItem : MonoBehaviour
{
    public conveyorHandle handle;
    public conveyorSpawn spawner;
    public GameObject slotParent;
    string current = "",log="";
    public bool match = true;
    void Update()
    {
        if (match)
        {
            handle.moveObjects();
        }
        if (!match)
        {
            handle.stopMove();
        }
    }
    void OnTriggerStay(Collider other)
    {   
        if (other.CompareTag("cube"))
        {
            string colorName = GetColorName(other.name);
            Transform targetBasket = FindMatchingBasket(colorName);

            if (targetBasket != null)
            {
                //handle.moveObjects();
                move(other.transform, targetBasket);
                match=true;
            }
            else
            {
                match=false;
            }
        }

    }
    void OnTriggerExit(Collider other)
    {
        match=true;
    }
    void move(Transform block, Transform basket)
    {
        if (block.name != current)
        {
            checkBasket bk = basket.GetChild(1).gameObject.GetComponent<checkBasket>();
            bk.updateGarbage();
            current=block.name;
        }
        if (block != null)
    {
        block.SetParent(basket);

Rigidbody rb = block.GetComponent<Rigidbody>();
Collider col = block.GetComponent<Collider>();
        rb.isKinematic = false; 
        rb.useGravity = true;
        col.isTrigger=true;
        spawner.canSpawn = true;
    }
    }
    /*
    IEnumerator MoveToTarget(Transform block, Transform basket)
{
        if (block.name != current)
        {
            checkBasket bk = basket.GetChild(1).gameObject.GetComponent<checkBasket>();
            bk.updateGarbage();
            current=block.name;
        }
    Rigidbody rb = block.GetComponent<Rigidbody>();
    
    // 1. Preparation
    rb.useGravity = false;
    rb.isKinematic = true; 
    Transform targetPoint = basket.GetChild(1);
    float speed = 25f;

    // 2. The Flight
    while (block != null && Vector3.Distance(block.position, targetPoint.position) > 0.1f)
    {
        block.position = Vector3.MoveTowards(block.position, targetPoint.position, speed * Time.deltaTime);
        yield return null; 
    }

    // 3. The Arrival Logic
    if (block != null)
    {
        block.SetParent(basket);
        block.position = targetPoint.position; 
        
        // Re-enable physics so it can settle and collide inside the basket
        rb.isKinematic = false; 
        rb.useGravity = true;

        // --- THE FIX: MANUALLY TRIGGER THE BASKET ---
        // If your basket has a script that counts blocks, call it here!
        // Example: basket.GetComponent<BasketCounter>().AddBlock();
        
        // Let the spawner know the path is clear
        spawner.canSpawn = true;
    }
}
    */
    

    // --- Keep your existing FindMatchingBasket and GetColorName helpers ---
    private Transform FindMatchingBasket(string color)
    {
        foreach (Transform slot in slotParent.transform)
        {
            if (slot.childCount > 0)
            {
                Transform basket = slot.GetChild(0);
                if (basket.name.Contains(color)) return basket;
            }
        }
        return null;
    }

    private string GetColorName(string name) 
    {
        if (name.Contains("Yellow")) return "Yellow";
        if (name.Contains("Red"))    return "Red";
        if (name.Contains("Green"))  return "Green";
        if (name.Contains("Blue"))   return "Blue";
        if (name.Contains("Purple")) return "Purple";
        return "";
    }
}