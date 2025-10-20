using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI instance;

    public ItemNPC itemNpc;

    [Header("# Panel")]
    public GameObject miniMapCamera;
    public Animator miniAnim;

    [Header("# Panel")]
    public GameObject inventoryPanel;
    [HideInInspector] public bool active = false;

    [Header("# 아이템 UI 요소")]
    public RectTransform selector; // 선택 외곽선 이미지
    public List<RectTransform> itemSlots;
    public Image selectedSlotIcon;     // 오른쪽 큰 이미지
    public Sprite emptySlotSprite;
    public Text itemNameText;
    public Text itemDescText;
    public Text itemEffectText;
    public Text itemSynergyTypesText;
    public Text itemDestroyText;
    public Text curSynergyTypeText;
    public GameObject itemSellPanel;
    bool isSellPanel = true;

    [Header("# 아이템 삭제 관련")]
    public Image fKeyFillImage; // 드랍 게이지 UI 이미지
    public GameObject droppedItemPrefab; // 하나의 공용 프리팹
    public Transform playerTransform;    // 드랍 위치 기준

    [Header("# 아이템 교체 관련")]
    public bool isReplaceMode = false;
    private ItemData replaceItem;

    [Header("# 드랍 시간")]
    public float holdThreshold = 2f;     // 최소 누르는 시간 (초)
    private float fKeyHoldTime = 0f;     // F 키 누른 시간

    [Header("# Check")]
    public bool isInventory = false;
    public bool isShop = false;
    public bool isEsc = false;
    public bool isScene = false;
    public float waitEsc = 1f;

    private int currentIndex = 0;
    private int rowSize = 3;
    private int sellPrice = 0;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        currentIndex = 0;
        MoveSelector();

        if (PlayerManager.instance.playerInventory != null && 
            PlayerManager.instance.playerInventory.items != null &&
            PlayerManager.instance.playerInventory.items.Count > 0)
        {
            UpdateDetail(PlayerManager.instance.playerInventory.items[0]);
        }
        else
        {
            ClearDetail();
        }
    }

    void Update()
    {
        InventoryPanel();

        //#.미니맵 활성화 
        if (isInventory || isEsc || isShop)
        {
            miniMapCamera.SetActive(false);
            miniAnim.SetTrigger("isClose");
        }
        else // 비활성화
        {
            miniMapCamera.SetActive(true);
            miniAnim.SetTrigger("isOpen");
        }

        if (!active) return;

        if (PlayerManager.instance.playerInventory.isReplacing)
        {
            ReplaceInput();
        }
        else
        {
            ItemSellButton();
            Joystick();
        }
    }

    // 아이템 삭제 및 팔기
    void ItemSellButton()
    {
        // F 키 길게 누르기 처리
        if (Input.GetKey(KeyCode.F))
        {
            fKeyHoldTime += Time.unscaledDeltaTime;
            fKeyFillImage.fillAmount = fKeyHoldTime / holdThreshold; // 게이지 UI 업데이트

            // ItemSell
            if (fKeyHoldTime >= holdThreshold && PlayerManager.instance.playerInventory.items.Count > currentIndex)
            {
                SoundManager.instance.SoundPlayer(SoundType.Gold);
                ItemSell();
                fKeyHoldTime = 0f;
                if(PlayerManager.instance.playerInventory.items.Count > currentIndex)
                    UpdateDetail(PlayerManager.instance.playerInventory.items[currentIndex]);
                PlayerManager.instance.AllStatsUpgrade();
            }
        }
        else
        {
            fKeyHoldTime = 0f;
            fKeyFillImage.fillAmount = 1f;
        }
    }

    // 인벤토리 조이스틱
    void Joystick()
    {
        // 방향키 이동
        int prevIndex = currentIndex;

        // 방향키 이동 시 "행 경계"를 고려하여 이동 제한
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (currentIndex % rowSize != 0) // 왼쪽 끝이 아니면 왼쪽 이동
                currentIndex--;
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (currentIndex % rowSize != rowSize - 1 && currentIndex + 1 < itemSlots.Count) // 오른쪽 끝 아님
                currentIndex++;
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (currentIndex - rowSize >= 0) // 첫 줄이 아니면 위로 이동
                currentIndex -= rowSize;
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (currentIndex + rowSize < itemSlots.Count) // 마지막 줄 아니면 아래로 이동
                currentIndex += rowSize;
        }

        if (prevIndex != currentIndex)
        {
            MoveSelector();
            SoundManager.instance.SoundPlayer(SoundType.SlotMove);

            if (PlayerManager.instance.playerInventory.items.Count > currentIndex)
                UpdateDetail(PlayerManager.instance.playerInventory.items[currentIndex]);
            else
                ClearDetail();
        }
    }

    // 선택 동그라미
    void MoveSelector()
    {
        selector.position = itemSlots[currentIndex].position;
    }

    // 현재 선택된 아이템 정보(슬롯에 아이템이 있을때)
    void UpdateDetail(ItemData item)
    {
        sellPrice = itemNpc.ItemSellText(item); // 아이템 판매 가격 가져오기
        selectedSlotIcon.sprite = item.icon;
        selectedSlotIcon.color = (item.icon != null) ? Color.white : Color.clear;
        selectedSlotIcon.SetNativeSize();

        itemNameText.text = item.itemName;
        itemDescText.text = item.description;
        itemEffectText.text = item.effect;
        itemSynergyTypesText.text = item.synergyTypes.Count > 1 ? $"{item.synergyTypes[0]}, {item.synergyTypes[1]}"
                                    : item.synergyTypes[0].ToString(); // 등급: 일반, 희귀, 전설, ...
        curSynergyTypeText.text = "현재 시너지 타입 : " + PlayerManager.instance.playerInventory.CurSynergyType();
        itemDestroyText.text = $"파괴하기 (${sellPrice})";

        if (isSellPanel) { itemSellPanel.SetActive(true); }
        else { itemSellPanel.SetActive(false); }
    }

    // 빈공간(슬롯에 아이템이 없을때) 초기화
    void ClearDetail()
    {
        selectedSlotIcon.sprite = emptySlotSprite;
        selectedSlotIcon.color = Color.clear;

        itemNameText.text = "빈 슬롯";
        itemDescText.text = "";
        itemEffectText.text = "";
        itemSynergyTypesText.text = "";
        itemDestroyText.text = "";
        if (PlayerManager.instance.playerInventory.items.Count == 0)
        {
            curSynergyTypeText.text = "현재 시너지 타입 : 없음";
        }
        else
        {
            curSynergyTypeText.text = "현재 시너지 타입 : " + PlayerManager.instance.playerInventory.CurSynergyType();

        }
        itemSellPanel.SetActive(false);
    }

    public void UpdateInventoryDisplay(List<ItemData> items)
    {
        for (int i = 0; i < itemSlots.Count; i++)
        {
            Image image = itemSlots[i].GetComponent<Image>();
            image.sprite = (i < items.Count) ? items[i].icon : emptySlotSprite;
            image.color = (i < items.Count) ? Color.white : Color.clear;
            image.SetNativeSize();
        }

        if (items.Count > 0 && currentIndex < items.Count)
            UpdateDetail(items[currentIndex]);
        else
            ClearDetail();

        MoveSelector();
    }

    // 아이템 판매하기
    void ItemSell()
    {
        if (PlayerManager.instance.playerInventory.items.Count <= currentIndex) return;

        ItemData itemToDrop = PlayerManager.instance.playerInventory.items[currentIndex];
        
        PlayerManager.instance.ItemSell(itemToDrop); // 아이템 판매하기

        // 인벤토리에서 제거
        PlayerManager.instance.playerInventory.items.RemoveAt(currentIndex);

        // UI 갱신(체력, 스택 최대량 등등..)
        PlayerManager.instance.statsAgency.RecalculateAll();

        // 인벤토리 갱신 (자동 정렬)
        UpdateInventoryDisplay(PlayerManager.instance.playerInventory.items);
        PlayerManager.instance.playerInventory.RecalculateSynergies();
    }

    // 인벤토리 패널
    void InventoryPanel()
    {
        bool isReplacing = PlayerManager.instance.playerInventory.isReplacing;

        // 인벤토리 사용가능 : 스탯 패널 비활성화되있을때, 아이템 교체중이 아닐때. 
        if (!isShop && !isReplacing && !isEsc && !isScene && Input.GetKeyDown(KeyCode.Tab))
        {
            active = !active;
            isInventory = active;
            inventoryPanel.SetActive(active);

            if (active)
            {
                SoundManager.instance.SoundPlayer(SoundType.SlotMove);
                Time.timeScale = 0f;

                // 선택 인덱스 초기화 및 UI 강제 갱신
                currentIndex = 0;
                MoveSelector();

                if (PlayerManager.instance.playerInventory.items != null &&
                    PlayerManager.instance.playerInventory.items.Count > 0)
                {
                    UpdateDetail(PlayerManager.instance.playerInventory.items[currentIndex]);
                }
                else
                {
                    ClearDetail();
                }
            }
            else
            {
                Time.timeScale = 1f;
            }
        }
        //else if (Input.GetKeyDown(KeyCode.Escape))
        //{
        //    active = false;
        //    inventoryPanel.SetActive(active);
        //    StartCoroutine(WaitEsc());
        //    Time.timeScale = 1f;
        //}
    }

    // 인벤토리 꽉 찼을때 아이템 먹을시 인벤토리창 활성화
    public void ShowInventoryReplaceMode(ItemData newItem, List<ItemData> items)
    {
        active = true;
        isSellPanel = false; 
        inventoryPanel.SetActive(active);
        isInventory = active;
        Time.timeScale = 0f;
        replaceItem = newItem;
        currentIndex = 0;
        MoveSelector();
        UpdateDetail(items[currentIndex]);
        // 교체할 아이템이랑, 교체하는 아이템 두개를 보여줄지 고민중. 현재는 위에처럼 첫번째 UI만 보여줌 
        // UpdateDetail(replaceItem);
    }


    // 슬롯 꽉찼을때 교체할 아이템 선택하기 => 교체할 슬롯 번호 전달 
    void ReplaceInput()
    {
        Joystick();

        if (Input.GetKeyDown(KeyCode.Return))
        {
            isReplaceMode = true;
            isInventory = false;
            PlayerManager.instance.playerInventory.ItemSelectDestroy();
            PlayerManager.instance.playerInventory.ConfirmReplace(currentIndex);
            HideInventoryPanel();
        }

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            isReplaceMode = false;
            PlayerManager.instance.playerInventory.CancelReplace();
            HideInventoryPanel();
            StartCoroutine(WaitEsc());
        }
    }

    // 교체 후 인벤토리 비활성화
    public void HideInventoryPanel()
    {
        active = false;
        isSellPanel = true;
        inventoryPanel.SetActive(active);
        Time.timeScale = 1f;
        replaceItem = null;
    }

    // esc 중복 방지를 위해 시간 확보
    IEnumerator WaitEsc()
    {
        yield return new WaitForSeconds(waitEsc);
        isInventory = false;
    }
}
