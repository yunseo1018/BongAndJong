using UnityEngine;
using UnityEngine.UI;

public class NPC : MonoBehaviour
{
    public static NPC npc;

    public ItemNPC itemNpc;

    [Header("NPC 패널")]
    [SerializeField] private RectTransform promptPanel;
    [SerializeField] private RectTransform promptSize;
    [SerializeField] private Text promptText;
    private Vector2 basicPanelSize;

    void Awake()
    {
        npc = this;
        basicPanelSize = promptSize.sizeDelta;
        promptPanel.gameObject.SetActive(false);
    }

    /// <summary>어디에서든 호출: 메시지와 월드 위치만 넘겨준다</summary>
    public void ShowPrompt(string message, Vector3 worldPos, Vector2 sizeDelta)
    {
        // 1) 메시지 세팅
        promptText.text = message;

        // 2) 패널 위치에 월드 좌표 대입
        promptPanel.position = worldPos;

        promptSize.sizeDelta =  promptSize.sizeDelta + sizeDelta;

        // 3) 패널 활성화
        promptPanel.gameObject.SetActive(true);
    }

    public void HidePrompt()
    {
        if (promptPanel == null) return;
        promptSize.sizeDelta = basicPanelSize;
        promptPanel.gameObject.SetActive(false);
    }
}

