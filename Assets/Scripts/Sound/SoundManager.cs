using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SoundType
{
    EnemyHit,
    PlayerHit,
    PlayerJump,
    Attack,
    Jong,
    RangeEnemyFire,
    SlotMove,
    Gold,
    Drum,
    BoxOpen,
    BigEnemyQuake,
    BigEnemyDash,
    BigEnemyPunch,
    BigEnemyDie
}

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    public int poolSize;

    [Header("# 플레이어 클립")]
    [SerializeField] private AudioClip playerHit;
    [SerializeField] private AudioClip attack;
    [SerializeField] private AudioClip jong;
    [SerializeField] private AudioClip playerJump;

    [Header("# 에너미 클립")]
    [SerializeField] private AudioClip enemyHit;
    [SerializeField] private AudioClip rangeEnemyFire;
    [SerializeField] private AudioClip bigEnemyQuake;
    [SerializeField] private AudioClip bigEnemyDash;
    [SerializeField] private AudioClip bigEnemyPunch;
    [SerializeField] private AudioClip bigEnemyDie;

    [Header("# UI 클립")]
    [SerializeField] private AudioClip drum;
    [SerializeField] private AudioClip boxOpen;
    [SerializeField] private AudioClip slotMove;
    [SerializeField] private AudioClip money;

    private List<AudioSource> audioSources = new List<AudioSource>();

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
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
        bool enemySound = false;

        // 오디오 클립 Select
        switch(type)
        {
            case SoundType.EnemyHit:
                clip = enemyHit;
                enemySound = true;
                break;
            case SoundType.PlayerHit:
                clip = playerHit;
                break;
            case SoundType.PlayerJump:
                clip = playerJump;
                break;
            case SoundType.Attack:
                clip = attack;
                break;
            case SoundType.Jong:
                clip = jong;
                break;
            case SoundType.RangeEnemyFire:
                clip = rangeEnemyFire;
                break;
            case SoundType.SlotMove:
                clip = slotMove;
                break;
            case SoundType.Gold:
                clip = money;
                break;
            case SoundType.Drum:
                clip = drum;
                break;
            case SoundType.BigEnemyQuake:
                clip = bigEnemyQuake;
                break;
            case SoundType.BigEnemyDash:
                clip = bigEnemyDash;
                break;
            case SoundType.BigEnemyPunch:
                clip = bigEnemyPunch;
                break;
            case SoundType.BigEnemyDie:
                clip = bigEnemyDie;
                break;
            case SoundType.BoxOpen:
                clip = boxOpen;
                break;
        }

        // 재생
        foreach(AudioSource source in audioSources)
        {
            if (!source.isPlaying)
            {
                if (enemySound)
                {
                    source.volume = 0.2f;
                }

                source.PlayOneShot(clip);
                return;
            }
        }

        // 모두 재생 중이면 강제로 하나 재사용 (선택 사항)
        audioSources[0].PlayOneShot(clip);
    }
}
