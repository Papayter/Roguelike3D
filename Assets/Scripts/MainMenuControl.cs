using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuControl : MonoBehaviour
{
    [SerializeField] private GameObject enemyLoad;
    [SerializeField] private GameObject bg;
    [SerializeField] private GameObject bgLoad;

    [SerializeField] private GameObject mainMenuWindow;
    [SerializeField] private GameObject loadText;

    [SerializeField] private GameObject settingsWindow;

    [SerializeField] private Slider sliderSensitivity;
    [SerializeField] private Slider sliderSoundEf;
    [SerializeField] private Slider sliderMusic;

    [SerializeField] private AudioSource source;

    private void Start()
    {
        sliderSensitivity.value = PlayerPrefs.GetFloat("Sensitivity", 800f);
        sliderSoundEf.value = PlayerPrefs.GetFloat("SoundEffects", 1f);
        sliderMusic.value = PlayerPrefs.GetFloat("Music", 1f);

        source.volume = sliderMusic.value;
    }

    public void StartGame()
    {
        StartCoroutine(Loading());
    }

    public void Settings()
    {
        settingsWindow.SetActive(true);
    }

    public void Back()
    {
        settingsWindow.SetActive(false);

        PlayerPrefs.SetFloat("Sensitivity", sliderSensitivity.value);
        PlayerPrefs.SetFloat("SoundEffects", sliderSoundEf.value);
        PlayerPrefs.SetFloat("Music", sliderMusic.value);

        source.volume = sliderMusic.value;
    }

    public void Exit()
    {
        Application.Quit();
    }

    private IEnumerator Loading()
    {
        enemyLoad.SetActive(true); bg.SetActive(false); bgLoad.SetActive(true); mainMenuWindow.SetActive(false); loadText.SetActive(true);
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene(1);
    }

    
}
