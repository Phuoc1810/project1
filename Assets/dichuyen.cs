using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dichuyen : MonoBehaviour
{
    [SerializeField] checkbox box;
    bool isground;
    public Rigidbody2D rb;

    public float Move;

    public Animator anim;

    public float wspeed;
    public float rspeed;
    public float speed;
    public float jump;

    public bool right=true;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        isground = box.groundcheck;
        dichuye();
      
        animatoN();
    }
    
    void dichuye()
    {
        Move = Input.GetAxisRaw("Horizontal");

        if (Input.GetKey(KeyCode.LeftShift))
        {
            speed = rspeed;
        }
        else
        {
            speed = wspeed;
        }
        rb.velocity = new Vector2(Move * speed, rb.velocity.y);
        if (Input.GetButtonDown("Jump") && isground)
        {
            rb.AddForce(Vector2.up*jump,ForceMode2D.Impulse);
        }
        if (right == true && Move == -1)
        {
            transform.localScale = new Vector3(-1, 1, 1);
            right = false;
        }
        if (right == false && Move == 1)
        {
            transform.localScale = new Vector3(1, 1, 1);
            right = true;
        }
        // animation
        
        
    }
    void animatoN()
    {
        if((rb.velocity.x==wspeed && isground) || (rb.velocity.x==-wspeed && isground))
        {
            anim.SetInteger("dichuyen", 1);
        }
        else if ((rb.velocity.x == rspeed && isground) || (rb.velocity.x == -rspeed && isground))
        {
            anim.SetInteger("dichuyen", 2);
        }
        else if (!isground)
        {
            anim.SetInteger("dichuyen", 3);
        }
        else
        {
            anim.SetInteger("dichuyen", 0);
        }
    }
    

}
