using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SLECTION : MonoBehaviour
{
    [SerializeField] private RectTransform[] option;
    private RectTransform rect;
    private int currenposition;
    [SerializeField] private AudioClip changesound;
    [SerializeField] private AudioClip selectsound;
    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            SoundManager.instance.PlaySound(changesound);
            changepositon(-1);
        }
        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            SoundManager.instance.PlaySound(changesound);
            changepositon(1);
        }
        if (Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.E))
        {
            SoundManager.instance.PlaySound(selectsound);
            interact();
        }
    }
    private void changepositon(int _change)
    {
        if (currenposition < 0)
            currenposition = option.Length - 1;
        else if (currenposition > option.Length - 1)
            currenposition = 0;
        currenposition += _change;
        rect.position = new Vector3(rect.position.x, option[currenposition].position.y, 0);
    }
    private void interact()
    {
        option[currenposition].GetComponent<Button>().onClick.Invoke();
    }
}
