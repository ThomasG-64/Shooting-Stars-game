using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class GameOverButton : MonoBehaviour
{
    public bool buttonPressed;
    public float holdTime = 0.00F;
    public float minHoldTime = 0.15F;
    public float minDelayTime;
    float delayTime;

    void Awake()
    {
        
    }

    void FixedUpdate()
    {
        if (delayTime < minDelayTime)
        {
            delayTime += 0.02F;
        }

        if (buttonPressed == true)
        {
            holdTime += 0.02F;
        }


    }

    void Update()
    {
        if (Input.GetKeyDown("space"))
        {
            Press();
        }
        if (Input.GetKeyUp("space"))
        {
            Release();
        }
    }

    public void Press()
    {
        buttonPressed = true;
        holdTime = 0.00F;
    }

    public void Release()
    {
        buttonPressed = false;
        if (holdTime <= minHoldTime)
        {
            Click();
        }
        else
        {
            HoldRelease();
        }
    }

    void Click()
    {
        if (delayTime >= minDelayTime)
        {
            SceneManager.LoadScene("Main");
        }
        
    }

    void HoldRelease()
    {
        if (delayTime >= minDelayTime)
        {
            SceneManager.LoadScene("Menu");
        }
    }
}
