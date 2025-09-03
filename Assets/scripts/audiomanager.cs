using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public AudioClip GOsound;
    public AudioClip WhooshSound;
    public AudioClip buttonClickClip;
    public AudioClip JUMPCLIP;

    public AudioSource backgroundsound;   
    public AudioSource sfxSource; 

   
    
    public float GetbgMusicVolume() => backgroundsound != null ? backgroundsound.volume : 1f;
    public float GetsoundFXVolume() => sfxSource != null ? sfxSource.volume : 1f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
          //  DontDestroyOnLoad(gameObject);

           
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        InitVolumes();

        if (backgroundsound != null && !backgroundsound.isPlaying)
        {
            backgroundsound.loop = true;
            backgroundsound.Play();
        }
    }


   
    public void SetbgMusicVolume(float value)
    {
        if (backgroundsound != null)
            backgroundsound.volume = value;
        PlayerPrefs.SetFloat("MusicVolume", value);
        PlayerPrefs.Save();
    }

    public void SetsoundFXVolume(float value)
    {
        if (sfxSource != null)
            sfxSource.volume = value;
        PlayerPrefs.SetFloat("SFXVolume", value);
        PlayerPrefs.Save();
    }

 
    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
            sfxSource.PlayOneShot(clip);
    }
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {

        InitVolumes();
    }

    private void InitVolumes()
    {
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 1f);

        SetbgMusicVolume(musicVol);
        SetsoundFXVolume(sfxVol);
    }
    public void PlayCustomSound()
    {
        PlaySFX(JUMPCLIP);
    }

    public void PlayButtonClick() => PlaySFX(buttonClickClip);
    public void PlayGameOver() => PlaySFX(GOsound);
    public void PlayNearMiss() => PlaySFX(WhooshSound);
}
