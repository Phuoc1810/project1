using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyfireballs : MonoBehaviour
{
    [SerializeField] public float speed;
    public bool hit;
    public Animator anim;
    public BoxCollider2D boxCollider;
    private float diection;
    private float lifetime;

    // Start is called before the first frame update
    void Start()
    {
        speed = 10;
    }

    // Update is called once per frame
    void Update()
    {
        if (hit) return;
        float movementspeed = speed * Time.deltaTime * diection;
        transform.Translate(movementspeed, 0, 0);
        lifetime += Time.deltaTime;
        if (lifetime > 5) gameObject.SetActive(false);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        hit = true;
        boxCollider.enabled = false;
        anim.SetTrigger("explose");
        if (collision.CompareTag("player"))
        {
            collision.GetComponent<heal>().takedamge(1);
        }
    }
    public void setdirection(float _direction)
    {
        lifetime = 0;
        diection = _direction;
        gameObject.SetActive(true);
        hit = false;
        boxCollider.enabled = true;

        float localscalex = transform.localScale.x;
        if (Mathf.Sign(localscalex) != _direction)
        {
            localscalex = -localscalex;
        }
        transform.localScale = new Vector3(localscalex, transform.localScale.y, transform.localScale.z);

    }
    public void Deactivate()
    {
        gameObject.SetActive(false);
    }
}
