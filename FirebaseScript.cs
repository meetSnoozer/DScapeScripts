using UnityEngine;
using UnityEngine.UI;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using Firebase.Extensions;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using System.Linq;

public class FirebaseScript : MonoBehaviour
{
    public int coins;
    public List<string> skins = new List<string>();
    public List<string> achievementList = new List<string>();
    List<float> bTimes = new List<float>();
    public Text coinTxt;
    public Transform skinSelect;
    string email = "";
    string uname = "";
    string skinList = "";
    string claimedRewards = "";
    string accStatus = "";
    int highestLvl = 0;
    float tmt = 5f;
    int iconIndex=0;
    public InputField LoginEmail;
    public InputField LoginPassword;
    public InputField SignUpEmail;
    public InputField SignUpPassword;
    public InputField SignUpUsername, reportedPlayer, playerReportDescription, bugReport;
    bool viewLoginPassword = false, viewSignUpPassword = false, logged;
    public reportScreen reportScript;
    // True only after this account's data has been successfully loaded from Firestore.
    // Nothing is allowed to write to the cloud until this is true.
    bool dataLoaded = false;
    bool loadFailed = false;

    public GameObject credentials, unverified, alreadyExist, welcomeTxt, signUpTxt, LogOutNotifScreen, reportINC, report10q,suspended,deleted;
    public TMP_Text greetingsTxt;
    public TMP_Dropdown reportReasonDropdown;
    FirebaseFirestore db;
    FirebaseAuth auth;
    public GameObject accountChoices, SignUpForm, profile, loginForm;
    public Text unameDisplay;

    private const string PlayersCollection = "DataScapePlayerBase";

    private void Awake()
    {
        coins = PlayerPrefs.GetInt("coins", 0);
        uname = PlayerPrefs.GetString("username", "");
        email = PlayerPrefs.GetString("email", "");
        // FIX: status is never stored locally, it always comes from the cloud.
        accStatus = "";
        claimedRewards = PlayerPrefs.GetString("claimed", "");
        iconIndex = PlayerPrefs.GetInt("currentIcon",0);
        if (unameDisplay != null) unameDisplay.text = "Username: " + uname;

        RefreshBTimesFromPrefs();

        logged = !string.IsNullOrEmpty(uname);
        StartCoroutine(InitializeFirebase());
        Invoke("printEmailUsername", 5f);
    }

    private static string NormalizeEmail(string raw)
    {
        return string.IsNullOrEmpty(raw) ? "" : raw.Trim().ToLowerInvariant();
    }
    public void updateIcon(int ind){
        iconIndex = ind;
        SaveToCloud();
    }
    private void RefreshBTimesFromPrefs()
    {
        string finLevels = PlayerPrefs.GetString("finishedLevels", "");
        bTimes.Clear();
        bTimes.Add(PlayerPrefs.GetFloat("l1Score", 0f));
        bTimes.Add(PlayerPrefs.GetFloat("l2Score", 0f));
        bTimes.Add(PlayerPrefs.GetFloat("l3Score", 0f));
        bTimes.Add(PlayerPrefs.GetFloat("l4Score", 0f));
        bTimes.Add(PlayerPrefs.GetFloat("l5Score", 0f));
        bTimes.Add(PlayerPrefs.GetFloat("multiplayer1Score", 0f));
        bTimes.Add(PlayerPrefs.GetFloat("multiplayer2Score", 0f));
        bTimes.Add(PlayerPrefs.GetFloat("multiplayer3Score", 0f));
        bTimes.Add(PlayerPrefs.GetFloat("multiplayer4Score", 0f));
        bTimes.Add(PlayerPrefs.GetFloat("multiplayer5Score", 0f));

        if (bTimes[5] > 1f && !finLevels.Contains("m1"))
        {
            finLevels += "m1";
        }
        if (bTimes[6] > 1f && !finLevels.Contains("m2"))
        {
            finLevels += "m2";
        }
        if (bTimes[7] > 1f && !finLevels.Contains("m3"))
        {
            finLevels += "m3";
        }
        if (bTimes[8] > 1f && !finLevels.Contains("m4"))
        {
            finLevels += "m4";
        }
        if (bTimes[9] > 1f && !finLevels.Contains("m5"))
        {
            finLevels += "m5";
        }
        PlayerPrefs.SetString("finishedLevels", finLevels);
        PlayerPrefs.Save();
    }

