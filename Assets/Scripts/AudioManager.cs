using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource source;
    public AudioSource sourceWalk;
    public AudioSource sourceRun;
    public AudioSource sourceM;

    [Foldout("Sounds")]
    [SerializeField] private AudioClip stoneBulletSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip dashSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip projectileRangeSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip projectileBossSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip attackMeleeSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip attackBossSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip meleeSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip deathMeleeSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip deathRangeSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip bossDeathSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip chestCloseSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip chestOpenSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip doorOpenSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip levelUpSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip potionSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip runSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip teleportSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip usePendantSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip walkSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip playerAttackSound;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip victoryMusic;
    [Foldout("Sounds")]
    [SerializeField] private AudioClip loseMusic;

    public static AudioManager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        source.volume = PlayerPrefs.GetFloat("SoundEffects", 1f);
        sourceWalk.volume = PlayerPrefs.GetFloat("SoundEffects", 1f);
        sourceRun.volume = PlayerPrefs.GetFloat("SoundEffects", 1f);
        sourceM.volume = PlayerPrefs.GetFloat("Music", 1f);
    }

    public void StopSource()
    {
        source.Stop();
    }

    public void PlayLoseMusic()
    {
        sourceM.PlayOneShot(loseMusic);
    }

    public void PlayVictoryMusic()
    {
        sourceM.PlayOneShot(victoryMusic);
    }

    public void PlayAttackPlayer()
    {
        source.PlayOneShot(playerAttackSound);
    }

    public void PlayStoneBullet()
    {
        source.PlayOneShot(stoneBulletSound);
    }

    public void PlayDash()
    {
        source.PlayOneShot(dashSound);
    }

    public void PlayProjectileRange()
    {
        source.PlayOneShot(projectileRangeSound);
    }

    public void PlayProjectileBoss()
    {
        source.PlayOneShot(projectileBossSound);
    }

    public void PlayAttackMelee()
    {
        source.PlayOneShot(attackMeleeSound);
    }

    public void PlayAttackBoss()
    {
        source.PlayOneShot(attackBossSound);
    }

    public void PlayMelee()
    {
        source.PlayOneShot(meleeSound);
    }

    public void PlayDeathMelee()
    {
        source.PlayOneShot(deathMeleeSound);
    }

    public void PlayDeathRange()
    {
        source.PlayOneShot(deathRangeSound);
    }

    public void PlayBossDeath()
    {
        source.PlayOneShot(bossDeathSound);
    }

    public void PlayChestClose()
    {
        source.PlayOneShot(chestCloseSound);
    }

    public void PlayChestOpen()
    {
        source.PlayOneShot(chestOpenSound);
    }

    public void PlayDoorOpen()
    {
        source.PlayOneShot(doorOpenSound);
    }

    public void PlayLevelUp()
    {
        source.PlayOneShot(levelUpSound);
    }

    public void PlayPotion()
    {
        source.PlayOneShot(potionSound);
    }

    public void PlayRun()
    {
        if (!sourceRun.isPlaying)
        {
            sourceRun.clip = runSound;
            sourceRun.loop = true;
            sourceRun.Play();
        }
    }
    public void StopRun()
    {
        if (sourceRun.isPlaying)
        {
            sourceRun.loop = false;
            sourceRun.Stop();
        }
    }

    public void PlayTeleport()
    {
        source.PlayOneShot(teleportSound);
    }

    public void PlayUsePendant()
    {
        source.PlayOneShot(usePendantSound);
    }

    public void PlayWalk()
    {
        if (!sourceWalk.isPlaying) 
        {
            sourceWalk.clip = walkSound; 
            sourceWalk.loop = true; 
            sourceWalk.Play(); 
        }
    }
    public void StopWalk()
    {
        if (sourceWalk.isPlaying)
        {
            sourceWalk.loop = false;
            sourceWalk.Stop(); 
        }
    }
}

