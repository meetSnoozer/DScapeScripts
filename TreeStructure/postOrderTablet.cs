using UnityEngine;

public class postOrderTablet : MonoBehaviour
{
    
    public void activateChild(int ind)
    {
        transform.GetChild(ind).gameObject.SetActive(true);
    }
}
