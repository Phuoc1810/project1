
using UnityEngine;
using UnityEngine.SceneManagement;

public class MENU : MonoBehaviour
{
   public void play()
    {
        
        SceneManager.LoadScene(5);
    }
    public void help()
    {
        SceneManager.LoadScene(1);
    }
   public void thoat()
    {
        Application.Quit();
    }
    public void soundvolume()
    {
        SoundManager.instance.changesoundvolume(0.2f);
    }
    public void musicvolume()
    {
        SoundManager.instance.changemusicvolume(0.2f);
    }
}
