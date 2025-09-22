using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SynergyKind { None, Gangta, MagicalBall, Amulet }

public class SpecialSkill : MonoBehaviour
{
    [Header("# 스탯")]
    [SerializeField] private float damage;
    public PlayerStats playerStats;
    public PlayerPooler playerPooler;
    public Transform player;

    [Header("# 시너지 효과")]
    public MagicalBall magical;
    public Amulet amulet;
    public ParticleSystem Gangta;

    [Header("# 시너지 참조")]
    public float gangtaDuration = 3f;
    public Transform skillPos;

    public SynergyKind synergyKind = SynergyKind.None;

    void Update()
    {
        CurGetSynergy();
    }

    void CurGetSynergy()
    {
        switch (PlayerManager.instace.playerInventory.CurSynergyType())
        {
            case "무구":
                synergyKind = SynergyKind.Gangta;
                break;
            case "법보":
                synergyKind = SynergyKind.MagicalBall;
                break;
            case "부적":
                synergyKind = SynergyKind.Amulet;
                break;
            default:
                synergyKind = SynergyKind.None;
                break;
        }
    }

    public void UseSynergySkill()
    {
        switch (synergyKind)
        {
            case SynergyKind.None:

                break;
            case SynergyKind.Gangta:
                SynergyGangta();
                break;
            case SynergyKind.MagicalBall:
                SynergyMagic();
                break;
            case SynergyKind.Amulet:
                SynergyAmulet();
                break;
        }
    }

    //#. 무구
    void SynergyGangta()
    {
        StartCoroutine(UseGangta());
    }

    //#. 법보
    void SynergyMagic()
    {
        playerPooler.UseMagicBall(skillPos, player);
    }

    //#.부적
    void SynergyAmulet()
    {
        StartCoroutine (UseAmulet());
    }

    IEnumerator UseGangta()
    {
        Gangta.Play();
        yield return new WaitForSeconds(gangtaDuration);    
        Gangta.Stop();
        StopCoroutine(UseGangta());
    }

    IEnumerator UseAmulet()
    {
        for (int i = 0; i < 8; i++)
        {
            playerPooler.UseAmulet(skillPos, player);
            yield return new WaitForSeconds(0.2f);
        }
    }
}
