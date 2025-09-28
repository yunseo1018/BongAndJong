using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [Header("# AttackDamage")]
    public int minAttackDamage = 8;
    public int maxAttackDamage = 13;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //#. 플레이어 공격!!
        if (collision.CompareTag("Player"))
        {
            int damage = Random.Range(minAttackDamage, maxAttackDamage);
            PlayerHP playerHP = collision.GetComponent<PlayerHP>();
            playerHP.TakeDamge(damage);
            Player player = collision.GetComponent<Player>();
            player.ApplyKnockback(transform.position);
            PlayerManager.instance.bulletPooler.ReturnToPool(gameObject);
        }
        
        //#. 땅에 맞아도 총알 삭제
        if(collision.CompareTag("Ground") || collision.CompareTag("Floor"))
        {
            PlayerManager.instance.bulletPooler.ReturnToPool(gameObject);
        }
    }
}
