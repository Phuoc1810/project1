using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ange : MonoBehaviour
{
    [SerializeField] private float attackcooldown;
    [SerializeField] private float ranger;
    [SerializeField] private float ColliderDistance;

    [SerializeField] private int damage;
    [SerializeField] private BoxCollider2D boxcollider;
    [SerializeField] private LayerMask playerlayer;
    private float cooldowntimer = Mathf.Infinity;
    [SerializeField] private AudioClip attacksound;
    private Animator anim;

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
       
        if (enemypatroll != null)
        {
            enemypatroll.enabled = !playerinsight();
           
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
   
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(boxcollider.bounds.center + transform.right * ranger * transform.localScale.x * ColliderDistance,
            new Vector3(boxcollider.bounds.size.x * ranger, boxcollider.bounds.size.y, boxcollider.bounds.size.z));
       

    }
    private void damageplayer()
    {
        if (playerinsight())
        {
            playerhealth.takedamge(damage);
        }
       
    }
}
