using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    public int SpinSpeed;
    // Start is called before the first frame update
    void Start()
    {
        SpinSpeed = PlayerPrefs.GetInt("Spin Speed");
    }

    // Update is called once per frame
    void Update()
    {
        if (this.GetComponent<Player>().Dashing == false)
        {
            transform.Rotate(Vector3.forward * SpinSpeed * Time.deltaTime);
        }
        
    }
}
