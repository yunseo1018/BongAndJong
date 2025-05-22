using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    [Header("팝업 띄울 오프셋")]
    public Vector3 worldOffset = new Vector3(0, -2f, 0);

    [Header("팝업에 표시할 메시지")]
    public string massage = "들어가기";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            NPC.npc.ShowPrompt(massage, transform.position + worldOffset);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            NPC.npc.HidePrompt();
    }
}
