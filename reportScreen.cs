using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;
public class reportScreen : MonoBehaviour
{
    public InputField reportedPlayerField;
    public Transform options,reportedPlayerSelection;
    public GameObject RecentTeams,roomPrefab;
    public string em="",uname="";
    List<string> teamNames = new List<string>();
    List<string> teamTimes = new List<string>();
    List<string> teamMails = new List<string>();
    List<string> teamStages = new List<string>();
    void Start(){
        //PlayerPrefs.SetString("teammates", "SampleName1*SampleName2*");
            string currentTeammates = PlayerPrefs.GetString("teammates", "");
            string currentTeamMails = PlayerPrefs.GetString("teamEmails", "");
            string currentTeamTimes = PlayerPrefs.GetString("teamTimes", "");
            string currentTeamStages = PlayerPrefs.GetString("teamStages", "");
            Debug.Log(currentTeamMails);
            Debug.Log(currentTeammates);
            Debug.Log(currentTeamTimes);
            Debug.Log(currentTeamStages);
            
           teamNames = currentTeammates.Split('*').ToList();
           teamTimes = currentTeamTimes.Split('*').ToList();
           teamMails = currentTeamMails.Split('*').ToList();
           teamStages = currentTeamStages.Split('*').ToList();
           if(teamMails.Count!=teamNames.Count){
                PlayerPrefs.DeleteKey("teammates");
                PlayerPrefs.DeleteKey("teamEmails");
                PlayerPrefs.DeleteKey("teamTimes");
                PlayerPrefs.DeleteKey("teamStages");
                teamNames=new List<string>();
                teamTimes=new List<string>();
                teamMails=new List<string>();
                teamStages=new List<string>();
           }
           foreach(string n in teamNames){
            Debug.Log(n);
           }
           
    }
    public void openPlayerReport()
    {
        options.GetChild(1).gameObject.SetActive(false);
        options.GetChild(0).gameObject.SetActive(true);
        updateReportedPlayerScreen();
    }
    public void openBugReport()
    {
        options.GetChild(1).gameObject.SetActive(true);
        options.GetChild(0).gameObject.SetActive(false);
    }
    public void closeReportScreen()
    {
        transform.gameObject.SetActive(false);
    }
    public void showRecent(){
        RecentTeams.SetActive(true);
    }
    public void hideTeams(){
        RecentTeams.SetActive(false);
    }
    /*
    private void AssignButton(Button btn, UnityAction action)
    {
        if (btn == null) return;
        
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(action);
    }
    */
    
    public void SetPlayerInfo(string email,string username){
        em = email;
        uname = username;
        reportedPlayerField.text = username;
    }
    void updateReportedPlayerScreen(){
        
        foreach (Transform child in reportedPlayerSelection)
    {
        Destroy(child.gameObject);
    }
    for(int i = 0;i<teamNames.Count-1;i++){
        Debug.Log(teamNames[i]);
        GameObject reportedPlayerObject = Instantiate(roomPrefab, reportedPlayerSelection);
        selectPlayer2Report repDetails = reportedPlayerObject.GetComponent<selectPlayer2Report>();
        repDetails.SetPlayerInfo(teamNames[i],teamMails[i],teamStages[i],teamTimes[i]);
    }
    }
}
