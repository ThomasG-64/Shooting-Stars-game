using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Music : MonoBehaviour
{
    public AudioSource music;

    // Start is called before the first frame update
    void Start()
    {
        music.volume = PlayerPrefs.GetFloat("Music Volume");
        music.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Play()
    {
        music.Play();
    }

    void Pause()
    {
        music.Stop();
    }
}
