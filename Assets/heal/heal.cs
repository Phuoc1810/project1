using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class heal : MonoBehaviour
{
  [SerializeField]  private float startingheal;
    [SerializeField] public heal enemyheal1;
    [SerializeField] public heal enemyheal2;
    [SerializeField] public heal enemyheal3;
    [SerializeField] public heal enemyheal4;
    [SerializeField] public heal enemyheal5;
    [SerializeField] public heal enemyheal6;
    [SerializeField] public heal enemyheal7;
    [SerializeField] public heal enemyheal8;
    [SerializeField] public heal enemyheal9;
    [SerializeField] public heal enemyheal10;
    [SerializeField] public heal enemyheal11;
    [SerializeField] public heal enemyheal12;
    [SerializeField] public heal enemyheal13;
    private UImaneger uimaneger;

    public float currentheal ;
    private Animator anim;
    private bool dead=false;
    [Header("components")]
    [SerializeField] private Behaviour[] components;
    [SerializeField] private AudioClip hurtsound;
    [SerializeField] private AudioClip diesound;

    private void Awake()
    {
        currentheal = startingheal;
        anim = GetComponent<Animator>();
    }
    public void takedamge(float _damge)
    {
       
        currentheal = Mathf.Clamp(currentheal - _damge, 0, startingheal);
        if(currentheal>0)
        {
            SoundManager.instance.PlaySound(hurtsound);
            anim.SetTrigger("hurt");
            
        }
        else
        {
            if (!dead)
            {
                SoundManager.instance.PlaySound(diesound);
                anim.SetTrigger("die");
                foreach (Behaviour component in components)
                {
                    component.enabled = false;
                }

                dead = true;
                
}
        }
        
    }
    public void addheal(float _value)
    {
        currentheal = Mathf.Clamp(currentheal + _value, 0, startingheal);
    }
    public void healtake(float _heart)
    {
        currentheal = startingheal;
        currentheal += 1;
        startingheal += 1;
    }
    public bool checking()
    {
        return dead;
    }
    private void Update()
    {
        
    }
    public void Respawn()
    {
        dead = false;
        addheal(startingheal);
        anim.ResetTrigger("die");
        anim.Play("idel");
        foreach (Behaviour component in components)
        {
            component.enabled = true;
        }
        enemyheal1.addheal(enemyheal1.startingheal);
        enemyheal2.addheal(enemyheal2.startingheal);
        enemyheal3.addheal(enemyheal3.startingheal);
        enemyheal4.addheal(enemyheal4.startingheal);
        enemyheal5.addheal(enemyheal5.startingheal);
        enemyheal6.addheal(enemyheal6.startingheal);
        enemyheal7.addheal(enemyheal7.startingheal);
        enemyheal8.addheal(enemyheal8.startingheal);
        enemyheal9.addheal(enemyheal9.startingheal);
        enemyheal10.addheal(enemyheal10.startingheal);
        enemyheal11.addheal(enemyheal11.startingheal);
        enemyheal12.addheal(enemyheal12.startingheal);
        enemyheal13.addheal(enemyheal13.startingheal);
        
    }
}