    // Wipes every piece of per-account state, both in memory and in PlayerPrefs,
    // so one account's data can never leak into another account.
    private void ResetLocalState()
    {
        PlayerPrefs.DeleteKey("username");
        PlayerPrefs.DeleteKey("email");
        PlayerPrefs.DeleteKey("skins");
        PlayerPrefs.DeleteKey("achievements");
        PlayerPrefs.DeleteKey("pastAchievements");
        PlayerPrefs.DeleteKey("claimed");
        PlayerPrefs.DeleteKey("favSkin");
        PlayerPrefs.SetInt("coins", 0);
        PlayerPrefs.DeleteKey("finishedLevels");
        for (int i = 1; i <= 5; i++)
        {
            PlayerPrefs.DeleteKey("l" + i + "Score");
            PlayerPrefs.DeleteKey("multiplayer" + i + "Score");
        }
        PlayerPrefs.Save();

        uname = "";
        email = "";
        accStatus = ""; // FIX: previous account's status must not carry over
        coins = 0;
        highestLvl = 0;
        skins = new List<string>();
        achievementList = new List<string>();
        claimedRewards = "";
        skinList = "";
        bTimes.Clear();
        dataLoaded = false;
        loadFailed = false;
        logged = false;
    }

    private IEnumerator InitializeFirebase()
    {
        var dependencyTask = FirebaseApp.CheckAndFixDependenciesAsync();
        yield return new WaitUntil(() => dependencyTask.IsCompleted);

        if (dependencyTask.Result == DependencyStatus.Available)
        {
            auth = FirebaseAuth.DefaultInstance;
            db = FirebaseFirestore.DefaultInstance;

            Debug.Log("Firebase Initialized");

            StartCoroutine(ExecuteSequence());
        }
        else
        {
            Debug.LogError("Could not resolve Firebase dependencies: " + dependencyTask.Result);
        }
    }

    // Load first, and only sync back once the load has actually finished.
    IEnumerator ExecuteSequence()
    {
        if (string.IsNullOrEmpty(email)) yield break; // nobody logged in, nothing to sync

        GetCoins();

        float timeout = 15f;
        while (!dataLoaded && !loadFailed && timeout > 0f)
        {
            timeout -= Time.deltaTime;
            yield return null;
        }

        if (!dataLoaded)
        {
            Debug.LogWarning("Player data was not loaded, skipping startup sync so nothing gets overwritten.");
            yield break;
        }

        updateAchievements();
    }
    
