using UnityEngine;

public class logIndicators : MonoBehaviour
{
    public GameObject credentials, unverified, alreadyExist,welcomeTxt,signUpTxt,suspended,deleted;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void hideCredentialError()
    {
        credentials.SetActive(false);
    }
    public void hideUnverifiedError()
    {
        unverified.SetActive(false);
    }
    public void hideExistError()
    {
        alreadyExist.SetActive(false);
    }
    public void hideWelcomeTxt()
    {
        welcomeTxt.SetActive(false);
    }
    public void hideSignUpSuccess()
    {
        signUpTxt.SetActive(false);
    }
    public void hideSuspended(){
        suspended.SetActive(false);
    }
    public void hideDeleted(){
        deleted.SetActive(false);
    }
    
}
