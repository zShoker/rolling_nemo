using Unity.VisualScripting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{   
    public static AudioManager instance;
    public AudioSource musicAudioSource;
    public AudioSource sFXAudioSource;
    public Sound[] sounds;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);

        musicAudioSource.volume = PlayerPrefs.GetFloat("Music Volume");   //MainMenuUI の中に保存されてたvalueを起動するとき得る
        sFXAudioSource.volume = PlayerPrefs.GetFloat("SFX Volume");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayMusic(string musicName)
    {
        Sound s = System.Array.Find(sounds, sound => sound.audioName == musicName); //spund.audioNameがSoundScriptから

        if (s == null)          //確認するため    
        {
            Debug.LogWarning("Music:" + musicName+ "name cannot be found!");
        }
        musicAudioSource.clip = s.audioClip;   //reload もし他の音楽とかが流したらoverwriteして新しく流した音楽だけ流してくれる
        musicAudioSource.Play();
    }

    public void StopMusic()　　　//今使てない
    {
        musicAudioSource.Stop();　　
    }

    public void PlaySFX(string sFXName)
    {
        Sound s = System.Array.Find(sounds, sound => sound.audioName ==sFXName);
        if (s == null)          //確認するため    
        {
            Debug.LogWarning("SFX:" + sFXName + "name cannot be found!");
        }
        
        sFXAudioSource.PlayOneShot(s.audioClip);
    }

    
}