    // Applies a Firestore snapshot to local state. This is the only place cloud data is read into the game.
    // Returns true if the account is allowed in, false if it is suspended/terminated (the player is logged out).
    private bool ApplySnapshot(DocumentSnapshot snapshot)
    {
        // FIX: a missing status field counts as active (old accounts, brand new accounts).
        accStatus = snapshot.ContainsField("status") ? snapshot.GetValue<string>("status") : "active";

        // ---- Blocked accounts: log out and stop. Nothing from the snapshot is applied. ----
        if (accStatus == "suspended" || accStatus == "terminated")
        {
            if (accStatus == "suspended") {suspended.SetActive(true);}

            if (accStatus == "terminated") {deleted.SetActive(true);}
            Debug.Log(accStatus == "suspended" ? "account suspended" : "account was deleted");
            LogOut();            // this resets local state (which also clears the flags)...
            loadFailed = true;
               // ...so set this AFTER, so ExecuteSequence stops waiting instead of timing out
            return false;
        }

        // ---- Active account ----
        iconIndex = snapshot.ContainsField("icon") ? snapshot.GetValue<int>("icon") : 0;
        coins = snapshot.ContainsField("coins") ? snapshot.GetValue<int>("coins") : 0;
        uname = snapshot.ContainsField("username") ? snapshot.GetValue<string>("username") : uname;
        highestLvl = snapshot.ContainsField("highestLevel") ? snapshot.GetValue<int>("highestLevel") : 0;
        if (coinTxt != null) coinTxt.text = coins.ToString();
        if (unameDisplay != null) unameDisplay.text = "Username: " + uname;

        // Skins
        skins = snapshot.ContainsField("skins") ? snapshot.GetValue<List<string>>("skins") : new List<string>();
        if (skins == null) skins = new List<string>();
        skinList = string.Concat(skins);

        // Achievements: union of cloud + anything earned locally that hasn't synced yet
        var cloudAch = snapshot.ContainsField("achievements") ? snapshot.GetValue<List<string>>("achievements") : null;
        var merged = cloudAch != null ? new List<string>(cloudAch) : new List<string>();
        string localAch = PlayerPrefs.GetString("achievements", "");
        foreach (string a in localAch.Split(new[] { '-' }, System.StringSplitOptions.RemoveEmptyEntries))
        {
            if (!merged.Contains(a)) merged.Add(a);
        }
        achievementList = merged;
        PlayerPrefs.SetString("achievements", string.Join("-", merged));

        // Claimed rewards: use the cloud value only if there is nothing local
        string cloudClaimed = snapshot.ContainsField("claimed") ? snapshot.GetValue<string>("claimed") : "";
        string localClaimed = PlayerPrefs.GetString("claimed", "");
        claimedRewards = string.IsNullOrEmpty(localClaimed) ? (cloudClaimed ?? "") : localClaimed;
        PlayerPrefs.SetString("claimed", claimedRewards);

        // Best times
        if (snapshot.ContainsField("bestTimes"))
        {
            var rawTimes = snapshot.GetValue<List<object>>("bestTimes");
            if (rawTimes != null)
            {
                List<float> bestTimes = rawTimes.Select(x => System.Convert.ToSingle(x)).ToList();
                if (bestTimes.Count >= 5)
                {
                    PlayerPrefs.SetFloat("l1Score", bestTimes[0]);
                    PlayerPrefs.SetFloat("l2Score", bestTimes[1]);
                    PlayerPrefs.SetFloat("l3Score", bestTimes[2]);
                    PlayerPrefs.SetFloat("l4Score", bestTimes[3]);
                    PlayerPrefs.SetFloat("l5Score", bestTimes[4]);
                }
                if (bestTimes.Count >= 10)
                {
                    PlayerPrefs.SetFloat("multiplayer1Score", bestTimes[5]);
                    PlayerPrefs.SetFloat("multiplayer2Score", bestTimes[6]);
                    PlayerPrefs.SetFloat("multiplayer3Score", bestTimes[7]);
                    PlayerPrefs.SetFloat("multiplayer4Score", bestTimes[8]);
                    PlayerPrefs.SetFloat("multiplayer5Score", bestTimes[9]);
                }
            }
        }
        RefreshBTimesFromPrefs();

        // Unlock only the skins this account owns
        if (skinSelect != null)
        {
            foreach (Transform skin in skinSelect)
            {
                if (skin.transform.name == "Normal")
                {
                    continue;
                }
                Button btn = skin.GetChild(1).GetComponent<Button>();
                if (btn != null) btn.interactable = skinList.Contains(skin.transform.name);
            }
        }

        PlayerPrefs.SetString("skins", skinList);
        PlayerPrefs.SetString("username", uname);
        PlayerPrefs.SetInt("coins", coins);
        PlayerPrefs.SetInt("currentIcon",iconIndex);
        PlayerPrefs.Save();

        logged = !string.IsNullOrEmpty(uname);
        dataLoaded = true;
        loadFailed = false;
        printEmailUsername();
        return true;
    }

