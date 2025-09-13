using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BigEnemyState
{
    Idle,
    Patrol,
    Chase,
    Attack,
    Die
}

public class BigEnemyAI : MonoBehaviour
{
    [Header("플레이어 추적 관련")]
    public Transform player;
    public float chaseRange = 5f;   //추적 시작 거리
    public float attackRange = 1f;  //공격 사거리
    public float speed = 2f;

    [Header("순찰 설정")]
    public float patrolRange = 10f;  //순찰 범위
    private Vector2 patrolTarget;   //순찰 목표 지정

    [Header("바닥 & 벽 감지")]
    public LayerMask groundLayer;
    public float wallCheckDistance = 0.5f;
    public float groundCheckDistance = 1f;

    [Header("근접 공격 설정")]
    [SerializeField] private float attackPrepTime = 1f;    // 1초 준비 딜레이
    [SerializeField] private float attackSlashTime = 0.5f;  // 휘두르는 모션 길이
    [SerializeField] private float attackMoveDistance = 0.1f; // 전진 거리
    private bool isAttacking = false;  // 이미 공격 중인지

    [Header("죽을 때 떨어뜨릴 골드")]
    [SerializeField] private GameObject goldPrefab;
    [SerializeField] private float tossForceMin = 3f;   // 최소 튀어오르는 힘
    [SerializeField] private float tossForceMax = 5f;   // 최대 튀어오르는 힘

    [Header("나머지")]
    public PlayerHP playerHP;
    [SerializeField] private RectTransform healthBarCanvas;

    private EnemyState BigEnemyState = EnemyState.Idle;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
