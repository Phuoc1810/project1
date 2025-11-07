
using UnityEngine;
using UnityEngine.SceneManagement;

public class help : MonoBehaviour
{
    public void exit()
    {
        SceneManager.LoadScene(0);
    }
    public void next()
    {
        SceneManager.LoadScene(6);
    }
    public void back()
    {
        SceneManager.LoadScene(1);
    }
}
