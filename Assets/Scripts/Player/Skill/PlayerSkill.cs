using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerSkill : MonoBehaviour
{
    [Header("물리, 스킬진행시간")]
    public Collider2D[] skillColliders;
    public float[] skillDurations;

    [Header("스킬 쿨타임")]
    public bool skill1;
    public bool skill2;
    public bool skill3;
    public float timer1;
    public float timer2;
    public float timer3;

    [Header("스킬 UI")]
    public Image parrying;
    public bool useParrying;

    StackManager stackManager;
    Animator animator;
    Rigidbody2D rb;
    [HideInInspector] public bool useSkill = true;
  
    void Start()
    {
        stackManager = PlayerManager.instace.stackHP;
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        foreach (var skill in skillColliders)
        {
            skill.enabled = false;
        }

        timer1 = 100;
        timer2 = 100;
        timer3 = 100;
    }

    void Update()
    {
        bool isInven = InventoryUI.instance.inInventory;
        bool isShop = InventoryUI.instance.isShop;
        bool isEsc = InventoryUI.instance.isEsc;

        //#. 인벤토리 창 열었을때 행동 금지
        if (!isInven && !isShop && !isEsc)
        {
            UseSkill();
        }

        SkillReuse();
    }

    void UseSkill()
    {
        //#. 시전중인 스킬 사용이 끝나야지 다음스킬 사용가능!
        if (useSkill)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                Skill(0);//#. 기본공격
                animator.SetTrigger("isAttack");
                SoundManager.instance.SoundPlayer(SoundType.Attack);
            }

            if (skill2 && Input.GetKeyDown(KeyCode.W))
            {
                animator.SetTrigger("isParrying");
                Skill(1);//#. 패링
                useParrying = true;
                timer2 = 0;
            }

            if (Input.GetKeyDown(KeyCode.Q))
            {
                if (stackManager.currentStackHP >= 20)
                {
                    Skill(2);//#. 특수공격
                    animator.SetTrigger("isJong");
                    stackManager.Boom();
                }
                else
                    Debug.Log("스택 부족..");
            }
        }
    }


    void Skill(int index)
    {
        if(index < skillColliders.Length)
        {
            useSkill = false;

            AdjustSkillColliderDirection(skillColliders[index]);//#. 방향 맞추기
            StartCoroutine(EnableSkillCollider(index));//#. 콜라이더 활성화
        }
    }

    // 스킬 재사용시간
    void SkillReuse()
    {
        timer1 += Time.deltaTime;
        timer2 += Time.deltaTime;
        timer3 += Time.deltaTime;

        skill2 = timer2 >= 5;

        parrying.fillAmount = timer2 / 5;
    }

    //#. 스킬 사용시간
    IEnumerator EnableSkillCollider(int index)
    {
        skillColliders[index].enabled = true;
        yield return new WaitForSeconds(skillDurations[index]);
        skillColliders[index].enabled = false;
        useParrying = false;
        useSkill = true;
    }

    //#. 스킬 콜라이더 플레이어 바라보는 방향에 맞게 시전
    void AdjustSkillColliderDirection(Collider2D collider)
    {
        Vector3 localPos = collider.transform.localPosition;

        if(transform.localScale.x < 0)//#. 왼쪽
        {
            localPos.x = -Mathf.Abs(localPos.x);
        }
        else//#. 오른쪽
        {
            localPos.x = Mathf.Abs(localPos.x);
        }

        collider.transform.localPosition = localPos;
    }
}
