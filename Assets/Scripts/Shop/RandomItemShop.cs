using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RandomItemShop : MonoBehaviour
{
    public Vector3 npcPos;

    [Header("# 아이템 교체")]
    public Item[] items;
    public List<ItemData> itemList = new List<ItemData>();
    public Transform[] boxPos;
    public GameObject itemPrefab;

    [Header("# 아이템 가격, 재입고 횟수")]
    public int changeCount = 0;
    public int price;
    private bool isChange = false;

    void Awake()
    {
        
    }

    void Update()
    {
        ChangeCost();

        if (isChange && Input.GetKeyDown(KeyCode.F))
        {
           ItemChange();
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isChange = true;
            NPC.npc.ShowPrompt($"재입고({price})", transform.position + npcPos, 5f);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isChange = false;
            NPC.npc.HidePrompt();
        }
    }

    //#. 재입고
    void ItemChange()
    {
        int myGold = PlayerManager.instace.totalGold;

        //#. 교체
        if (myGold >= price)
        {
            //#. 빈곳 찾아서 재입고
            ItemRestocking();

            List<int> allList = new List<int>();

            //#. itemList만큼 채우기
            for (int i = 0; i < itemList.Count; i++)
            {
                allList.Add(i);
            }

            List<int> randomItem = new List<int>();

            //#. 랜덤값 중복없이 뽑기, 아이템 업데이트
            for (int i = 0; i < items.Length; i++)
            {
                int random = Random.Range(0, allList.Count);
                randomItem.Add(allList[random]);
                allList.RemoveAt(random);
                items[i].itemData = itemList[randomItem[i]];
                items[i].SpriteUpdate();
            }

            //#. 가격차감, 가격인상, 사운드
            SoundManager.instance.SoundPlayer(SoundType.Gold);
            PlayerManager.instace.totalGold -= price;
            changeCount++;
        }
        else
        {
            Debug.Log("돈 모자름..");
        }
    }

    //#. 재입고 가격 정하기
    void ChangeCost()
    {
        switch (changeCount)
        {
            case 0:
                price = 350;
                break;
            case 1:
                price = 420;
                break;
            case 2:
                price = 580;
                break;
            case 3:
                price = 730;
                break;
            case 4:
                price = 960;
                break;
            case 5:
                price = 1050;
                break;
            case 6:
                price = 1200;
                break;
        }
    }

    //#. 아이템 팔렸으면 팔린곳 찾아서 아이템 재입고 해주기
    void ItemRestocking()
    {
        for(int i = 0; i < items.Length; i++)
        {
            if (items[i] == null)
            {
                Vector3 itemPos = boxPos[i].position + new Vector3(0f, 0.88f, 0f);
                GameObject item = Instantiate(itemPrefab, itemPos, Quaternion.identity ,boxPos[i]);
                items[i] = item.GetComponent<Item>();
            }
        }
    }
}
