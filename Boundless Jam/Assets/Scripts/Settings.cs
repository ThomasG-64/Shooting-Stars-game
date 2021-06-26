using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Settings : MonoBehaviour
{
    public Slider spinSpeedSlider;
    public Slider volumeSlider;
    public int spinSpeed;
    public float volume;
    public bool buttonPressed;
    public float holdTime = 0.00F;
    public float minHoldTime = 0.15F;

    // Start is called before the first frame update
    void Start()
    {
        if (PlayerPrefs.GetInt("Spin Speed") == 0)
        {
            PlayerPrefs.SetInt("Spin Speed", 100);
        }

        spinSpeedSlider.value = PlayerPrefs.GetInt("Spin Speed");
        volumeSlider.value = PlayerPrefs.GetFloat("Volume");
        if (PlayerPrefs.GetInt("Spin Speed") == 0)
        {
            PlayerPrefs.SetInt("Spin Speed", 100);
        }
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
        volume = volumeSlider.value;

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
        PlayerPrefs.SetFloat("Volume", volume);
        Debug.Log("Back to menu");
        SceneManager.LoadScene("Menu");
    }

}
