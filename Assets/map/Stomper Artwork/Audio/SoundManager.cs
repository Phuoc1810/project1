using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance { get; private set; }
    private AudioSource soundsource;
    private AudioSource musicsource;


    private void Awake()
    {

        soundsource = GetComponent<AudioSource>();
        musicsource = transform.GetChild(0).GetComponent<AudioSource>();

        //Keep this object even when we go to new scene
        if (instance == null)
        {
            DontDestroyOnLoad(gameObject);
            instance = this;
            
        }
        //Destroy duplicate gameobjects
        else if (instance != null && instance != this)
            Destroy(gameObject);
    }
    public void PlaySound(AudioClip _sound)
    {
        soundsource.PlayOneShot(_sound);
    }
    public void changesoundvolume(float _change)
    {
        changesourevolume(1, "soundvolume", _change, soundsource);
    }
    private void changesourevolume(float basevolume,string volumename,float change, AudioSource source)
    {
        float currentvolume = PlayerPrefs.GetFloat(volumename, 1);
        currentvolume += change;
        if (currentvolume > 1)
            currentvolume = 0;
        else if (currentvolume < 0)
            currentvolume = 1;

        float finalvolume = currentvolume * basevolume;
        source.volume = finalvolume;

        PlayerPrefs.SetFloat(volumename, currentvolume);

    }
    public void changemusicvolume(float _change)
    {
        changesourevolume(0.65f, "musicvolume", _change, musicsource);
        
        

    }
}