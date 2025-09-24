using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class ItemNPC : MonoBehaviour
{
    [Header("NPC 패널")]
    [SerializeField] private RectTransform itemNpcPanel;
    [SerializeField] private Text itemName;
    [SerializeField] private Text description;
    [SerializeField] private Text synergyType;

    [Header("ShopItem")]
    [SerializeField] private GameObject shopItemPanel;
    [SerializeField] private Text purchase;

    [Header("BoxItem")]
    [SerializeField] private GameObject dropItemPanel;
    [SerializeField] private Text pickUp;
    [SerializeField] private Text destroy;
    public Image[] fKeyImages;
    int sellPrice = 0;
    [SerializeField] public Item CurrentItem { get; private set; }


    void Awake()
    {
        itemNpcPanel.gameObject.SetActive(false);
    }

    public void ShowPrompt(ItemData data, Vector3 worldPos, int itemId)
    {
        // 1) 메시지 세팅
        sellPrice = ItemSellText(data);
        itemName.text = data.itemName;
        description.text = data.description + " /\n " + data.effect;
        synergyType.text = (data.synergyTypes != null && data.synergyTypes.Count > 0) ?
                           (data.synergyTypes.Count > 1 ? $"{data.synergyTypes[0]}, {data.synergyTypes[1]}"
                           : data.synergyTypes[0].ToString()) : " ";

        if (itemId == 0) //#. ShopItem
        {
            dropItemPanel.SetActive(false);
            shopItemPanel.SetActive(true);
            purchase.text = $"구매하기 (${data.price})";
        }
        else if (itemId == 1) //#. BoxItem
        {
            shopItemPanel.SetActive(false);
            dropItemPanel.SetActive(true);
            pickUp.text = "줍기";
            destroy.text = $"파괴하기 (${sellPrice})";
        }

        // 2) 패널 위치에 월드 좌표 대입
        itemNpcPanel.position = worldPos;

        // 3) 켜기
        itemNpcPanel.gameObject.SetActive(true);
    }

    public void HidePrompt()
    {
        if (itemNpcPanel == null) return;
        itemNpcPanel.gameObject.SetActive(false);
    }

    //#. 아이템별 판매가격 텍스트 반환
    public int ItemSellText(ItemData data)
    {
        int sellPrice = 0;
        sellPrice = 500;
        //switch (data.tier)
        //{
        //    case ItemTier.일반:
        //        sellPrice = 350;
        //        break;
        //    case ItemTier.희귀:
        //        sellPrice = 422;
        //        break;
        //    case ItemTier.전설:
        //        sellPrice = 545;
        //        break;
        //    case ItemTier.고대:
        //        sellPrice = 700;
        //        break;
        //}

        return sellPrice;
    }


    public void SetCurrentItem(Item item)
    {
        CurrentItem = item;
    }

    public bool IsCurrent(Item item)
    {
        return CurrentItem == item;
    }
}
