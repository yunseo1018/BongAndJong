using UnityEngine;

public class SkillCollider : MonoBehaviour
{
    //#. 각 스킬마다 하나씩 배치후 스킬별로 Inspector창에서 데미지 설정
    public int damge;

    public PlayerStats playerStats;

    // 레벨업 전 기본 공격력을 저장할 변수
    //private int initialAttackPower;

    //void Start()
    //{
    //    if(playerStats == null)
    //        playerStats = PlayerUIManager.instace.playerStats;

    //    // 시작할 때 한 번만 현재 공격력을 저장
    //    initialAttackPower = playerStats.baseAttackPower;
    //}

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // (1) 스킬 고유 기본 데미지
        //int baseDmg = damge;

        //// (2) 현재 공격력 증가분
        //int deltaDmg = playerStats.totalAttackPower - initialAttackPower; // 예 12 - 10 = (2 + 5) 
        //if (deltaDmg < 0) deltaDmg = 0; // 마이너스 안되게 안전장치
        //Debug.Log(playerStats.totalAttackPower);
        //// (3) 최종 데미지
        //int finalDmg = baseDmg + deltaDmg;

        // (1) 현재 총 공격력 = 스탯에서 가져온다
        //int totalAttack = playerStats.totalAttackPower;

        // (2) 최종 데미지 = 스킬 고유 데미지 + 현재 공격력
        //int finalDmg = damge + totalAttack;

        //Debug.Log($"Skill BaseDamage: {damge}, TotalAttack: {totalAttack}, FinalDamage: {finalDmg}");
        var stats = PlayerUIManager.instace.playerStats;

        float ratio = stats.attackMultiplier;
        int finalDmg = Mathf.RoundToInt(damge * ratio);

        //#. 근접 Enemy
        if (collision.CompareTag("Enemy"))
        {
            EnemyHP_1 enemyHP = collision.GetComponent<EnemyHP_1>();
            if(enemyHP != null)
            {
                enemyHP.TakeDamge(finalDmg);
            }
        }

        //#. 원거리 Enemy
        if (collision.CompareTag("Enemy_2"))
        {
            EnemyHP_2 enemyHP = collision.GetComponent<EnemyHP_2>();
            if (enemyHP != null)
            {
                enemyHP.TakeDamge(finalDmg);
            }
        }
        Debug.Log($"Skill: {gameObject.name}, Base: {damge}, Ratio: {ratio}, Final: {finalDmg}");
    }
}
