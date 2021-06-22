using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;

public class Button : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{

    public bool buttonPressed;
    public float holdTime = 0.00F;
    public float minHoldTime = 0.15F;
    public GameObject player;

    void FixedUpdate()
    {
        if (buttonPressed == true)
        {
            holdTime += 0.02F;
        }

    }

    public void OnPointerDown(PointerEventData eventData)
    {
        buttonPressed = true;
        holdTime = 0.00F;
    }

    public void OnPointerUp(PointerEventData eventData)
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
        player.GetComponent<Player>().Shoot();
        holdTime = 0.00F;
    }

    void HoldRelease()
    {
        player.GetComponent<Player>().Dash();
        holdTime = 0.00F;
    }
}
