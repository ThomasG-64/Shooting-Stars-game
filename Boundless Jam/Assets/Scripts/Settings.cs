using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Settings : MonoBehaviour
{
    public Slider spinSpeedSlider;
    public Slider musicVolumeSlider;
    public Slider effectsVolumeSlider;
    public int spinSpeed;
    public float musicVolume;
    public float effectsVolume;
    public bool buttonPressed;
    public float holdTime = 0.00F;
    public float minHoldTime = 0.15F;
    public AudioSource music;

    // Start is called before the first frame update
    void Start()
    {
        music.Play();
        spinSpeedSlider.value = PlayerPrefs.GetInt("Spin Speed");
<<<<<<< Updated upstream
        volumeSlider.value = PlayerPrefs.GetFloat("Volume");
=======
        musicVolumeSlider.value = PlayerPrefs.GetFloat("Music Volume");
        effectsVolumeSlider.value = PlayerPrefs.GetFloat("Effects Volume");
>>>>>>> Stashed changes
    }

    void FixedUpdate()
    {
        if (buttonPressed == true)
        {
            holdTime += 0.02F;
        }

    }

    void Update()
    {
        
        spinSpeed = (int)spinSpeedSlider.value;
        musicVolume = musicVolumeSlider.value;
        effectsVolume = effectsVolumeSlider.value;

        if (Input.GetKeyDown("space"))
        {
            Debug.Log("Space pressed");
            Press();
        }
        if (Input.GetKeyUp("space"))
        {
            Debug.Log("Space released");
            Release();
        }
    }

    public void Press()
    {
        Debug.Log("Press");
        buttonPressed = true;
        holdTime = 0.00F;
    }

    public void Release()
    {
        Debug.Log("Release");
        buttonPressed = false;
        if (holdTime >= minHoldTime)
        {
            Debug.Log("Go back");
            BackToMenu();
        }

    }

    public void BackToMenu()
    {
        PlayerPrefs.SetInt("Spin Speed", spinSpeed);
        PlayerPrefs.SetFloat("Music Volume", musicVolume);
        PlayerPrefs.SetFloat("Effects Volume", effectsVolume);
        PlayerPrefs.SetInt("Edited Settings", 1);
        Debug.Log("Back to menu");
        SceneManager.LoadScene("Menu");
    }

    public void UpdateMusicVolume()
    {
        music.volume = PlayerPrefs.GetFloat("Music Volume");
    }
}
