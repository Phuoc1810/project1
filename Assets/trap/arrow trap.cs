using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class arrowtrap : MonoBehaviour
{
    [SerializeField] private float attackcooldown;
    [SerializeField] private Transform firepoint;
    [SerializeField] private GameObject[] fireballs;
    private float cooldowntimer;
    
    private void attack()
    {
        cooldowntimer = 0;
        fireballs[findfireball()].transform.position = firepoint.position;
        fireballs[findfireball()].GetComponent<enemyprojectile>().activeprojective();

    }
    private int findfireball()
    {
        for(int i=0;i<fireballs.Length;i++)
        {
            if (!fireballs[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
    private void Update()
    {
        cooldowntimer += Time.deltaTime;
        if(cooldowntimer>=attackcooldown)
        {
            attack();
        }
    }
}
