using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Barrier : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Player player = collision.gameObject.GetComponent<Player>();
            StartCoroutine(PlayerKnockback(player));
        }
    }

    public IEnumerator PlayerKnockback(Player player)
    {
        player.gameObject.layer = LayerMask.NameToLayer("PlatformDrop");
        player.rigid.AddForce(Vector2.down * 10f, ForceMode2D.Impulse);

        yield return new WaitForSeconds(1f);

        player.gameObject.layer = player.originalLayer;
    }
}
