
using UnityEngine;

public class attack : MonoBehaviour
{
    Animator ani;
    bool trigger;
    public int combo;
    public int combonumber;
    public bool attacking;
    public int damge=1;
    public int damgeskill=2;

    public float combotiming;

    public float combotempo;
    public bool skill = false;
    [SerializeField] public float attackcooldown;
    [SerializeField] public heal boss1;
    [SerializeField] public heal boss2;
    [SerializeField] public heal boss3;
    [SerializeField] public float skill1cooldown;
    [SerializeField] public float skill2cooldown;
    [SerializeField] public float skill3cooldown;
    [SerializeField] public Transform firepoint;
    [SerializeField] public GameObject[] fireballs;
    public float cooldowntimer;
    public LayerMask enemylayer;
    public bool Hitenemy;
    [SerializeField] private BoxCollider2D ball;

    [SerializeField] private BoxCollider2D Boxcollider;
    [SerializeField] private float Ranger;
    [SerializeField] private float ColliderDistancE;
    [SerializeField] private float Ranger2;
    [SerializeField] private float ColliderDistancE2;
    private heal enemyhealth;
    [SerializeField] private AudioClip fireballsound;
    [SerializeField] private AudioClip combosound;


    // Start is called before the first frame update
    void Start()
    {
        combonumber = 4;
        ani = GetComponent<Animator>();
        combo = 1;
        combotiming = 1f;
        combotempo = combotiming;
    }

    // Update is called once per frame
    void Update()
    {
        Combo();
        canattack();
        canskill();
    }
    public void Combo()
    {
        //giam combo tempo theo thoi gian khung hinh time.deltatime;
        combotempo -= Time.deltaTime;
        //neu co lenh tan cong thi moi thuc hien combo
        if (Input.GetKeyDown(KeyCode.J) && combotempo < 0)
        {
            //bat trang thai tan cong
            attacking = true;
            //kich hoat animation tan conng
            SoundManager.instance.PlaySound(combosound);
            ani.SetTrigger("attack" + combo);
            //combotempo=combotiming
            combotempo = combotiming;
        }
        //neu chua het thoi gian de kich hoat combo
        else if (Input.GetKeyDown(KeyCode.J) && combotempo > 0 && combotempo > 0.3)
        {
            // bat trang thai tan cong
            attacking = true;

            //tang gia tri bien dem compo ktr xem vuot bien dem chua
            combo+=1;

            //neu da dat gioi hang combo thi set combonumber=1
            if (combo > combonumber)
            {
                combo = 1;
            }
            //show ra animation tan cong
            SoundManager.instance.PlaySound(combosound);
            ani.SetTrigger("attack" + combo);
            //thiet lap lai gia tri combotiming
            combotempo = combotiming;
        }
        //neu nhu k co lenh tan cong nao dc thuc hien thi trang thai tan cong tat
        else if (combotempo < 0 && !Input.GetKeyDown(KeyCode.J))
        {
            attacking = false;
        }
            //neu combo tempo <0 thi reset gia tri combo ve 1 de thuc hien combo
            if(combotempo<0)
        {
            combo = 1;
        }
       
        }
    public void canattack()
    {
        if (Input.GetKeyDown(KeyCode.K) && cooldowntimer > attackcooldown)
            Attack();
       
        cooldowntimer += Time.deltaTime;
    }
    public void canskill()
    {
        if (boss1.checking())
        {
            if (Input.GetKeyDown(KeyCode.U) && cooldowntimer > skill1cooldown)
            {
                ani.SetTrigger("skill1");
                skill = true;
                cooldowntimer = 0;
            }
        }
        if (boss2.checking())
        { 
            if (Input.GetKeyDown(KeyCode.I) && cooldowntimer > skill2cooldown)
            {
                ani.SetTrigger("skill2");
                skill = true;
                cooldowntimer = 0;
            }
        }
        if (boss3.checking())
        {
            if (Input.GetKeyDown(KeyCode.O) && cooldowntimer > skill3cooldown)
            {
                ani.SetTrigger("skill3");
                skill = true;
                cooldowntimer = 0;
            }
        }
        else if (!Input.GetKeyDown(KeyCode.I) && !Input.GetKeyDown(KeyCode.U) && !Input.GetKeyDown(KeyCode.O) && cooldowntimer > skill3cooldown)
        {
            skill = false;
        }
    }
    public void Attack()
    {
        SoundManager.instance.PlaySound(fireballsound);
        ani.SetTrigger("shoot");
        cooldowntimer = 0;
        fireballs[findfireball()].transform.position = firepoint.position;
        fireballs[findfireball()].GetComponent<fireball>().setdirection(Mathf.Sign(transform.localScale.x));
    }
    public int findfireball()
    {
        for(int i=0;i<fireballs.Length;i++)
        {
            if (!fireballs[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
    private bool enemyinsight()
    {
        RaycastHit2D hit = Physics2D.BoxCast(Boxcollider.bounds.center + transform.right * Ranger * transform.localScale.x * ColliderDistancE,
            new Vector3(Boxcollider.bounds.size.x * Ranger, Boxcollider.bounds.size.y, Boxcollider.bounds.size.z),
            0, Vector2.left, 0, enemylayer);
        if (hit.collider != null)
            enemyhealth = hit.transform.GetComponent<heal>();
        return hit.collider != null;
    }
    private bool enemyinsight2()
    {
        RaycastHit2D hit2 = Physics2D.BoxCast(Boxcollider.bounds.center + transform.right * Ranger2 * transform.localScale.x * ColliderDistancE2,
           new Vector3(Boxcollider.bounds.size.x * Ranger2, Boxcollider.bounds.size.y, Boxcollider.bounds.size.z),
           0, Vector2.left, 0, enemylayer);
        if (hit2.collider != null)
        {
            enemyhealth = hit2.transform.GetComponent<heal>();
        }
        return hit2.collider != null;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(Boxcollider.bounds.center + transform.right * Ranger * transform.localScale.x * ColliderDistancE,
            new Vector3(Boxcollider.bounds.size.x * Ranger, Boxcollider.bounds.size.y, Boxcollider.bounds.size.z));
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(Boxcollider.bounds.center + transform.right * Ranger2 * transform.localScale.x * ColliderDistancE2,
            new Vector3(Boxcollider.bounds.size.x * Ranger2, Boxcollider.bounds.size.y, Boxcollider.bounds.size.z));
    }
    private void damgeenemy()
    {
        if (enemyinsight())
        {
            if(attacking)
            enemyhealth.takedamge(damge);
        }
        if(enemyinsight2())
        {
            if(skill)
                enemyhealth.takedamge(damgeskill);
        }
    }



    }
