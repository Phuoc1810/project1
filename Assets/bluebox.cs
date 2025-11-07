using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bluebox : MonoBehaviour
{
    public Animator anim;
    [SerializeField] private attack at;
    private int cound = 0;

    [SerializeField] private GameObject text;
    [SerializeField] private AudioClip boxsound;
    private void Awake()
    {

        anim = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "player" && cound == 0)
        {
            anim.SetTrigger("open");
            SoundManager.instance.PlaySound(boxsound);
            at.damge++;
            at.damgeskill++;

            cound++;
            text.SetActive(true);
        }
    }
}
