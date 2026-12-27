using UnityEngine;
using UnityEngine.UI;

public class selectPlayer2Report : MonoBehaviour
{
    GameObject reportObj;
    reportScreen reports;
    public Text PlayerName,StageName,TimeST;
    private string username="sampleName",email="sample@email.com";
    void Start()
    {
        reportObj = GameObject.Find("Reports");
        reports = reportObj.GetComponent<reportScreen>();
    }
    public void SetPlayerInfo(string uname,string em,string stg,string tmt){
        username = uname;
        email = em;
        PlayerName.text = uname;
        StageName.text = stg;
        TimeST.text = tmt;
    }
    // Update is called once per frame
    public void OnSelect(){
        reports.SetPlayerInfo(email,username);
        reports.hideTeams();
    }
    void Update()
    {
        
    }
}
