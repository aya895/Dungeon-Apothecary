using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip bgMusic;
    [SerializeField] private AudioClip tableCraft;
    [SerializeField] private AudioClip playerDamaged;
    [SerializeField] private AudioClip monsterHeal;
    [SerializeField] private AudioClip paperFlip;
    [SerializeField] private AudioClip chestOpen;
    [SerializeField] private AudioClip chestClose;
    [SerializeField] private AudioClip itemDropped;
    [SerializeField] private AudioClip itempickUp;
    [SerializeField] private AudioClip footsteps;
    [SerializeField] private AudioClip angryFootsteps;
    [SerializeField] private AudioClip arrowTrap;
    [SerializeField] private AudioClip flameTrap;
    [SerializeField] private AudioClip enemyDeath;
    [SerializeField] private AudioClip monsterGrowl;
    [SerializeField] private AudioClip wrongCure;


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

    // menu toggle music button
    private void ToggleBGMusic() { }
    
    private void playSFX() { }
}
