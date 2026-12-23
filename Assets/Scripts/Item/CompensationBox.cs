using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CompensationBox : MonoBehaviour
{
    Animator animator;
    Transform dropPoint;
    Collider2D coll;

    [Header("# 스크립트")]
    public StageManager stageManager;

    [Header("# Setting")]
    public string boxName;
    public Vector3 showPos;
    public bool isOpen = false;
    public bool isUse = false;
    public int curStageKill = 0;

    [Header("# Gold")]
    public ObjectPooler goldPooler;
    [SerializeField] private float tossForceMin = 3f;   // 최소 튀어오르는 힘
    [SerializeField] private float tossForceMax = 5f;   // 최대 튀어오르는 힘

    [Header("# Item")]
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private ItemData[] itemDatas;
    [SerializeField] private float dropSpacing = 1.5f;

    void Awake()
    {
        dropPoint = gameObject.GetComponent<Transform>();
        animator = GetComponent<Animator>();
        coll = gameObject.GetComponent<Collider2D>();

        isUse = false;
    }

    void OnEnable()
    {
        //#. 초기화. 상자 잠구기
        coll.enabled = false;
        isUse = false;
        gameObject.GetComponent<SpriteRenderer>().color = Color.black;
    }

    void Update()
    {
        //#. 해당 스테이지 킬 수 만족하면 보상 rock 해제
        if (stageManager.stageIndex == 6 || stageManager.stageIndex == 13)
        {
            if (stageManager.stageIndex == 6)
            {
                curStageKill = stageManager.shopAgo_1[0].curStageKill;
            }
            else
            {
                curStageKill = stageManager.shopAgo_2[0].curStageKill
                             + stageManager.shopAgo_2[0].bigSpawner.Count;
            }
        }
        else
        {
            if (stageManager.stageIndex >= 7)
            {
                curStageKill = stageManager.goldStage[stageManager.stageIndex].curStageKill
                             + stageManager.goldStage[stageManager.stageIndex].bigSpawner.Count;
            }
            else
            {
                curStageKill = stageManager.goldStage[stageManager.stageIndex].curStageKill;
            }
        }

        if (PlayerManager.instance.killCount >= curStageKill)
        {
            coll.enabled = true;
            gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        }

        //#. 사용
        if (isOpen && Input.GetKeyDown(KeyCode.F))
        {
            animator.SetTrigger("isOpen");
            CompensationItem();
            NPC.npc.HidePrompt();
            isUse = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (isUse) return; // 2중 사용 금지

            isOpen = true;
            
            NPC.npc.ShowPrompt("상호 작용", transform.position + showPos, Vector2.zero);
        }
    }


    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isOpen = false;
            NPC.npc.HidePrompt();
        }
    }

    void CompensationItem()
    {
        if (isUse) return; // 2중 사용 금지

        SoundManager.instance.SoundPlayer(SoundType.BoxOpen); // 사운드

        //#. 아이템 상자별 다른 로직
        switch (boxName)
        {
            case "GoldBox":
                GoldDrop();
                break;
            case "ItemBox":
                ItemDrop();
                break;
        }
    }

    //#. GoldBox
    void GoldDrop()
    {
        int goldCount = Random.Range(20, 40);
        for (int i = 0; i < goldCount; i++)
        {
            float angle = Random.Range(75f, 105f) * Mathf.Deg2Rad;
            float force = Random.Range(tossForceMin, tossForceMax);
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

            // 풀에서 꺼내고 위치·힘 설정
            PlayerManager.instance.objectPooler.GoldSpawn(transform.position, dir * force);
        }
    }

    //#. ItemBox
    void ItemDrop()
    {
        List<ItemData> dropList = new List<ItemData>();
        List<int> usedIndices = new List<int>();

        // 1. 드롭할 아이템 3개 랜덤 선택 (중복 없이)
        while (dropList.Count < 3)
        {
            int rand = Random.Range(0, itemDatas.Length);
            if (usedIndices.Contains(rand)) continue;

            usedIndices.Add(rand);
            dropList.Add(itemDatas[rand]);
        }

        // 2. 아이템 프리팹 3개 생성
        for (int i = 0; i < dropList.Count; i++)
        {
            Vector3 start = dropPoint.position;
            Vector3 end = dropPoint.position + Vector3.right * (i - 1) * dropSpacing;

            GameObject itemObj = Instantiate(itemPrefab, start, Quaternion.identity);

            // 3. 해당 오브젝트에 ItemData 적용
            Item item = itemObj.GetComponent<Item>();
            PlayerManager.instance.playerInventory.GetBoxItem(item); // 임시 저장
            item.itemData = dropList[i];
            item.itemIndex = i;

            //4. 아이템 상자에서 튀어나오는 연출 
            StartCoroutine(MoveWithArc(itemObj.transform, start, end, 1.2f, 0.6f));
        }
    }

    //#. ItemBox ItemSmoothDrop
    IEnumerator MoveWithArc(Transform obj, Vector3 start, Vector3 end, float height, float duration)
    {
        float elapsed = 0f;

        while(elapsed < duration)
        {
            float t = elapsed / duration;
            float yOffset = 4 * height * t * (1 - t); //포물선

            obj.position = Vector3.Lerp(start, end, t) + Vector3.up * yOffset;

            elapsed += Time.deltaTime;
            yield return null;
        }
        obj.position = end;

        Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;
    }
}
