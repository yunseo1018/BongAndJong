using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomItemShop : MonoBehaviour
{
    [Header("# Setting")]
    public Vector3 npcPos;
    public Animator soldOut;
    bool itemSoldOut = false;

    [Header("# 아이템 교체")]
    public Item[] items;
    public List<ItemData> itemList = new List<ItemData>();
    public Transform[] boxPos;
    public GameObject itemPrefab;

    [Header("# 아이템 가격, 재입고 횟수")]
    public int changeCount = 0;
    public int price;
    private bool isChange = false;

    void Start()
    {
        ItemShuffle();
    }

    void Update()
    {
        ChangeCost();
        SoldOut();

        //#. 매진 아닐때만 사용가능
        if (isChange && Input.GetKeyDown(KeyCode.F) && !itemSoldOut)
        {
            changeCount += 1;
            ChangeCost();
            ItemChange();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(itemSoldOut) { return; } // 매진 되면 리턴

        if (collision.CompareTag("Player"))
        {
            isChange = true;
            NPC.npc.ShowPrompt($"재입고(${price})", transform.position + npcPos, new Vector2(100,0));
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
        int myGold = PlayerManager.instance.totalGold;

        //#. 교체
        if (myGold >= price)
        {
            ItemShuffle();

            //#. 가격차감, 가격인상, 사운드
            SoundManager.instance.SoundPlayer(SoundType.Gold);
            PlayerManager.instance.totalGold -= price;

            //#. NPC Update
            NPC.npc.ShowPrompt($"재입고(${price})", transform.position + npcPos, new Vector2(0, 0));
        }
        else
        {
            Debug.Log("돈 모자름..");
        }
    }

    //#. 아이템 섞기
    void ItemShuffle()
    {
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

            if (items[i] == null) continue;//#. 아이템 먹었으면 무시
            items[i].itemData = itemList[randomItem[i]];
            items[i].SpriteUpdate();
        }
    }

    //#. 재입고 가격 정하기
    void ChangeCost()
    {
        switch (changeCount)
        {
            case 0:
                price = 100;
                break;
            case 1:
                price = 150;
                break;
            case 2:
                price = 200;
                break;
            case 3:
                price = 250;
                break;
            case 4:
                price = 300;
                break;
            case 5:
                price = 350;
                break;
            case 6:
                price = 400;
                break;
            case 7:
                price = 450;
                break;
            default:
                price = 500;
                break;
        }
    }

    //#. 매진
    void SoldOut()
    {
        if (itemSoldOut) { return; }

        int itemNull = 0;

        foreach (var item in items)
        {
            if (item == null)
            {
                itemNull++;
            }
        }

        //#. SoldOut
        if (itemNull == 3)
        {
            soldOut.SetTrigger("SoldOut");
            itemSoldOut = true;
        }
    }

    //#. 아이템 팔렸으면 팔린곳 찾아서 아이템 재입고 해주기
    //void ItemRestocking()
    //{
    //    for(int i = 0; i < items.Length; i++)
    //    {
    //        if (items[i] == null)
    //        {
    //            Vector3 itemPos = boxPos[i].position + new Vector3(0f, 0.88f, 0f);
    //            GameObject item = Instantiate(itemPrefab, itemPos, Quaternion.identity ,boxPos[i]);
    //            items[i] = item.GetComponent<Item>();
    //        }
    //    }
    //}
}
