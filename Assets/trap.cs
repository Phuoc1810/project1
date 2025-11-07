using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class trap : MonoBehaviour
{
    [SerializeField] private heal playerhealth;
    [SerializeField] private BoxCollider2D boxcollider;
    [SerializeField] private LayerMask playerlayer;
    // Start is called before the first frame update
    [SerializeField] private float ranger;
    [SerializeField] private float ColliderDistance;
    [SerializeField] private AudioClip trapsound;
    private Animator anim;
    private void Awake()
    {
        anim = GetComponent<Animator>();
        
    }
    private void Update()
    {
        if(playerinsight())
        {
            SoundManager.instance.PlaySound(trapsound);
            anim.SetTrigger("acctive");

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
        public void takedamge()
    {
        if (playerinsight())
        {
            playerhealth.takedamge(1);
        }
    }

}
