using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class door : MonoBehaviour
{
    [SerializeField] private Transform previousroom;
    [SerializeField] private Transform nextroom;
    [SerializeField] private followmain cam;
    
    
    // Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        
            if (collision.tag == "player")
            {
                if (collision.transform.position.x < transform.position.x|| collision.transform.position.y>transform.position.y)
                {
                
                    cam.movetonewroom(nextroom);

                }
                else cam.movetonewroom(previousroom);
            }
        }
    }
  


