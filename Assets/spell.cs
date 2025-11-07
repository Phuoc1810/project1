using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spell : MonoBehaviour
{
    private float lifetime;
    // Start is called before the first frame update
    private void Update()
    {

        lifetime += Time.deltaTime;
        if (lifetime > 5)
        {
            gameObject.SetActive(false);
            lifetime = 0;
        }
    }
    public void Stoping()
    {
        gameObject.SetActive(false);
    }
}
