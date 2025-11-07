using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class goldheal : MonoBehaviour
{
    [SerializeField] private float healthvalue;
    [SerializeField] private AudioClip takesound;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "player")
        {
            SoundManager.instance.PlaySound(takesound);
            collision.GetComponent<heal>().healtake(healthvalue);
            gameObject.SetActive(false);
        }
    }
}
