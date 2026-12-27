using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class introSceneScript : MonoBehaviour
{
    public Transform camObj;
    public Text dialogueTxt;
    
    [Header("Camera Move Settings")]
    public Vector3 target = new Vector3(114, 11.4f, -87f);
    public float transitionDuration = 2.0f;

    private float tm = 0f;
    private bool ot = false,finished = false;
    public GameObject LoadingScreen;
    public Image filler;
    void Update()
    {
        tm += Time.deltaTime;

        if (tm > 10f && !ot)
        {
            ot = true;
            zoomIn(); // Triggers dialogue text & camera movement after 5 seconds
        }
         if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            finished=true;
            load();
        }
        if(tm>15f && !finished){
            finished = true;
            load();
        }
    }

    public void zoomIn()
    {
        if (dialogueTxt != null)
        {
            dialogueTxt.text = "Objective: Catch up to him and destroy his plans.";
        }

        // Start smooth camera movement over time
        StartCoroutine(MoveCameraRoutine());
    }

    private IEnumerator MoveCameraRoutine()
    {
        if (camObj == null) yield break;

        Vector3 startPosition = camObj.position;
        float elapsedTime = 0f;

        while (elapsedTime < transitionDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / transitionDuration;

            // SmoothStep makes the start and end of the camera move feel less linear/abrupt
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            camObj.position = Vector3.Lerp(startPosition, target, smoothT);
            yield return null; // Wait for next frame
        }

        // Ensure exact final position
        camObj.position = target;
    }
    public void load()
    {
        StartCoroutine(AsyncLoader("ListLevel"));
    }
    IEnumerator AsyncLoader(string sc)
    {
        AsyncOperation loading = SceneManager.LoadSceneAsync(sc);
        LoadingScreen.SetActive(true);
        
        while (!loading.isDone)
        {
            float loadPercent = Mathf.Clamp01(loading.progress/0.9f);
            filler.fillAmount=loadPercent;
            yield return null;
        }
        LoadingScreen.SetActive(false);
        
    }
}