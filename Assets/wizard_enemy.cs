using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class wizard_enemy : MonoBehaviour
{
    [SerializeField] private float attackcooldown;
    [SerializeField] private float ranger;
    [SerializeField] private float ColliderDistance;
    [SerializeField] private int damage;
    [SerializeField] private BoxCollider2D boxcollider;
    [SerializeField] private LayerMask playerlayer;
    [SerializeField] private AudioClip attacksound;
    [SerializeField] public Transform firepoint;
    [SerializeField] public GameObject[] fireballs;

   
    private float cooldowntimer = Mathf.Infinity;
    private Animator anim;

    private heal playerhealth;

    private enemypatrol enemypatroll;
    private void Awake()
    {
        anim = GetComponent<Animator>();
        
    }
    private void Update()
    {
        cooldowntimer += Time.deltaTime;
        if (playerinsight())
        {

            if (cooldowntimer >= attackcooldown)
            {
                SoundManager.instance.PlaySound(attacksound);
                anim.SetTrigger("fire");
                cooldowntimer = 0;
                fireballs[findfireball()].transform.position = firepoint.position;
                fireballs[findfireball()].GetComponent<enemyprojectile>().activeprojective();


            }
        }
    
    }
    public int findfireball()
    {
        for (int i = 0; i < fireballs.Length; i++)
        {
            if (!fireballs[i].activeInHierarchy)
                return i;
        }
        return 0;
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
