using Cinemachine;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalStage : MonoBehaviour
{
    enum Phase { Cutscene, Spawning, PreArrowsWait, Arrows, Vulnerable, Ended }

    [Header("Refs")]
    public EnemyWaveSpawner waveSpawner;   // SpawnWave() => 이번 웨이브 총 마릿수(좌+우) 반환
    public ArrowPatternController arrows;        // 화살 패턴(텔레그래프에서 isSummon1 트리거)
    public BossEnemyHP bossHP;        // isDead만 사용
    public Animator bossAnim;      // isBarrier / isBreakBarrier / isSummon2

    [Header("Cinemachine")]
    public CinemachineVirtualCamera vcamPlayer;  // 플레이어용 VCam
    public CinemachineVirtualCamera vcamBoss;    // 보스 인트로 VCam
    public float bossHold = 1.2f;                // 보스 비추는 시간
    public float afterSwitchWait = 0.5f;         // VCam 전환 후 약간의 블렌드 대기

    [Header("Timings")]
    public float spawnToArrowsDelay = 5f;      // 스폰 후 화살 시작까지 텀
    public float waveInterval = 30f;     // 한 웨이브 최대 유지 시간
    public float shieldBreakDuration = 10f;     // 무방비 시간

    [Header("Start Delay")]
    public float activationDelay = 1f;   // ← 오브젝트 활성화 후 대기 시간(기본 1초)

    // 누적 스폰 합계(맵 시작 이후 지금까지 스폰된 전체 적 수)
    [Header("누적 스폰 에너미")] 
    [SerializeField] int spawnedSinceBase = 0;

    Coroutine loop;
    Coroutine delayCo;
    bool running;
    Phase phase = Phase.Cutscene;

    void OnEnable()
    {
        // 바로 시작하지 말고, activationDelay 만큼 기다렸다가 시작
        if (delayCo != null) StopCoroutine(delayCo);
        delayCo = StartCoroutine(DelayedIntroStart());

        PlayerManager.instance.isFinalScene = true;
    }

    void OnDisable()
    {
        if (delayCo != null) StopCoroutine(delayCo);
        delayCo = null;
        StopEncounter();
    }

    IEnumerator DelayedIntroStart()
    {
        // 비활성화되면 중도 중단
        float t = 0f;
        while (t < activationDelay)
        {
            if (!isActiveAndEnabled) yield break;
            t += Time.deltaTime;
            yield return null;
        }

        // 지연 후 컷신→전투 루틴
        if (isActiveAndEnabled)
            yield return StartCoroutine(IntroThenStart());  // ← 기존 코루틴 재사용
    }

    IEnumerator IntroThenStart()
    {
        arrows?.StopPattern();                 // 안전

        // 보스 비추기
        if (vcamBoss && vcamPlayer)
        {
            vcamBoss.Priority = 20;
            vcamPlayer.Priority = 10;
            yield return new WaitForSeconds(bossHold);
            bossAnim?.SetTrigger("isBarrier");     // 보호막 ON (컷신 느낌)
            yield return new WaitForSeconds(afterSwitchWait);

            // 전투 루틴 시작
            StartEncounter();

            // 플레이어로 복귀
            vcamPlayer.Priority = 20;
            vcamBoss.Priority = 10;
            if (afterSwitchWait > 0f) yield return new WaitForSeconds(afterSwitchWait);

            PlayerManager.instance.isFinalScene = false;
        }
        else
        {
            // VCam이 없다면 메인 카메라 블렌드는 생략(시네머신 사용하는 조건이니 보통 여기 안탐)
            yield return new WaitForSeconds(bossHold);
        }
    }

    public void StartEncounter()
    {
        if (running) return;
        running = true;
        spawnedSinceBase = 0; // 맵 단위 시작 기준 0
        loop = StartCoroutine(EncounterLoop());
    }

    public void StopEncounter()
    {
        if (!running) return;
        running = false;
        if (loop != null) StopCoroutine(loop);
        loop = null;

        arrows?.StopPattern();
    }

    IEnumerator EncounterLoop()
    {
        while (running)
        {
            if (bossHP && bossHP.isDead) break;

            // === Spawning: 스폰(화살 OFF, 스폰 연출) ===
            phase = Phase.Spawning;
            arrows?.StopPattern();
            bossAnim?.SetTrigger("isSummon2");      // 스폰 연출

            int waveAmount = waveSpawner ? waveSpawner.SpawnWave() : 0;   // 좌+우 합
            spawnedSinceBase += Mathf.Max(0, waveAmount);

            // === PreArrowsWait: 스폰 연출과 겹치지 않게 대기 ===
            phase = Phase.PreArrowsWait;
            yield return new WaitForSeconds(spawnToArrowsDelay);
            if (bossHP && bossHP.isDead) break;

            // === Arrows: 화살 패턴 가동 ===
            phase = Phase.Arrows;
            arrows?.StartPattern(); // 텔레그래프 시작마다 ArrowPattern 내부에서 isSummon1 호출

            float t = 0f;
            bool clearedEarly = false;

            // 웨이브 타이머 OR 누적 전멸 판정
            while (t < waveInterval)
            {
                if (bossHP && bossHP.isDead) { clearedEarly = false; break; }

                // 누적 전멸: 지금까지 스폰된 총합을 누적 킬이 따라잡았는가?
                if (spawnedSinceBase > 0 && PlayerManager.instance.killCount >= spawnedSinceBase)
                {
                    clearedEarly = true;
                    break;
                }

                t += Time.deltaTime;
                yield return null;
            }

            if (bossHP && bossHP.isDead) break;

            if (clearedEarly)
            {
                // === Vulnerable: 무방비(방어막 해제) ===
                phase = Phase.Vulnerable;
                arrows?.StopPattern();                    // 화살 중단
                bossAnim?.SetTrigger("isBreakBarrier");   // 방어막 해제

                // 10초 무방비
                float bt = 0f;
                while (bt < shieldBreakDuration)
                {
                    if (bossHP && bossHP.isDead) break;
                    bt += Time.deltaTime;
                    yield return null;
                }
                if (bossHP && bossHP.isDead) break;

                // 방어막 복구
                bossAnim?.SetTrigger("isBarrier");
                if (afterSwitchWait > 0f) yield return new WaitForSeconds(afterSwitchWait);
                // → 바로 다음 루프에서 다시 Spawning→Arrows 반복
            }

            // 전멸 실패(=waveInterval 만료)여도 다음 루프에서 추가 스폰(누적 합계 증가)
        }

        arrows?.StopPattern();
        phase = Phase.Ended;
        running = false;
        Invoke(nameof(GameClear), 5f);
    }

    void GameClear()
    {
        SceneManager.LoadScene(0);
    }
}