using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Source")]
    public AudioSource efxSource; // Source of the SFX
    public AudioSource musicSource; // Source for Background Music

    [Header("Audio Clips")]
    public AudioClip bgMusic;
    public AudioClip shootSound; //Plays after the player shoots
    //public AudioClip burstSound; // Only plays when the player activates the burst shot
    public AudioClip shockwaveSound; // Only plays when the player activates the shockwave
    public AudioClip killSound; // Plays when an enenmy is destroyed 
    public AudioClip playerHurtSound; // Plays only when the player gets hit
    public AudioClip powerUpSound;     // Plays when picking up a power-up

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayMusic(bgMusic);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Awake()
    {
        // Allows AudioManager and it's variables to be easily accessible from any script
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); // Makes sure no duplicate AudioManager's are made if it's already in use
        }
    }

    public void PlayMusic(AudioClip musicClip)
    {
        if (musicClip != null && musicSource != null)
        {
            musicSource.clip = musicClip;
            musicSource.loop = true; // Loops the bgm continuously
            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip) // Plays the necessary audio effect once
    {
        if (clip != null && efxSource != null)
        {
            efxSource.PlayOneShot(clip);
        }
    }
}