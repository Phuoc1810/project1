using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyprojectile : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float resettime;
    private float lifetime;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "player")
        {
            collision.GetComponent<heal>().takedamge(1);
        }
        gameObject.SetActive(false);
    }
    public void activeprojective()
    {
        lifetime = 0;
        gameObject.SetActive(true);

    }
    private void Update()
    {
        float movementspeed = speed * Time.deltaTime;
        transform.Translate(movementspeed, 0, 0);
        lifetime += Time.deltaTime;
        if(lifetime>resettime)
            gameObject.SetActive(false);

    }
    
}
