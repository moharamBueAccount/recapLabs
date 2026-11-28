using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;//cause the level manager will be for the whole game
    public AudioSource musicSource;//this source will attach the background music
    public AudioSource sfxSource;//this source will attach the sound effects


    public AudioClip overWorldMusic;//the background music 
    public AudioClip[] variousSFX;


    void Awake(){
        if (Instance ==null){
            Instance =this;
            DontDestroyOnLoad(gameObject);//this is not the background music it is the level manager itself
        }else Destroy(gameObject);
    }
    // Start is called before the first frame update
    void Start()
    {
        musicSource.clip=overWorldMusic;
        musicSource.Play();

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayMusicSFX(AudioClip clip){
        sfxSource.clip=clip;
        sfxSource.Play();
    
    }
    public void PlayMusic(AudioClip clip){
        musicSource.clip=clip;
        musicSource.Play();
    
    }


    public void PlayRandomSFX(params AudioClip[] clips ){
        variousSFX=clips;
        int index=Random.Range(0,variousSFX.Length);
        sfxSource.PlayOneShot(variousSFX[index]);
    }
}
