using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;

public class finalboss : MonoBehaviour
{
    [SerializeField] private float attackcooldown;
    [SerializeField] private float ranger;
    [SerializeField] private float ColliderDistance;
    [SerializeField] private float ranger2;
    [SerializeField] private float ColliderDistance2;
    [SerializeField] private float ranger3;
    [SerializeField] private float ColliderDistance3;
    [SerializeField] private float ranger4;
    [SerializeField] private float ColliderDistance4;
    [SerializeField] private int damage;
    [SerializeField] private BoxCollider2D boxcollider;
    [SerializeField] private LayerMask playerlayer;
    [SerializeField] private LayerMask ball;
    [SerializeField] private spell Sp;
    [SerializeField] private spell Sp2;
    [SerializeField] private AudioClip attacksound;
    [SerializeField] private AudioClip spellsound;
    [SerializeField] public Transform checkplayer;
    private float cooldowntimer = Mathf.Infinity;
    private Animator anim;
    private float lifetime;

    private heal playerhealth;


    [SerializeField] private enemypatrol enemypatroll;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        enemypatroll = GetComponentInParent<enemypatrol>();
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
        if (playerinsight2())
        {

            if (cooldowntimer >= attackcooldown)
            {
                enemypatroll.doihuong();
                cooldowntimer = 0;
                SoundManager.instance.PlaySound(attacksound);
                anim.SetTrigger("attack");

            }
        }
        if (playerinsight3())
        {
            if (cooldowntimer >= attackcooldown)
            {
                cooldowntimer = 0;
                SoundManager.instance.PlaySound(spellsound);
                anim.SetTrigger("spell");
                
                

            }
            lifetime += Time.deltaTime;
            if (lifetime > 1)
            {
                Sp.GetComponent<spell>().gameObject.SetActive(true);
                Sp.GetComponent<spell>().transform.position = checkplayer.position;
                lifetime = 0;

            }
        }
        if (playerinsight4())
        {
            if (cooldowntimer >= attackcooldown)
            {
                cooldowntimer = 0;
                SoundManager.instance.PlaySound(spellsound);
                anim.SetTrigger("spell");
                lifetime += Time.deltaTime;
                
                
            }
            lifetime += Time.deltaTime;
            if (lifetime > 1)
            {
                Sp2.GetComponent<spell>().gameObject.SetActive(true);
                Sp2.GetComponent<spell>().transform.position = checkplayer.position;
                lifetime = 0;

            }
        }
        if (enemypatroll != null)
        {
            enemypatroll.enabled = !playerinsight();
            enemypatroll.enabled = !playerinsight2();
            enemypatroll.enabled = !playerinsight3();
            enemypatroll.enabled = !playerinsight4();
        }
    }
    private bool playerinsight()
    {
        RaycastHit2D hit = Physics2D.BoxCast(boxcollider.bounds.center + transform.right * ranger * transform.localScale.x * ColliderDistance,
            new Vector3(boxcollider.bounds.size.x * ranger, boxcollider.bounds.size.y, boxcollider.bounds.size.z),
            0, Vector2.left, 0, playerlayer);
        
        if (hit.collider != null)
            playerhealth = hit.transform.GetComponent<heal>();
        return hit.collider != null;
    }
    private bool playerinsight2()
    {
        RaycastHit2D hit2 = Physics2D.BoxCast(boxcollider.bounds.center + transform.right * ranger2 * transform.localScale.x * ColliderDistance2,
            new Vector3(boxcollider.bounds.size.x * ranger2, boxcollider.bounds.size.y, boxcollider.bounds.size.z),
            0, Vector2.left, 0, playerlayer);
        
        if (hit2.collider != null)
        {

            playerhealth = hit2.transform.GetComponent<heal>();
        }
        return hit2.collider != null;
    }
    private bool playerinsight3()
    {
        RaycastHit2D hit3 = Physics2D.BoxCast(boxcollider.bounds.center + transform.right * ranger3 * transform.localScale.x * ColliderDistance3,
            new Vector3(boxcollider.bounds.size.x * ranger3, boxcollider.bounds.size.y, boxcollider.bounds.size.z),
            0, Vector2.left, 0, playerlayer);
        if (hit3.collider != null)
        {

            playerhealth = hit3.transform.GetComponent<heal>();
        }
        return hit3.collider != null;
    }
    private bool playerinsight4()
    {
        RaycastHit2D hit4 = Physics2D.BoxCast(boxcollider.bounds.center + transform.right * ranger4 * transform.localScale.x * ColliderDistance4,
            new Vector3(boxcollider.bounds.size.x * ranger4, boxcollider.bounds.size.y, boxcollider.bounds.size.z),
            0, Vector2.left, 0, playerlayer);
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
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(boxcollider.bounds.center + transform.right * ranger2 * transform.localScale.x * ColliderDistance2,
            new Vector3(boxcollider.bounds.size.x * ranger2, boxcollider.bounds.size.y, boxcollider.bounds.size.z));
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
        else if (playerinsight2())
        {
            playerhealth.takedamge(damage);
        }
     
    }
    private void damageplayerspell()
    {
         if (playerinsight3())
        {
            playerhealth.takedamge(damage);
        }
        else if (playerinsight4())
        {
            playerhealth.takedamge(damage);
        }
    }
}
