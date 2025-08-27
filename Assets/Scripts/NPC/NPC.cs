using UnityEngine;
using UnityEngine.UI;

public class NPC : MonoBehaviour
{
    public static NPC npc;

    [Header("NPC 패널")]
    [SerializeField] private RectTransform promptPanel;
    [SerializeField] private RectTransform promptSize;
    [SerializeField] private Text promptText;


    void Awake()
    {
        npc = this;
        promptPanel.gameObject.SetActive(false);
    }

    /// <summary>어디에서든 호출: 메시지와 월드 위치만 넘겨준다</summary>
    public void ShowPrompt(string message, Vector3 worldPos, float expandPx)
    {
        // 1) 메시지 세팅
        promptText.text = message;

        // 2) 패널 위치에 월드 좌표 대입
        promptPanel.position = worldPos;

        // 3) 현재 폭 가져와서 + expandPx
        Vector2 size = promptSize.sizeDelta;
        size.x = size.x + expandPx;   // 기존 폭에서 확장
        promptSize.sizeDelta = size;

        // 4) 패널 활성화
        promptPanel.gameObject.SetActive(true);
    }

    public void HidePrompt()
    {
        if (promptPanel == null) return;
        promptPanel.gameObject.SetActive(false);
    }
}

