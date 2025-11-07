using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class boss_ninja : MonoBehaviour
{
    [SerializeField] private float attackcooldown;
    [SerializeField] private float ranger;
    [SerializeField] private float ColliderDistance;
    
    [SerializeField] private float ranger3;
    [SerializeField] private float ColliderDistance3;
    [SerializeField] private float ranger4;
    [SerializeField] private float ColliderDistance4;
    [SerializeField] private int damage;
    [SerializeField] private BoxCollider2D boxcollider;
    [SerializeField] private LayerMask playerlayer;
    [SerializeField] private LayerMask ball;
    [SerializeField] private AudioClip attacksound;
    private float cooldowntimer = Mathf.Infinity;
    private Animator anim;

    private heal playerhealth;
    private heal bossheal;
    [SerializeField] private GameObject boss;


    [SerializeField] private enemypatrol enemypatroll;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        enemypatroll = GetComponentInParent<enemypatrol>();
        bossheal = GetComponent<heal>();
    }
    private void Update()
    {
        cooldowntimer += Time.deltaTime;
        if (playerinsight())
        {

            if (cooldowntimer >= attackcooldown)
            {
                //attack
                cooldowntimer = 0;
                SoundManager.instance.PlaySound(attacksound);
                anim.SetTrigger("attack");

            }
        }
       
        if (ballinsight())
        {
            anim.SetTrigger("block");
        }
        if (ballinsight2())
        {
            enemypatroll.doihuong();
            anim.SetTrigger("block");
        }
        if (enemypatroll != null)
        {
            enemypatroll.enabled = !playerinsight();
           
            enemypatroll.enabled = !ballinsight();
            enemypatroll.enabled = !ballinsight2();
        }
        if(bossheal.currentheal==8)
        {
            boss.SetActive(true);
        }
    }
    public bool playerinsight()
    {
        RaycastHit2D hit = Physics2D.BoxCast(boxcollider.bounds.center + transform.right * ranger * transform.localScale.x * ColliderDistance,
            new Vector3(boxcollider.bounds.size.x * ranger, boxcollider.bounds.size.y, boxcollider.bounds.size.z),
            0, Vector2.left, 0, playerlayer);
        if (hit.collider != null)
            playerhealth = hit.transform.GetComponent<heal>();
        return hit.collider != null;
    }
   
    private bool ballinsight()
    {
        RaycastHit2D hit3 = Physics2D.BoxCast(boxcollider.bounds.center + transform.right * ranger3 * transform.localScale.x * ColliderDistance3,
            new Vector3(boxcollider.bounds.size.x * ranger3, boxcollider.bounds.size.y, boxcollider.bounds.size.z),
            0, Vector2.left, 0, ball);
        if (hit3.collider != null)
        {

            playerhealth = hit3.transform.GetComponent<heal>();
        }
        return hit3.collider != null;
    }
    private bool ballinsight2()
    {
        RaycastHit2D hit4 = Physics2D.BoxCast(boxcollider.bounds.center + transform.right * ranger4 * transform.localScale.x * ColliderDistance4,
            new Vector3(boxcollider.bounds.size.x * ranger4, boxcollider.bounds.size.y, boxcollider.bounds.size.z),
            0, Vector2.left, 0, ball);
        if (hit4.collider != null)
        {

            playerhealth = hit4.transform.GetComponent<heal>();
        }
        return hit4.collider != null;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(boxcollider.bounds.center + transform.right * ranger * transform.localScale.x * ColliderDistance,
            new Vector3(boxcollider.bounds.size.x * ranger, boxcollider.bounds.size.y, boxcollider.bounds.size.z));
     
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(boxcollider.bounds.center + transform.right * ranger3 * transform.localScale.x * ColliderDistance3,
            new Vector3(boxcollider.bounds.size.x * ranger3, boxcollider.bounds.size.y, boxcollider.bounds.size.z));
        Gizmos.color = Color.black;
        Gizmos.DrawWireCube(boxcollider.bounds.center + transform.right * ranger4 * transform.localScale.x * ColliderDistance4,
            new Vector3(boxcollider.bounds.size.x * ranger4, boxcollider.bounds.size.y, boxcollider.bounds.size.z));
    }
    private void damageplayer()
    {
        if (playerinsight())
        {
            playerhealth.takedamge(damage);
        }
   
    }
}