    void GetCoins()
    {
        if (string.IsNullOrEmpty(email) || db == null) return;

        dataLoaded = false;
        loadFailed = false;

        DocumentReference docRef = db.Collection(PlayersCollection).Document(email);

        docRef.GetSnapshotAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
            {
                Debug.LogError("Error retrieving document: " + task.Exception);
                loadFailed = true;
                return;
            }

            DocumentSnapshot snapshot = task.Result;
            if (snapshot.Exists)
            {
                ApplySnapshot(snapshot);
            }
            else
            {
                Debug.Log("Player document does not exist!");
                loadFailed = true; // never write to an account we couldn't read
            }
        });
    }

    // Single save path. Merges into the document and never touches "username" or "status".
    private void SaveToCloud()
    {
        if (!dataLoaded || string.IsNullOrEmpty(email) || db == null)
        {
            Debug.LogWarning("SaveToCloud skipped: player data has not been loaded yet.");
            return;
        }

        coins = PlayerPrefs.GetInt("coins", coins);
        claimedRewards = PlayerPrefs.GetString("claimed", claimedRewards);
        RefreshBTimesFromPrefs();

        DocumentReference playerDoc = db.Collection(PlayersCollection).Document(email);

        // FIX: "status" is intentionally NOT written here, so saving can never
        // reactivate a suspended account. Only you (via the console) change status.
        Dictionary<string, object> playerData = new Dictionary<string, object>
        {
            { "highestLevel", highestLvl },
            { "coins", coins },
            { "achievements", achievementList ?? new List<string>() },
            { "skins", skins ?? new List<string>() },
            { "claimed", claimedRewards },
            { "bestTimes", bTimes },
            {"icon",iconIndex}
        };

        playerDoc.SetAsync(playerData, SetOptions.MergeAll).ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
                Debug.LogError("Failed to save player data: " + task.Exception);
        });
    }

    void updateAchievements()
    {
        if (!dataLoaded || string.IsNullOrEmpty(email)) return;
        SaveToCloud();
    }

    public void updateCoins(int amount, string skinName)
    {
        if (!dataLoaded || string.IsNullOrEmpty(email))
        {
            Debug.LogWarning("updateCoins ignored: player data is not loaded.");
            return;
        }

        if (!string.IsNullOrEmpty(skinName))
        {
            skins.Add(skinName);
            skinList += skinName;
            PlayerPrefs.SetString("skins", skinList);
        }

        coins = PlayerPrefs.GetInt("coins", coins) + amount;
        PlayerPrefs.SetInt("coins", coins);
        PlayerPrefs.Save();
        if (coinTxt != null) coinTxt.text = coins.ToString();

        SaveToCloud();
    }

    public void claimMinorAchievement() => updateCoins(2, "");
    public void claimMajorAchievement() => updateCoins(5, "");

    public void updateSales(int amount, string itemName)
    {
        string currentDate = System.DateTime.Now.ToString("yyyyMMdd");
        CollectionReference salesRef = db.Collection("DataScapeSales");

        Dictionary<string, object> saleData = new Dictionary<string, object>
        {
            { "amount", amount },
            { "date", currentDate },
            { "item", itemName }
        };

        salesRef.AddAsync(saleData).ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted && !task.IsFaulted)
                Debug.Log("Sale data saved successfully!");
            else
                Debug.LogError("Failed to save sale data: " + task.Exception);
        });
    }

    // ---------- Reports ----------

    public void submitPlayerReport()
    {
        int selectedIndex = reportReasonDropdown.value;
        string selectedText = reportReasonDropdown.options[selectedIndex].text;

        if (uname != "" && selectedText != "" && playerReportDescription.text != "" && reportedPlayer.text != "")
        {
            Dictionary<string, object> reportData = new Dictionary<string, object>
            {
                { "Username", uname },
                { "Reason", selectedText },
                { "Description", playerReportDescription.text },
                { "ReportedPlayer", reportedPlayer.text },
                { "ReportedEmail", reportScript.em },
                { "Timestamp", FieldValue.ServerTimestamp }
            };

            CollectionReference reportsRef = db.Collection("DataScapePlayerReports");
            reportsRef.AddAsync(reportData).ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.LogError($"Failed to submit report: {task.Exception}");
                    return;
                }

                DocumentReference addedDocRef = task.Result;
                Debug.Log($"Report successfully submitted! Document ID: {addedDocRef.Id}");

                playerReportDescription.text = "";
                reportedPlayer.text = "";
                report10q.SetActive(true);
            });
        }
        else
        {
            reportINC.SetActive(true);
        }
    }

    public void submitBugReport()
    {
        if (bugReport.text != "")
        {
            Dictionary<string, object> reportData = new Dictionary<string, object>
            {
                { "Username", uname },
                { "Report", bugReport.text }
            };

            CollectionReference reportsRef = db.Collection("DataScapeBugReports");
            reportsRef.AddAsync(reportData).ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.LogError($"Failed to submit report: {task.Exception}");
                    return;
                }

                DocumentReference addedDocRef = task.Result;
                Debug.Log($"Report successfully submitted! Document ID: {addedDocRef.Id}");
                report10q.SetActive(true);
                bugReport.text = "";
            });
        }
        else
        {
            reportINC.SetActive(true);
        }
    }

    // ---------- Account UI ----------

    public void showAccountChoices()
    {
        if (logged) profile.SetActive(true);
        else accountChoices.SetActive(true);
    }

    public void hideAccountChoices()
    {
        profile.SetActive(false);
        accountChoices.SetActive(false);
    }

    public void tryLogIn() => StartCoroutine(LogInAsync(LoginEmail.text, LoginPassword.text));
    public void showSignUp()
    {
        SignUpForm.SetActive(true);
        accountChoices.SetActive(false);
    }
    public void hideSignUp() => SignUpForm.SetActive(false);
    public void signUp() => StartCoroutine(SignUpAsync(SignUpEmail.text, SignUpPassword.text, SignUpUsername.text));

    private IEnumerator LogInAsync(string emailInput, string password)
    {
        emailInput = NormalizeEmail(emailInput);

        var loginTask = auth.SignInWithEmailAndPasswordAsync(emailInput, password);
        yield return new WaitUntil(() => loginTask.IsCompleted);

        if (loginTask.Exception != null)
        {
            credentials.SetActive(true);
            yield break;
        }

        FirebaseUser user = auth.CurrentUser;

        if (user != null && !user.IsEmailVerified)
        {
            unverified.SetActive(true);
            greetingsTxt.text = "Please verify your email before logging in.";
            auth.SignOut();
            yield break;
        }

        DocumentReference docRef = db.Collection(PlayersCollection).Document(emailInput);
        var getDocTask = docRef.GetSnapshotAsync();
        yield return new WaitUntil(() => getDocTask.IsCompleted);

        if (getDocTask.IsFaulted || getDocTask.Result == null || !getDocTask.Result.Exists)
        {
            Debug.LogError("Could not load player document for " + emailInput);
            yield break;
        }

        // Clear whatever the previous account left behind, then load this one.
        ResetLocalState();

        this.email = emailInput;
        PlayerPrefs.SetString("email", emailInput);

        bool allowed = ApplySnapshot(getDocTask.Result);

        // FIX: suspended/terminated accounts were already logged out inside ApplySnapshot.
        // Stop here so the welcome screen is not shown.
        if (!allowed)
        {
            if (unverified != null) unverified.SetActive(true);
            greetingsTxt.text = "This account has been suspended or removed.";
            yield break;
        }

        accountChoices.SetActive(false);
        loginForm.SetActive(false);
        greetingsTxt.text = $"Welcome, {uname}!";
        welcomeTxt.SetActive(true);
    }

    void printEmailUsername()
    {
        Debug.Log("Your email: " + email);
        Debug.Log("Your username: " + uname);
        string fLevels = PlayerPrefs.GetString("finishedLevels", "");
        Debug.Log("Your activated multiplayer levels: " + fLevels);
    }

    private IEnumerator SignUpAsync(string emailInput, string password, string username)
    {
        emailInput = NormalizeEmail(emailInput);

        var userCredential = auth.CreateUserWithEmailAndPasswordAsync(emailInput, password);
        yield return new WaitUntil(() => userCredential.IsCompleted);

        if (userCredential.Exception != null)
        {
            alreadyExist.SetActive(true);
            yield break;
        }

        FirebaseUser user = userCredential.Result.User;
        var verifyTask = user.SendEmailVerificationAsync();
        yield return new WaitUntil(() => verifyTask.IsCompleted);

        var userData = new Dictionary<string, object>
        {
            { "username", username },
            { "status", "active" }, // FIX: new accounts start as active
            { "highestLevel", 0 },
            { "coins", 0 },
            { "highscores", new List<object>() },
            { "claimed", "" },
            { "skins", new List<object>() },
            { "bestTimes", new List<object>() },
            { "achievements", new List<object>() },
            {"icon",0}
        };

        if (signUpTxt != null) signUpTxt.SetActive(true);
        var docTask = db.Collection(PlayersCollection).Document(emailInput).SetAsync(userData);
        yield return new WaitUntil(() => docTask.IsCompleted);
    }

    void TogglePassword(InputField passwordField, bool viewable)
    {
        passwordField.contentType = viewable ? InputField.ContentType.Standard : InputField.ContentType.Password;
        passwordField.ForceLabelUpdate();
    }

    public void toggleLogInPassword()
    {
        viewLoginPassword = !viewLoginPassword;
        TogglePassword(LoginPassword, viewLoginPassword);
    }

    public void toggleSignUpPassword()
    {
        viewSignUpPassword = !viewSignUpPassword;
        TogglePassword(SignUpPassword, viewSignUpPassword);
    }

    public void LogOut()
    {
        ResetLocalState();
        if (profile != null) profile.SetActive(false);
        if (coinTxt != null) coinTxt.text = "0";
        if (unameDisplay != null) unameDisplay.text = "Username: ";
        if (auth != null) auth.SignOut();
    }

    public void hideReportNotif()
    {
        reportINC.SetActive(false);
        report10q.SetActive(false);
    }
    public void LogOutNotif() => LogOutNotifScreen.SetActive(true);
    public void hideLogOutNotif() => LogOutNotifScreen.SetActive(false);
}