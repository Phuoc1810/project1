using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemypatrol : MonoBehaviour
{
    [Header("Patrol Points")]
    [SerializeField] private Transform leftedge;
        [SerializeField] private Transform rightedge;
    [Header("enemy")]
    [SerializeField] private Transform enemy;
    [Header("Movement parameters")]
    [SerializeField] private float speed;
    private Vector3 initscale;
    public bool movingleft;
    [Header("idle behaviour")]
    [SerializeField] private float idleduration;
    private float idletime;
    [Header("enemy animator")]
    [SerializeField] private Animator anim;

    private void Awake()
    {
        initscale = enemy.localScale;
        
    }
    private void OnDisable()
    {
        anim.SetBool("moving", false);
    }
    private void Update()
    {
        if(movingleft)
        {
            if(enemy.position.x>=leftedge.position.x)
            moveindirection(-1);
            else
            {
                //doi huong
                directionchange();
                        
            }
        }
        else
        {
            if (enemy.position.x <= rightedge.position.x)
                moveindirection(1);
            else
            {
                //doi huong
                directionchange();
            }
        }
        
    }
    public void directionchange()
    {
        anim.SetBool("moving", false);

        idletime += Time.deltaTime;
        if(idletime>idleduration)
        movingleft = !movingleft;
    }
    public void moveindirection(int _direction)
    {
        idletime = 0;
        anim.SetBool("moving", true);
        //mat nhan vat quay theo huong
        enemy.localScale = new Vector3(Mathf.Abs (initscale.x)*_direction,
            initscale.y, initscale.z);
        //huong di
        enemy.position = new Vector3(enemy.position.x + Time.deltaTime * _direction * speed
            , enemy.position.y, enemy.position.z);

    }
    public void doihuong()
    {
        if (enemy.localScale.x == 1)
        {
            enemy.localScale = new Vector3(-1,
                initscale.y, initscale.z);
        }
        else
        {
            enemy.localScale = new Vector3(1,
                initscale.y, initscale.z);
        }
    }
    }

