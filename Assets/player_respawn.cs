using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player_respawn : MonoBehaviour
{
    public Transform currencheckpoint;
    private heal playerheal;
    private UImaneger uimaneger;
    [SerializeField] private AudioClip takesound;


    private void Awake()
    {
        playerheal = GetComponent<heal>();
        uimaneger = FindObjectOfType<UImaneger>();
    }
    public void respawn()
    {
        
        uimaneger.gameover();
        if(currencheckpoint!=null)
        transform.position = currencheckpoint.position;



    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if(collision.transform.tag == "checkpoint")
        {
            SoundManager.instance.PlaySound(takesound);
            currencheckpoint = collision.transform;
            collision.GetComponent<Collider2D>().enabled = false;
            collision.GetComponent<Animator>().SetTrigger("active");
        }
    }
}
