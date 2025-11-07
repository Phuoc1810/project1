using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movedichuyen : MonoBehaviour
{
    [SerializeField] checkbox box;
    [SerializeField] private AudioClip jumpsound;
    bool isground;
    public Rigidbody2D rb;

    public float Move;

    public Animator anim;

    public float wspeed;
    public float rspeed;
    public float speed;
    public float jump;
    private bool doublejump;

    public bool right=true;
    private bool candash = true;
    private bool isdashing;
    private float dashingpower = 24f;
    private float dashingtime =0.2f;
    private float dashingcooldown = 1f;
    [SerializeField] private TrailRenderer tr;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(isdashing)
        {
            return;
        }
        isground = box.groundcheck;
        dichuye();
      
        animatoN();
        if(Input.GetKeyDown(KeyCode.F)&& candash)
        {
            StartCoroutine(Dash());
        }
    }
    private void FixedUpdate()
    {
        if (isdashing)
        {
            return;
        }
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
        
            if (Input.GetButtonDown("Jump"))
        {
            if (isground || doublejump)
            {
                SoundManager.instance.PlaySound(jumpsound);
                rb.velocity = new Vector2(rb.velocity.x, jump);
                doublejump = !doublejump;   
            }
            
        }

        if(Input.GetButtonDown("Jump")&& rb.velocity.y>0f)

        {
            SoundManager.instance.PlaySound(jumpsound);
            rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 1f);
        }

        if (right == true && Move == -1)
        {
            transform.localScale = new Vector3(-0.4f, 0.4f, 1);
            right = false;
        }
        if (right == false && Move == 1)
        {
            transform.localScale = new Vector3(0.4f, 0.4f, 1);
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
    private IEnumerator Dash()
    {
        candash = false;
        isdashing = true;
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        rb.velocity = new Vector2(transform.localScale.x * dashingpower, 0f);
        tr.emitting = true;
        yield return new WaitForSeconds(dashingtime);
        tr.emitting = false;
        rb.gravityScale = originalGravity;
        isdashing = false;
        yield return new WaitForSeconds(dashingcooldown);
        candash = true;
    }
}
