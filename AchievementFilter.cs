using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
public class AchievementFilter : MonoBehaviour
{
    string accountAchievements = "Size MattersAddress Me Correctly";
    public Transform achievementList;
    public GameObject claimPage,claimNotif,majorButton,minorButton;
    public Text achievementLabel, achievementDescription;
    string claimedRewards = "",currentSelected="";
    Dictionary<string, string> myMap = new Dictionary<string, string>()
    {
        { "Off By One", "Complete the list index puzzle in level 1." },
        { "Size Matters", "Complete the list size puzzle in level 1." },
        { "Address Me Correctly", "Complete the index based access/manipulation in level 1." },
        { "Shift Happens", "Complete the insertion sort puzzle in level 1." },
        { "Direct Access", "Complete level 1 without using the mechanics screen." },
        { "Top Heavy", "Remove the blocking stone blocks." },
        { "Leaning Tower of Logic", "Complete the Hanoi Tower Puzzle." },
        { "Push It To The Limit", "Get the key out of the clogged tube." },
        { "Altar Gorithm", "Arrange the colored statue in the correct order." },
        { "First Come, First Served", "Take out all the debris in the conveyor belt." },
        { "Right of Way", "Remove the cars blocking the train." },
        { "Queued to Perfection", "Build the bridge by queue-ing the parts in correct order." },
        { "ChuChu", "Ride the train towards the bridge" },
        { "Tomb Raider", "Find the cat idol in the hidden tombs." },

        { "Completely One-Sided", "Complete the skewed tree puzzle." },
        { "Root Privilege", "Complete the Pre-Order Traversal puzzle." },
        { "Saving the Root for Last", "Finish the Post-Order chairs puzzle." },
        { "Left Behind", "Finish the In-Order tile puzzle." },
        { "Resonant Frequency", "Complete the frequency wave puzzle on the temple." },
        { "Trading RAM for Tears", "Complete the memory complexity puzzle." },
        { "One Step at a Time", "Complete the Quick Sort puzzle." },
        { "Dynamic Duo Allocation", "Finish the List Stage in Multiplayer Mode." },
        { "Push, Pop, Partner", "Finish the Stack Stage in Multiplayer Mode." },
        { "After You", "Finish the Queue Stage in Multiplayer Mode." },
        { "Branching Out Together", "Finish the Tree Stage in Multiplayer Mode." },
        { "Parallel Processing", "Finish the Complexity Stage in Multiplayer Mode." },
    };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        claimedRewards = PlayerPrefs.GetString("claimed","");
        accountAchievements = PlayerPrefs.GetString("achievements","");
        Debug.Log(accountAchievements);
        Debug.Log(claimedRewards);
        /*
        foreach(Transform achievement in achievementList)
        {
            if (!accountAchievements.Contains(achievement.name))
            {
                Button achButton = achievement.transform.GetComponent<Button>();
                achButton.interactable=false;
            }
        }
        */
        foreach(Transform achievement in achievementList)
        {
            if (!accountAchievements.Contains(achievement.name))
            {
                Image achButtonImg = achievement.GetComponent<Image>();
                achButtonImg.color = new Color(133f / 255f, 133f / 255f, 133f / 255f, 1f);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void showClaims()
    {
        GameObject obj = EventSystem.current.currentSelectedGameObject;
        Debug.Log(obj.name);
        
         if(obj.name=="Hidden Gem"||obj.name=="Direct Access")
        {
            majorButton.SetActive(true);
            minorButton.SetActive(false);
            Button majorButtonClk = majorButton.GetComponent<Button>();
            Button minorButtonClk = minorButton.GetComponent<Button>();
            majorButtonClk.interactable=true;
            minorButtonClk.interactable=true;
        }
        else
        {
            majorButton.SetActive(false);
            minorButton.SetActive(true);
            Button majorButtonClk = majorButton.GetComponent<Button>();
            Button minorButtonClk = minorButton.GetComponent<Button>();
            majorButtonClk.interactable=true;
            minorButtonClk.interactable=true;
        }
        if (claimedRewards.Contains(obj.name)||!accountAchievements.Contains(obj.name))
        {
            majorButton.SetActive(true);
            minorButton.SetActive(false);
            Button majorButtonClk = majorButton.GetComponent<Button>();
            Button minorButtonClk = minorButton.GetComponent<Button>();
            majorButtonClk.interactable=false;
            minorButtonClk.interactable=false;
            
        }
        currentSelected = obj.name;
        achievementLabel.text=obj.name;
        achievementDescription.text = myMap[obj.name];
        claimPage.SetActive(true);
        
    }
    public void hideClaims()
    {
        claimPage.SetActive(false);
    }
    public void claim()
    {
        GameObject obj = EventSystem.current.currentSelectedGameObject;
        Button claimButton = obj.GetComponent<Button>();
        claimedRewards+=currentSelected;
        PlayerPrefs.SetString("claimed",claimedRewards);
        claimButton.interactable=false;
        showClaimNotif();
    }
    public void hideClaimNotif()
    {
        claimNotif.SetActive(false);
    }
    public void showClaimNotif()
    {
        claimNotif.SetActive(true);
    }
    
}
