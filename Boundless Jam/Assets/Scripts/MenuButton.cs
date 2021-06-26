using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButton : MonoBehaviour
{
    public bool buttonPressed;
    public float holdTime = 0.00F;
    public float minHoldTime = 0.15F;
    public GameObject menu;

    void Start()
    {
        menu = this.gameObject;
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
        menu.GetComponent<Menu>().NextSelection();
        holdTime = 0.00F;
    }

    void HoldRelease()
    {
        menu.GetComponent<Menu>().Select();
        holdTime = 0.00F;
    }

    public void Test()
    {
        Debug.Log("I am being pressed!");
    }
}
