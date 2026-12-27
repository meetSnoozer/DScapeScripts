using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
public class settingsScript : MonoBehaviour
{
    public Slider masterVolume,musicVolume;
    public AudioSource backgroundMusic,tickSound,clickSound;
    public Toggle fullScreenToggle;
    public TMP_Dropdown myDropdown;
    Resolution initialRes;
    bool isFull = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialRes = Screen.currentResolution;
        musicVolume.onValueChanged.AddListener(delegate{SetVolume(musicVolume.value);});
        masterVolume.onValueChanged.AddListener(delegate{SetFXVolume(masterVolume.value);});
        musicVolume.value=PlayerPrefs.GetFloat("MusicVolume",1f);
        masterVolume.value=PlayerPrefs.GetFloat("MasterVolume",1f);
        tickSound.volume = masterVolume.value;
        clickSound.volume = masterVolume.value;
        backgroundMusic.volume=musicVolume.value;
    }
    void SetFXVolume(float vol)
    {
        tickSound.volume = vol;
        clickSound.volume = vol;
    }
    void SetVolume(float vol)
    {   
        backgroundMusic.volume=vol;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    public void ApplySettings()
    {
        isFull = fullScreenToggle.isOn;
        if (isFull) {
            SetFullScreen();
        }
        else
        {
            SetWindowed();
        }
    }
    public void SaveValues()
    {
        PlayerPrefs.SetFloat("MasterVolume",masterVolume.value);
        PlayerPrefs.SetFloat("MusicVolume",musicVolume.value);
        PlayerPrefs.Save();
    }
    public void SetFullScreen()
    {
        Resolution currentRes = Screen.currentResolution;
        Screen.SetResolution(currentRes.width, currentRes.height, FullScreenMode.FullScreenWindow);
        Debug.Log("switch to fullscreen");
    }
    public void SetWindowed()
    {
        Resolution currentRes = Screen.currentResolution;
        Screen.SetResolution(currentRes.width, currentRes.height, FullScreenMode.Windowed);
        Debug.Log("switch to windowed");
    }
    public void SetResolution()
    {
        int pickedIndex = myDropdown.value;
        if (isFull)
        {
            switch (pickedIndex)
            {
                case 0:
                    Screen.SetResolution(initialRes.width, initialRes.height, FullScreenMode.FullScreenWindow);
                    break;
                case 1:
                    Screen.SetResolution(1920, 1080, FullScreenMode.FullScreenWindow);
                    break;
                case 2:
                    Screen.SetResolution(1366, 768, FullScreenMode.FullScreenWindow);
                    break;
                case 3:
                    Screen.SetResolution(1280, 720, FullScreenMode.FullScreenWindow);
                    break;
            }
        }
        else
        {
            switch (pickedIndex)
            {
                case 0:
                    Screen.SetResolution(initialRes.width, initialRes.height, FullScreenMode.Windowed);
                    break;
                case 1:
                    Screen.SetResolution(1920, 1080, FullScreenMode.Windowed);
                    break;
                case 2:
                    Screen.SetResolution(1366, 768, FullScreenMode.Windowed);
                    break;
                case 3:
                    Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
                    break;
            }
        }
    }
}
