using UnityEngine;
using TMPro;

public class cannonScript : MonoBehaviour
{
    int randomNumber;
    float timer = 0f;
    bool isFiring = true; // Tracks whether lasers are currently active or on break
    public TextMeshPro indicatorTxt;

    [Header("Timing Settings")]
    public float fireDuration = 1.5f;   // How long the lasers stay extended/shooting
    public float safeDuration = 2.5f;   // How long the lasers stay off (retracted)
    
    [Header("Laser Speed")]
    public float laserSpeed = 50f;
    string dif;

    void Start()
    {
        dif = PlayerPrefs.GetString("dif","");
        randomNumber = Random.Range(0, 8);
        if (indicatorTxt != null)
        {
            indicatorTxt.text = $"{randomNumber}";
        }
        switch (dif)
        {
            case "Easy":
                fireDuration = 2f;
                safeDuration = 5f;
                laserSpeed = 30f;
                break;
            case "Normal":
                fireDuration = 2f;
                safeDuration = 4f;
                laserSpeed = 40f;
                break;
            case "Hard":
                fireDuration = 1.5f;
                safeDuration = 2.5f;
                laserSpeed = 50f;
                break;
            case "Impossible":
                fireDuration = 1f;
                safeDuration = 1.5f;
                laserSpeed = 60f;
                break;
            default:
                Debug.Log("Can't find dif value");
                break;
        }
        Debug.Log(dif);
    }

    void Update()
    {
        // Countdown timer
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            // Flip the state (if it was firing, now it goes safe; if safe, pick a new lane and fire)
            isFiring = !isFiring;

            if (isFiring)
            {
                // When starting a new shot, pick a brand new random safe lane!
                timer = fireDuration; // Lasers stay up for fireDuration
            }
            else
            {
                timer = safeDuration; // Lasers stay down/off for safeDuration
                
                // Store the old number to compare against
                int previousNumber = randomNumber;

                // Keep picking a new random number until it's different from the previous one
                do
                {
                    randomNumber = Random.Range(0, 8);
                } 
                while (randomNumber == previousNumber);

                if (indicatorTxt != null)
                {
                    indicatorTxt.text = $"{randomNumber}";
                }
            }
        }

        // Animate lasers based on current phase
        AnimateLasers(randomNumber, isFiring);
    }

    void AnimateLasers(int safeNum, bool firingActive)
    {
        int counter = 0;

        foreach (Transform child in transform)
        {
            Transform laserBeam = child.GetChild(0);

            float targetScaleY;
            float targetPosY;

            if (firingActive)
            {
                // Normal firing rules: safe lane shrinks, others extend
                targetScaleY = (counter == safeNum) ? 0.1f : 16f;
                targetPosY   = (counter == safeNum) ? 0f   : 16f;
            }
            else
            {
                // Safe break period: ALL lasers drop down/turn off
                targetScaleY = 0.1f;
                targetPosY   = 0f;
            }

            // Smooth scale transition
            Vector3 currentScale = laserBeam.localScale;
            currentScale.y = Mathf.MoveTowards(currentScale.y, targetScaleY, laserSpeed * Time.deltaTime);
            laserBeam.localScale = currentScale;

            // Smooth position transition
            Vector3 currentPos = laserBeam.localPosition;
            currentPos.y = Mathf.MoveTowards(currentPos.y, targetPosY, laserSpeed * Time.deltaTime);
            laserBeam.localPosition = currentPos;

            counter++;
        }
    }
}