using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SoundType
{
    EnemyHit,
    PlayerHit,
    Attack,
    RangeEnemyFire
}

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    public int poolSize;

    [Header("# 오디오 클립")]
    public AudioClip enemyHit;
    public AudioClip playerHit;
    public AudioClip attack;
    public AudioClip rangeEnemyFire;

    private List<AudioSource> audioSources = new List<AudioSource>();

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            InItPool();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void InItPool()
    {
        for(int i = 0; i < poolSize; i++)
        {
            AudioSource src = gameObject.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.loop = false;
            audioSources.Add(src);
        }
    }

    public void SoundPlayer(SoundType type)
    {
        AudioClip clip = null;

        // 오디오 클립 Select
        switch(type)
        {
            case SoundType.EnemyHit:
                clip = enemyHit;
                break;
            case SoundType.PlayerHit:
                clip = playerHit;
                break;
            case SoundType.Attack:
                clip = attack;
                break;
            case SoundType.RangeEnemyFire:
                clip = rangeEnemyFire;
                break;
        }

        // 재생
        foreach(AudioSource source in audioSources)
        {
            if (!source.isPlaying)
            {
                source.PlayOneShot(clip);
                return;
            }
        }

        // 모두 재생 중이면 강제로 하나 재사용 (선택 사항)
        audioSources[0].PlayOneShot(clip);
    }
}
