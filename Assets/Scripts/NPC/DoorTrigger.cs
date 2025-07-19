using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    [Header("팝업 띄울 오프셋")]
    public Vector3 worldOffset = new Vector3(0, -2f, 0);

    [Header("팝업에 표시할 메시지")]
    public string massage = "들어가기";

    [Header("이동할 씬 이름")]
    public string nextSceneName;

    private bool isPlayerIn = false;
    private bool isTransitioning = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerIn = true;
            NPC.npc.ShowPrompt(massage, transform.position + worldOffset);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerIn = false;
            NPC.npc.HidePrompt();
        }
    }

    void Update()
    {
        if(isPlayerIn && !isTransitioning && Input.GetKeyDown(KeyCode.F))
        {
            isTransitioning = true;

            // 페이드 시작
            FadeController fade = FindObjectOfType<FadeController>();
            fade.StartFadeOutAndLoadScene(nextSceneName);
        }
    }
}
