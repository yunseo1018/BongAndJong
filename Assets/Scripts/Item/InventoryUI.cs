using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI instance;

    [Header("Panel")]
    public GameObject inventoryPanel;
    [HideInInspector] public bool active = false;

    [Header("아이템")]
    public RectTransform selector; // 선택 외곽선 이미지
    public List<RectTransform> itemSlots;
    public Image selectedSlotIcon;     // 오른쪽 큰 이미지
    public Sprite emptySlotSprite;
    public Text itemNameText;
    public Text itemDescText;
    public Text itemEffectText;
    public Text itemTierText;

    private int currentIndex = 0;
    private int rowSize = 3;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void OnEnable()
    {
        currentIndex = 0;
        MoveSelector();

        if (PlayerInventory.instance.items.Count > 0)
        {
            UpdateDetail(PlayerInventory.instance.items[0]);
        }
    }

    void Update()
    {
        InventoryPanel();

        if (!active) return;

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

            if (PlayerInventory.instance.items.Count > currentIndex)
                UpdateDetail(PlayerInventory.instance.items[currentIndex]);
            else
                ClearDetail();
        }
    }

    // 선택 동그라미
    void MoveSelector()
    {
        selector.position = itemSlots[currentIndex].position;
    }

    // 현재 선택된 아이템 정보
    void UpdateDetail(ItemData item)
    {
        selectedSlotIcon.sprite = item.icon;
        selectedSlotIcon.color = (item.icon != null) ? Color.white : new Color(1, 1, 1, 0.3f);

        itemNameText.text = item.itemName;
        itemDescText.text = item.description;
        itemEffectText.text = item.effect;
        itemTierText.text = item.tier.ToString(); // 등급: 일반, 희귀, 전설, ...
    }

    // 빈공간
    void ClearDetail()
    {
        selectedSlotIcon.sprite = emptySlotSprite;

        itemNameText.text = "빈 슬롯";
        itemDescText.text = "";
        itemEffectText.text = "";
        itemTierText.text = "";
    }

    public void UpdateInventoryDisplay(List<ItemData> items)
    {
        for (int i = 0; i < itemSlots.Count; i++)
        {
            Image image = itemSlots[i].GetComponent<Image>();
            image.sprite = (i < items.Count) ? items[i].icon : emptySlotSprite;
        }

        if (items.Count > 0 && currentIndex < items.Count)
            UpdateDetail(items[currentIndex]);
        else
            ClearDetail();

        MoveSelector();
    }

    // 인벤토리 패널
    void InventoryPanel()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            active = !active;
            inventoryPanel.SetActive(active);
            if (active)
            {
                Time.timeScale = 0f;

                // ✅ 선택 인덱스 초기화 및 UI 강제 갱신
                currentIndex = 0;
                MoveSelector();

                if (PlayerInventory.instance != null &&
                    PlayerInventory.instance.items != null &&
                    PlayerInventory.instance.items.Count > 0)
                {
                    UpdateDetail(PlayerInventory.instance.items[currentIndex]);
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
    }
}
