using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UImaneger : MonoBehaviour
{
    [Header ("gameover")]

    [SerializeField] private GameObject gameoverscreem;
    [SerializeField] private heal rp;
    [SerializeField] private player_respawn prp;

    [Header ("pause")]
    [SerializeField] private GameObject pausescreem;
    [Header("win")]
    [SerializeField] private GameObject win;
    [SerializeField] public heal boss;
    private void Awake()
    {
        gameoverscreem.SetActive(false);
        pausescreem.SetActive(false);
        win.SetActive(false);
    }
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if (pausescreem.activeInHierarchy)
                pausegame(false);
            else
                pausegame(true);
        }
        if(boss.checking())
        {
            win.SetActive(true);

        }
    }
    #region gameover
    public void gameover()
    {
        gameoverscreem.SetActive(true);
    }
    public void resume()
    {
        if (prp.currencheckpoint != null)
        {
            gameoverscreem.SetActive(false);
            rp.Respawn();
            
        }
        else
            restart();
       
    }
    public void restart()
    {
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void mainmenu()

    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
    public void quit()
    {
        Application.Quit();
        #if UNITY_EDITOR 
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
    #endregion p
    #region pause
    public void pausegame(bool status)
    {
        pausescreem.SetActive(status);
        if(status)
        Time.timeScale = 0;
        else
        Time.timeScale = 1;
    }
    public void soundvolume()
    {
        SoundManager.instance.changesoundvolume(0.2f);
    }
    public void musicvolume()
    {
        SoundManager.instance.changemusicvolume(0.2f);
    }
    #endregion
}
