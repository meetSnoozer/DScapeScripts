using UnityEngine;
using UnityEngine.UI;

public class ProfileManager : MonoBehaviour
{
    public Text l1percent,l2percent,l3percent,l4percent,l5percent,l1status,l2status,l3status,l4status,l5status;
    public Text l1Time,l2Time,l3Time,l4Time,l5Time;
    
    public Transform skinList,icons;
    public GameObject achievementScreen,iconSelector;
    string skins="";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int lev = int.Parse(PlayerPrefs.GetString("highestLevel","0"));
        int l1progress = PlayerPrefs.GetInt("level1progress",0);
        int l2progress = PlayerPrefs.GetInt("level2progress",0);
        int l3progress = PlayerPrefs.GetInt("level3progress",0);
        int l4progress = PlayerPrefs.GetInt("level5progress",0);
        int l5progress = PlayerPrefs.GetInt("level4progress",0);
        float l1Timef = PlayerPrefs.GetFloat("l1Score",0);
        float l2Timef = PlayerPrefs.GetFloat("l2Score",0);
        float l3Timef = PlayerPrefs.GetFloat("l3Score",0);
        float l4Timef = PlayerPrefs.GetFloat("l4Score",0);
        float l5Timef = PlayerPrefs.GetFloat("l5Score",0);
        float l1 = l1progress/4f*100f;
        float l2 = l2progress/3f*100f;
        float l3 = l3progress/3f*100f;
        float l4 = l3progress/5f*100f;
        float l5 = l3progress/3f*100f;
        l1percent.text =  string.Format("Progress: {0}%", (int)l1);
        l2percent.text =  string.Format("Progress: {0}%", (int)l2);
        l3percent.text =  string.Format("Progress: {0}%", (int)l3);
        l4percent.text =  string.Format("Progress: {0}%", (int)l4);
        l5percent.text =  string.Format("Progress: {0}%", (int)l5);
        l1status.text = lev>0 ? "Status: Complete" : "Status: Incomplete";
        l2status.text = lev>1 ? "Status: Complete" : "Status: Incomplete";
        l3status.text = lev>2 ? "Status: Complete" : "Status: Incomplete";
        l4status.text = lev>3 ? "Status: Complete" : "Status: Incomplete";
        l5status.text = lev>4 ? "Status: Complete" : "Status: Incomplete";
        l1Time.text = l1Timef==0f ? "Best Time: None" : $"Best Time: {(int)Mathf.Floor(l1Timef/60)}:{(int)(l1Timef%60f):D2}";
        l2Time.text = l2Timef==0f ? "Best Time: None" : $"Best Time: {(int)Mathf.Floor(l2Timef/60)}:{(int)(l2Timef%60f):D2}";
        l3Time.text = l3Timef==0f ? "Best Time: None" : $"Best Time: {(int)Mathf.Floor(l3Timef/60)}:{(int)(l3Timef%60f):D2}";
        l4Time.text = l4Timef==0f ? "Best Time: None" : $"Best Time: {(int)Mathf.Floor(l4Timef/60)}:{(int)(l4Timef%60f):D2}";
        l5Time.text = l5Timef==0f ? "Best Time: None" : $"Best Time: {(int)Mathf.Floor(l5Timef/60)}:{(int)(l5Timef%60f):D2}";
        skins = PlayerPrefs.GetString("skins");
        foreach(Transform skin in skinList)
        {
            if(skin.transform.name=="Normal"){
                continue;
            }
            if (!skins.Contains(skin.transform.name))
            {
                Image myImage = skin.GetChild(1).GetComponent<Image>();
                Button btn = skin.GetChild(1).GetComponent<Button>();

        // Set color using RGB (values are 0 to 1)
        // 0.2f is a nice, deep dark gray
                //myImage.color = new Color(0.2f, 0.2f, 0.2f);
                btn.interactable = false;
            }
        }
        int cIndex = PlayerPrefs.GetInt("currentIcon",0);
        initDisplay(cIndex);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void showAchievements()
    {
        achievementScreen.SetActive(true);
    }
    public void redirect2PlayerPage()
    {
        Application.OpenURL("https://dlpage-e807c.web.app/pages/user-page.html");
    }
    public void openSelector(){
        iconSelector.SetActive(true);
    }
    public void closeSelector(){
        iconSelector.SetActive(false);
    }
    void initDisplay(int ind){
        foreach(Transform child in icons){
            child.gameObject.SetActive(false);
        }
        icons.GetChild(ind).gameObject.SetActive(true);
    }
}
