using UnityEngine;

public class SkillCollider : MonoBehaviour
{
    //#. 각 스킬마다 하나씩 배치후 스킬별로 Inspector창에서 데미지 설정
    public int damge;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //#. 근접 Enemy
        if (collision.CompareTag("Enemy"))
        {
            EnemyHP_1 enemyHP = collision.GetComponent<EnemyHP_1>();
            if(enemyHP != null)
            {
                enemyHP.TakeDamge(damge);
            }
        }

        //#. 원거리 Enemy
        if (collision.CompareTag("Enemy_2"))
        {
            EnemyHP_2 enemyHP = collision.GetComponent<EnemyHP_2>();
            if (enemyHP != null)
            {
                enemyHP.TakeDamge(damge);
            }
        }

    }
}
