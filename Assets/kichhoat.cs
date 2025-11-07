using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class kichhoat : MonoBehaviour
{
    [SerializeField]private GameObject enemy;
    [SerializeField] private GameObject enemy2;
    private void OnTriggerEnter2D(Collider2D collision)
    {


        if (collision.tag == "Player")
        {
            enemy.gameObject.SetActive(true);
            
        }
    }
}

