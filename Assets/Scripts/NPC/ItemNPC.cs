using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemNPC : MonoBehaviour
{
    public static ItemNPC npcItem;



    [Header("NPC 패널")]
    [SerializeField] private RectTransform itemNpcPanel;
    [SerializeField] private Text itemName;
    [SerializeField] private Text description;
    [SerializeField] private Text tier;
    [SerializeField] private Text purchase;


    void Awake()
    {
        npcItem = this;
        itemNpcPanel.gameObject.SetActive(false);
    }

    public void ShowPrompt(ItemData data, Vector3 worldPos, int itemId)
    {
        // 1) 메시지 세팅
        itemName.text = data.itemName;       
        description.text = data.description;  
        tier.text = data.tier.ToString();

        if (itemId == 0)
        {
            purchase.text = $"구매하기 ($ {data.price})";
        }
        else if(itemId == 1)
        {
            purchase.text = "줍기";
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
}
