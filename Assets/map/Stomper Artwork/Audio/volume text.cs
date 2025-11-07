using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class volumetext : MonoBehaviour
{
    [SerializeField] private string volumename;
    [SerializeField] private string textintro;
    private Text txt;

    private void Awake()
    {
        txt = GetComponent<Text>();
    }
    private void Update()
    {
        Updatevolume();
    }

    private void Updatevolume()
    {
        float volumevalue = PlayerPrefs.GetFloat(volumename) * 100;
        txt.text = textintro + volumevalue.ToString();
    }
}
