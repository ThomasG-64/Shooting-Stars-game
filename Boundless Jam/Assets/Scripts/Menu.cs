using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Menu : MonoBehaviour
{
    public List<GameObject> planets = new List<GameObject>();
    public GameObject selection;
    public int selectionIndex;
    // Start is called before the first frame update
    void Start()
    {
        //Default settings
        if (PlayerPrefs.GetInt("Edited Settings") == 0)
        {
            PlayerPrefs.SetInt("Spin Speed", 100);
            PlayerPrefs.SetFloat("Music Volume", 0.20F);
            PlayerPrefs.SetFloat("Effects Volume", 0.70F);
        }

        selection = planets[selectionIndex];
        foreach (GameObject planet in planets)
        {
            planet.GetComponent<Image>().color = new Color32(100, 100, 100, 255);
            
        }
        selection.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
    }

    // Update is called once per frame
    void Update()
    {
        
        
    }

    public void NextSelection()
    {

        selection.GetComponent<Image>().color = new Color32(100, 100, 100, 255);
        if (selectionIndex == planets.Count - 1)
        {
            selectionIndex = 0;
        }
        else
        {
            selectionIndex += 1;
        }

        selection = planets[selectionIndex];
        selection.GetComponent<Image>().color = new Color32(255, 255, 255, 255);


    }

    public void Select()
    {
        selection.GetComponent<Planet>().Selected();
    }
}
