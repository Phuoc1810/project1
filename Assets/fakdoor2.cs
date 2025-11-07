using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fakdoor2 : MonoBehaviour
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
            gameObject.SetActive(false);
            
        }

    }
    private void Update()
    {
        CHeck();
    }
}
