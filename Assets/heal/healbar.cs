using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class healbar : MonoBehaviour
{
   [SerializeField] private heal health;
    [SerializeField] private Image heathbar;
    [SerializeField] private Image currenheathbar;
    private void Start()
    {
        heathbar.fillAmount = health.currentheal / 10;
    }
    private void Update()
    {
        currenheathbar.fillAmount = health.currentheal/10;
    }
}
