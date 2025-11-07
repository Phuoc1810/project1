using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class fakedoor : MonoBehaviour
{
    private bool check;
    [SerializeField] private heal cheacklife;
    [SerializeField] private BoxCollider2D Fakedoor;
    private Animator anim;
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }
    public void CHeck()
    {
        check = cheacklife.checking();
        if (check)
        {
            Fakedoor.GetComponent<BoxCollider2D>().enabled = false;
            anim.SetTrigger("active");
        }

    }
    private void Update()
    {
        CHeck();
    }
}
