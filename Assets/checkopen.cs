using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class checkopen : MonoBehaviour
{
    [SerializeField] private heal boss;
    [SerializeField] private GameObject rb;

    private void Update()
    {
        active();
    }
    private void active()
    {
        if(boss.checking())
        {
            rb.SetActive(true);
        }
    }
}
