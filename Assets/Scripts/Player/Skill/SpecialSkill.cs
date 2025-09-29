using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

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
    public bool isGangta = false;
    public float gangtaDuration = 3f;
    public Transform skillMagicPos;
    public Transform[] skillAmuletPos;

    [Header("# UI")]
    public Image[] skill_Icon;
    public Sprite[] skill_Sprites;

    public SynergyKind synergyKind = SynergyKind.None;

    void Update()
    {
        CurGetSynergy();
    }

    void CurGetSynergy()
    {
        switch (PlayerManager.instance.playerInventory.CurSynergyType())
        {
            case "무구":
                synergyKind = SynergyKind.Gangta;
                skill_Icon[0].sprite = skill_Sprites[0];
                skill_Icon[1].sprite = skill_Sprites[0];
                break;
            case "법보":
                synergyKind = SynergyKind.MagicalBall;
                skill_Icon[0].sprite = skill_Sprites[1];
                skill_Icon[1].sprite = skill_Sprites[1];
                break;
            case "부적":
                synergyKind = SynergyKind.Amulet;
                skill_Icon[0].sprite = skill_Sprites[2];
                skill_Icon[1].sprite = skill_Sprites[2];
                break;
            default:
                synergyKind = SynergyKind.None;
                skill_Icon[0].sprite = skill_Sprites[3];
                skill_Icon[1].sprite = skill_Sprites[3];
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
        playerPooler.UseMagicBall(skillMagicPos, player);
    }

    //#.부적
    void SynergyAmulet()
    {
        StartCoroutine (UseAmulet());
    }

    IEnumerator UseGangta()
    {
        Gangta.Play();
        isGangta = true;
        yield return new WaitForSeconds(gangtaDuration);
        isGangta = false;
        Gangta.Stop();
        StopCoroutine(UseGangta());
    }

    IEnumerator UseAmulet()
    {
        for (int i = 0; i < 6; i++)
        {
            playerPooler.UseAmulet(skillAmuletPos[i], player);
            yield return new WaitForSeconds(0.2f);
        }
    }
}
