using UnityEngine;
using UnityEngine.UI;

public class boxKeyParent : MonoBehaviour
{
    private string current = "0";
    private GameObject manager;
    private level1Tutorial tutorial;
    private int currentind = 0;
    private bool isDone = false;
    private Text errorTxt;
    private GameObject errorObject;

    void Start()
    {
        manager = GameObject.Find("GameStateManager");
        if (manager != null)
        {
            tutorial = manager.GetComponent<level1Tutorial>();
        }

        GameObject err = GameObject.Find("err");
        if (err != null && err.transform.childCount > 0)
        {
            errorObject = err.transform.GetChild(0).gameObject;
            if (errorObject.transform.childCount > 1)
            {
                errorTxt = errorObject.transform.GetChild(1).GetComponent<Text>();
            }
        }
    }

    void Update()
    {
        if (currentind == 5 && !isDone)
        {
            if (tutorial != null) tutorial.lockFixed();
            isDone = true;
        }
    }

    /*
    void OnCollisionEnter(Collision collision)
    {
        // Guard clause: Avoid crashes if object has no children
        if (collision.transform.childCount == 0) return;
        if (collision.transform.name == "red") return;

        string childName = collision.transform.GetChild(0).name;

        // Incorrect sequence condition
        if (childName != current)
        {
            if (errorObject != null && errorTxt != null)
            {
                errorObject.SetActive(true);
                errorTxt.text = "Error: Invalid Address (index does not follow the current sequence.)";
                
                // Cancel existing timer before starting a new one to prevent Invoke stacking
                CancelInvoke(nameof(killText));
                Invoke(nameof(killText), 2f);
            }
        }
        // Correct sequence condition
        else
        {
            collision.transform.SetParent(transform);
            collision.transform.name = "red";
            
            // Handle Rigidbody safely
            Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Destroy(rb); // Destroying it is sufficient; no need to set isKinematic afterward
            }

            collision.transform.localPosition = new Vector3(-.386f + (.2f * currentind), 3f, 0f);
            
            currentind++;
            current = currentind.ToString();
        }
    }
    */
void OnTriggerEnter(Collider other)
    {
        // Guard clause: Avoid crashes if object has no children
        if (other.transform.childCount == 0) return;
        if (other.transform.name == "red") return;

        string childName = other.transform.GetChild(0).name;

        // Incorrect sequence condition
        if (childName != current)
        {
            if (errorObject != null && errorTxt != null)
            {
                errorObject.SetActive(true);
                errorTxt.text = "Error: Invalid Address (index does not follow the current sequence.)";
                
                // Cancel existing timer before starting a new one to prevent Invoke stacking
                CancelInvoke(nameof(killText));
                Invoke(nameof(killText), 2f);
            }
        }
        // Correct sequence condition
        else
        {
            other.transform.SetParent(transform);
            other.transform.name = "red";
            
            // Handle Rigidbody safely
            Rigidbody rb = other.gameObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Destroy(rb); // Destroying it is sufficient; no need to set isKinematic afterward
            }

            other.transform.localPosition = new Vector3(-.386f + (.2f * currentind), 3f, 0f);
            
            currentind++;
            tutorial.progressIndicator(1f,.2f);
            current = currentind.ToString();
        }
    }
    void killText()
    {
        if (errorObject != null) errorObject.SetActive(false);
        if (errorTxt != null) errorTxt.text = "";
    }
}