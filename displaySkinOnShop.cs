using UnityEngine;
using UnityEngine.UI;
public class displaySkinOnShop : MonoBehaviour
{
    string skins = "";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        
    }

    // Update is called once per frame
    void Update()
    {
        skins = PlayerPrefs.GetString("skins");
        foreach(Transform skin in transform)
        {
            if (skins.Contains(skin.transform.name))
            {
                Button button = skin.transform.GetComponent<Button>();
                button.interactable=false;
                switch (skin.transform.name)
                {
                    case "Gangsta Scientist":
                        Image skinImage = skin.transform.GetChild(0).GetComponent<Image>();
                        skinImage.color = new Color(133f / 255f, 133f / 255f, 133f / 255f, 1f);
                        Image skinImage1 = skin.transform.GetChild(1).GetComponent<Image>();
                        skinImage1.color = new Color(133f / 255f, 133f / 255f, 133f / 255f, 1f);
                        break;
                    case "Detective":
                        Image skinImage2 = skin.transform.GetChild(0).GetComponent<Image>();
                        skinImage2.color = new Color(133f / 255f, 133f / 255f, 133f / 255f, 1f);
                        break;
                    case "Police":
                        Image skinImage3 = skin.transform.GetChild(0).GetComponent<Image>();
                        skinImage3.color = new Color(133f / 255f, 133f / 255f, 133f / 255f, 1f);
                        break;
                }
            }
        }
    }
}
