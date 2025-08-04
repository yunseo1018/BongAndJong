using System.Collections;
using UnityEngine;

public class PlayerSkill : MonoBehaviour
{
    [Header("물리, 스킬사용시간")]
    public Collider2D[] skillColliders;
    public float[] skillDurations;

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
    }

    void Update()
    {
        bool inventory = InventoryUI.instance.active;

        //#. 인벤토리 창 열었을때 행동 금지
        if (!inventory)
        {
            UseSkill();
        }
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
            }

            if (Input.GetKeyDown(KeyCode.W))
            {
                animator.SetTrigger("isParrying");
                Skill(1);//#. 패링
            }

            if (Input.GetKeyDown(KeyCode.Q))
            {
                if (stackManager.currentStackHP >= 0 )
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

    //#. 스킬 사용시간
    IEnumerator EnableSkillCollider(int index)
    {
        skillColliders[index].enabled = true;
        yield return new WaitForSeconds(skillDurations[index]);
        skillColliders[index].enabled = false;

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
