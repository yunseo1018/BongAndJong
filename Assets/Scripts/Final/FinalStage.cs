using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FinalStage : MonoBehaviour
{
    [Header("Refs")]
    //public EnemyTracker enemyTracker;
    public EnemyWaveSpawner waveSpawner;
    public ArrowPatternController arrows;

    [Header("Boss/Shield")]
    public BossEnemyHP bossHP;                // 보스 체력/사망 여부

    [Header("Timings")]
    public float waveInterval = 20f;     // 웨이브 간 간격(초)
    public float shieldBreakDuration = 10f;

    Coroutine loop;
    Animator anim;
    bool running;

    void Awake()
    {
        anim = GetComponent<Animator>();    
    }

    void OnEnable()
    {
        StartEncounter();
    }

    void OnDisable()
    {
        StopEncounter();
    }

    public void StartEncounter()
    {
        if (running) return;
        running = true;
        loop = StartCoroutine(EncounterLoop());
    }

    public void StopEncounter()
    {
        if (!running) return;
        running = false;
        if (loop != null) StopCoroutine(loop);
        loop = null;

        if (arrows) arrows.StopPattern();
        anim.SetTrigger("isBreakBarrier");
    }

    IEnumerator EncounterLoop()
    {
        // 초기 상태: 보호막 ON + 화살 패턴 시작
        anim.SetTrigger("isBarrier");
        arrows.StartPattern();

        while (running)
        {
            if (bossHP && bossHP.isDead) break;

            // 1) 웨이브 스폰 (필요하면 타입 인자 조절)
            waveSpawner.SpawnWave(0);

            // 2) 다음 웨이브까지 카운트. 중간에 전멸하면 보호막 해제
            float t = 0f;
            bool clearedEarly = false;
            while (t < waveInterval)
            {
                if (bossHP && bossHP.isDead) { clearedEarly = false; break; }

                //if (enemyTracker.ActiveCount == 0)
                //{
                //    clearedEarly = true;
                //    break;
                //}
                t += Time.deltaTime;
                yield return null;
            }

            if (bossHP && bossHP.isDead) break;

            if (clearedEarly)
            {
                // 3) 전멸 → 보호막 10초 해제(화살/스폰 모두 중단)
                arrows.StopPattern();
                anim.SetTrigger("isBreakBarrier");

                float bt = 0f;
                while (bt < shieldBreakDuration)
                {
                    if (bossHP && bossHP.isDead) break;
                    bt += Time.deltaTime;
                    yield return null;
                }

                if (bossHP && bossHP.isDead) break;

                // 4) 보호막 복구 + 화살 재개, 다음 루프에서 다시 웨이브 진행
                anim.SetTrigger("isBarrier");
                arrows.StartPattern();
            }
            // clearedEarly가 아니면(=20초 찼는데 아직 적이 남아있음): 그냥 다음 웨이브로 이어감
            // 계속 반복
        }

        // 종료 처리(보스 사망 등)
        arrows.StopPattern();
        //bossShield.SetShield(false);
        running = false;

        // TODO: 보스 사망 연출/클리어 처리
    }
}