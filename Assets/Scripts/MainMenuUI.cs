using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;



public class MainMenuUI : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject settingPanel;
    public GameObject levelSelectionPanel;

    public Slider musicSlider;
    public Slider sFXSlider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       AudioManager.instance.PlayMusic("MenuMusic");

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    #region MainMenu Panel
    public void PlayButton()
    {
        GameManager.instance.OnGameResume();
        GameManager.instance.LoadScene(1);
    }

    public void LevelButton()
    {   
        mainMenuPanel.SetActive(false);
        levelSelectionPanel.SetActive(true);
    }

    public void SettingButton()
    {
        mainMenuPanel.SetActive(false);
        settingPanel.SetActive(true);

        musicSlider.value=AudioManager.instance.musicAudioSource.volume;   //Setting htel mhr pyn pyg ag yayy htrr tr
        sFXSlider.value = AudioManager.instance.sFXAudioSource.volume;

    }

    public void QuitButton()
    {
        Application.Quit();
    }
    #endregion

    #region Level selection Panel
    public void LevelBackButton()
    {
        levelSelectionPanel.SetActive(false);
        settingPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void LevelSelect(int levelindex)
    {
       GameManager.instance.OnGameResume();
        GameManager.instance.LoadScene(levelindex);
    }

    #endregion

    #region Setting Panel

    public void SettingBackButton()
    {
        levelSelectionPanel.SetActive(false);
        settingPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void MusicVolume(float musicVolume)
    {
        AudioManager.instance.musicAudioSource.volume = musicSlider.value;  //•Û‘¶‚µ‚Ä‚¨‚©‚È‚¢‚Æ•Ï‚¦‚Ä‚à•Ï‚í‚ç‚È‚¢
        PlayerPrefs.SetFloat("Music Volume", AudioManager.instance.musicAudioSource.volume);
    }

    public void SFXVolume(float sFXVolume)
    {
        AudioManager.instance.sFXAudioSource.volume = sFXSlider.value;
        PlayerPrefs.SetFloat("SFX Volume", AudioManager.instance.sFXAudioSource.volume);

    }

    #endregion

    public void PlayButtonHoverSFX()
    {
        AudioManager.instance.PlaySFX("ButtonHover");
    }

    public void PlayButtonClickSFX()
    {
        AudioManager.instance.PlaySFX("ButtonClick");

    }
}
