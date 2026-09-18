using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource footstepsSource; // better to be separated

    [Header("UI")]
    public AudioClip buttonClick;

    [Header("Audio Clips")]
    public AudioClip tableCraft;
    public AudioClip playerDamaged;
    public AudioClip monsterHeal;
    public AudioClip pageFlip;
    public AudioClip chestOpen;
    public AudioClip chestClose;
    public AudioClip itemDropped;
    public AudioClip footsteps;
    public AudioClip arrowTrap;
    public AudioClip flameTrap;
    public AudioClip monsterDeath;
    public AudioClip monsterGrowl;
    public AudioClip wrongCure;
    public AudioClip playerDeath;
    public AudioClip doorShut;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // for menu bg music 
    public void PlayMusic()
    {
        if (musicSource != null)
        {
            musicSource.Play();
            musicSource.loop = true;
        }
    }

    public void stopMusic() 
    {
        if (musicSource != null)
        {
            musicSource.Pause();
        }
    }

    public void ResumeMusic()
    {
        if(musicSource != null && !musicSource.isPlaying)
        {
            musicSource.UnPause();
        }
    }

    public void MuteMusic() // for scene switching
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }

    public bool IsMusicStopped()
    {
        return !musicSource.isPlaying;
    }

    // for sfx
    public void PlaySound(AudioClip clip, float volume = 1f)
    { 
        if(clip != null)
        {
            sfxSource.volume = volume;
            sfxSource.PlayOneShot(clip, volume);
        }
    }

    // for footsteps
    public void PlayFootsteps(float volume = 1f)
    {
        if (footstepsSource.clip != null && !footstepsSource.isPlaying)
        {
            footstepsSource.clip = footsteps;
            footstepsSource.volume = volume;
            footstepsSource.Play();
        }
    }

    public void StopFootsteps()
    {
        if (footstepsSource != null && footstepsSource.isPlaying)
        {
            footstepsSource.Stop();
        }
    }
}
