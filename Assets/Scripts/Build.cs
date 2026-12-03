using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using static System.Runtime.CompilerServices.RuntimeHelpers;
public class Build : MonoBehaviour
{
    public GameObject Hauta;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    
    }
    private void OnTriggerStay(Collider other )
    {
        if (other.gameObject.tag == "Player" && Input.GetKey(KeyCode.T))
        {
            Hauta.SetActive(true);
        }
    }

}
