using UnityEngine;
using UnityEngine.SceneManagement;


    public class SELECT : MonoBehaviour
{
    public void EXIT()
    {

        SceneManager.LoadScene(0);
    }
    public void EMILY()
    {
        SceneManager.LoadScene(2);
    }
    public void KNIGHT()
    {
        SceneManager.LoadScene(3);
    }
    public void MUSKETEER()
    {
        SceneManager.LoadScene(4);
    }
}
