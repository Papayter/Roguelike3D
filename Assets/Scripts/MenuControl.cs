using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuControl : MonoBehaviour
{
    [SerializeField] private GameObject menu;
    [SerializeField] private GameObject settingsWindow;
    [SerializeField] private Slider sliderMouse;
    [SerializeField] private Slider sliderSoundEf;
    [SerializeField] private Slider sliderMusic;

    private CameraController cC;

    public static bool isMenuActive;

    [SerializeField] private AudioSource sourceF;
    [SerializeField] private AudioSource sourceL;
    [SerializeField] private AudioSource sourceE;

    private void Start()
    {
        cC = FindAnyObjectByType<CameraController>();
        sliderMouse.value = PlayerPrefs.GetFloat("Sensitivity", 800f);
        sliderSoundEf.value = PlayerPrefs.GetFloat("SoundEffects", 1f);
        sliderMusic.value = PlayerPrefs.GetFloat("Music", 1f);

        sourceF.volume = sliderSoundEf.value;
        sourceL.volume = sliderSoundEf.value;
        sourceE.volume = sliderSoundEf.value;

    }

    public void StopSourceFLE()
    {
        sourceF.volume = 0;
        sourceL.volume = 0;
        sourceE.volume = 0;
    }


    private void Update()
    {
        if (Input.GetButtonDown("Menu"))
        {
            if (menu.activeInHierarchy)
            {
                if (settingsWindow.activeInHierarchy)
                {
                    Back();
                }
                else
                {
                    Resume();
                }
            }
            else
            {
                menu.SetActive(true);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                isMenuActive = true; 
            }

        }
    }

    public void Resume()
    {
        cC.mouseSensitivity = sliderMouse.value;
        sourceF.volume = sliderSoundEf.value;
        sourceL.volume = sliderSoundEf.value;
        sourceE.volume = sliderSoundEf.value;
        menu.SetActive(false);
        isMenuActive = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Settings()
    {       
        settingsWindow.SetActive(true);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void Back()
    {
        PlayerPrefs.SetFloat("Sensitivity", sliderMouse.value);
        PlayerPrefs.SetFloat("SoundEffects", sliderSoundEf.value);
        PlayerPrefs.SetFloat("Music", sliderMusic.value);

        sliderMouse.value = PlayerPrefs.GetFloat("Sensitivity", 800f);

        AudioManager.Instance.source.volume = PlayerPrefs.GetFloat("SoundEffects", 1f);
        AudioManager.Instance.sourceWalk.volume = PlayerPrefs.GetFloat("SoundEffects", 1f);
        AudioManager.Instance.sourceRun.volume = PlayerPrefs.GetFloat("SoundEffects", 1f);

        AudioManager.Instance.sourceM.volume = PlayerPrefs.GetFloat("Music", 1f);
        settingsWindow.SetActive(false);
    }
}
