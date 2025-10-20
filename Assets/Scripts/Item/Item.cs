using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    public ItemData itemData;
    public ItemNPC itemNpc;
    public bool isPlayerInRange = false;
    public int itemID; //#. 0: Drop 1: Box
    private bool positionFixed = false; // 한 번 정해지면 고정

    [Header("Item PickUp")]
    public Collider2D coll;
    public Image fKeyImage;
    public float fKeyHoldTimer;
    public float HoldTime = 3;
    public int itemIndex;

    private bool itemDestroy = false;

    void Start()
    {
        itemNpc = InventoryUI.instance.itemNpc;
        coll = GetComponent<Collider2D>();

        // 드랍된 아이템의 아이콘 적용
        SpriteUpdate();

        fKeyImage = itemNpc.fKeyImages[itemIndex];
    }


    void OnEnable()
    {
        itemDestroy = false;
        Invoke("CollEnable", 1f);
    }

    void Update()
    {
        PickUpItemKey();

        if (InventoryUI.instance.isScene && !itemDestroy && itemID == 1)
            ItemSell();

    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;
            fKeyImage = itemNpc.fKeyImages[itemIndex = itemIndex > 2 ? 2 : 0];

            fKeyImage.color = new Color(1, 1, 1, 1);
            
            if (!positionFixed)
            {
                // 한번 충돌한 아이템 저장 갱신
                PlayerManager.instance.playerInventory.GetShopItem(this);

                Vector3 offset = Vector3.zero;

                // 플레이어와 내 위치 비교 → 왼쪽/오른쪽 배치 결정
                if (collision.transform.position.x < transform.position.x)
                    offset = new Vector3(2.5f, 3f, 0); // 플레이어 왼쪽 → 패널 오른쪽
                else
                    offset = new Vector3(-2.5f, 3f, 0); // 플레이어 오른쪽 → 패널 왼쪽

                Vector3 panelPos = transform.position + offset;

                itemNpc.ShowPrompt(itemData, panelPos, itemID);
                positionFixed = true; // 고정!
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            fKeyImage.color = new Color(1, 1, 1, 0);
            fKeyImage = itemNpc.fKeyImages[itemIndex + 1]; // 이미지 임시 교체/ 잠깐만 보관하는 느낌 
            isPlayerInRange = false;
            positionFixed = false; // 다음 진입 시 재판단 가능하게

            // NPC
            itemNpc.HidePrompt();
        }
    }

    void PickUpItemKey()
    {
        bool invenActive = InventoryUI.instance.active;
        bool isItemChange = PlayerManager.instance.playerInventory.isReplacing;
        bool isShop = InventoryUI.instance.isShop;
        bool isEsc = InventoryUI.instance.isEsc;

        if (invenActive && isShop && isEsc) return;

        // ShopItem
        if (isPlayerInRange && itemID == 0) 
        {
            // 아이템 교체 아닐때만
            if (Input.GetKeyDown(KeyCode.F) && !isItemChange)
            {
                GetItem();
            }

        }

        // BoxItem
        if (isPlayerInRange && itemID == 1)
        {
            if (Input.GetKey(KeyCode.F))
            {
                fKeyHoldTimer += Time.deltaTime;
                fKeyImage.fillAmount = fKeyHoldTimer / HoldTime;

                if (fKeyHoldTimer >= HoldTime)
                {
                    PlayerManager.instance.ItemSell(itemData); //아이템 판매 가격 Get
                    PlayerManager.instance.playerInventory.ItemSelectDestroy(); // 3초 이상 누르면 파괴
                    SoundManager.instance.SoundPlayer(SoundType.Gold);
                    fKeyHoldTimer = 0f;
                    fKeyImage.fillAmount = 1f;
                }
            }
            else if (Input.GetKeyUp(KeyCode.F) && !isItemChange)// 아이템 교체 아닐때만
            {
                // 아주 짧게 눌렀을 경우만 줍기
                if (fKeyHoldTimer > 0f && fKeyHoldTimer <= 0.1f)
                {
                    fKeyImage.fillAmount = 1f;
                    GetItem(); // 줍기
                    return;
                }

                // 그 외는 아무 것도 안 함 (취소)
                fKeyHoldTimer = 0f;
                fKeyImage.fillAmount = 1f;
            }
        }
        else
        {
            // 영역을 벗어난 경우에도 초기화만
            fKeyHoldTimer = 0f;
            fKeyImage.fillAmount = 1f;
        }
    }

    public void GetItem()
    {
        switch (itemID)
        {
            case 0: //#. ShopItem
                if (PlayerManager.instance.totalGold >= itemData.price)
                {
                    PlayerManager.instance.playerInventory.AddItem(itemData, itemID);
                    
                    if (PlayerManager.instance.playerInventory.isReplacing)
                    {
                        // 교체할지, 중단할지 판단
                        PlayerManager.instance.playerInventory.GetShopItem(this);
                    }
                    else
                    {
                        PlayerManager.instance.totalGold -= itemData.price;
                        SoundManager.instance.SoundPlayer(SoundType.Gold);
                        Destroy(gameObject); // 아이템 제거
                    }
                }
                else
                {
                    Debug.Log("돈이 모자름..");
                }
                break;
            case 1: //#. BoxItem
                PlayerManager.instance.playerInventory.AddItem(itemData, itemID);
                
                if (PlayerManager.instance.playerInventory.isReplacing)
                {
                    // 교체할지, 중단할지 판단
                    PlayerManager.instance.playerInventory.GetShopItem(this);
                }
                else
                {
                    SoundManager.instance.SoundPlayer(SoundType.SlotMove);
                    DestroyItem(); // 보기 3개중 선택하면 아이템 제거
                }
                break;
        }
    }

    void DestroyItem()
    {
        List<Item> items = PlayerManager.instance.playerInventory.boxItem;
        foreach (Item item in items)
        {
            Destroy(item.gameObject);
        }

        //#. 초기화
        PlayerManager.instance.playerInventory.boxItem.Clear();
    }

    //#. 박스 아이템 드랍중에 씬체인지 알아서 교체
    public void ItemSell()
    {
        if (gameObject.activeSelf)
        {
            PlayerManager.instance.ItemSell(itemData); //아이템 판매 가격 Get
            SoundManager.instance.SoundPlayer(SoundType.Gold);
            itemDestroy = true;
            Destroy(gameObject);
        }
    }

    void CollEnable()
    {
        coll.enabled = true;
    }

    public void SpriteUpdate()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.sprite = itemData.icon;
    }
}
