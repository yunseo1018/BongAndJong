using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowTurret : MonoBehaviour
{
    [Header("Spawn")]
    public Transform muzzle;
    public BulletPooler projectilePooler; // 네가 쓰는 풀러로 교체
    public float arrowSpeed = 12f;
    public float arrowLifeTime = 3f;
    [Tooltip("+1=우측으로, -1=좌측으로 사격")]
    public int direction = 1;

    [Header("Volley")]
    public int shotsPerVolley = 8;
    public float shotInterval = 0.15f;

    public IEnumerator FireVolley()
    {
        for (int i = 0; i < shotsPerVolley; i++)
        {
            projectilePooler.SpawnBullet(muzzle.position, direction, arrowSpeed, arrowLifeTime);
            yield return new WaitForSeconds(shotInterval);
        }
    }
}
