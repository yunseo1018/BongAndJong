using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MidBossAI : MonoBehaviour
{

    [Header("# Refs")]
    public Transform player;
    Animator anim;
    Rigidbody2D rb;

    [Header("# State")]
    public float chaseRange = 10f; //추격 시작 거리
    public float attackRange = 4f; // 공격 고려 거리
    public float moveSpeed = 2f;
    public float attackRecover = 1f;

    [Header("# 바닥 & 벽 감지")]
    public LayerMask groundLayer;
    public float wallCheckDistance = 0.5f;
    public float groundCheckDistance = 1f;

    [Header("# 죽을 때 떨어뜨릴 골드")]
    [SerializeField] private GameObject goldPrefab;
    [SerializeField] private float tossForceMin = 3f;   // 최소 튀어오르는 힘
    [SerializeField] private float tossForceMax = 5f;   // 최대 튀어오르는 힘

    [Header("# 기타")]
    public PlayerHP playerHP;
    [SerializeField] private RectTransform healthBarCanvas;


    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {

    }

    void Update()
    {

    }

}