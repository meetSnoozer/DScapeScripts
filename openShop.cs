using UnityEngine;

public class openShop : MonoBehaviour
{
    public GameObject shop;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void opendShop()
    {
        shop.SetActive(true);
    }
    public void closeShop()
    {
        shop.SetActive(false);
    }
}
