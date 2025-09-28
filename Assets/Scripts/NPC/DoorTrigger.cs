using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    [Header("# 스크립트")]
    public FadeController fade;
    public StageManager stageManager;
    public CompensationBox compensationBox;
    public Gold gold;
    public Postion postion;

    [Header("# 팝업 띄울 오프셋")]
    public Vector3 worldOffset = new Vector3(0, -2f, 0);

    [Header("# 팝업에 표시할 메시지")]
    public string massage = "들어가기";

    [Header("# Door Kind")]
    public int doorIndex = 0; // 0 = 골드 문, 1 = 아이템 문, 2 = 상점 문, 3 = 보스 문

    private Collider2D coll;
    private bool isPlayerIn = false;
    private bool isTransitioning = false;

    void Awake()
    {
        coll = GetComponent<Collider2D>();
    }

    void OnEnable()
    {
        //#. 해당 조건일때(1스테이지, 상점) 문 열기 
        if (stageManager.stageIndex < 0 ||
            stageManager.stageIndex == 7 ||
            stageManager.stageIndex == 14) return;

        //#. 초기화. 문 잠구기
        coll.enabled = false;
        gameObject.GetComponent<SpriteRenderer>().color = Color.black;
    }

    void Update()
    {
        //#. 열렸을때 F키 누르면 다음 스테이지
        if (isPlayerIn && !isTransitioning && Input.GetKeyDown(KeyCode.F))
        {
            //#. 아이템을 안먹고 스테이지 이동하면 자동으로 돈으로 Exchange
            if (PlayerManager.instance.playerInventory.boxItem.Count > 0)
            {
                for(int i = 0; i < 3; i++)
                {
                    Destroy(PlayerManager.instance.playerInventory.boxItem[i].gameObject);
                }

                //#. 초기화
                PlayerManager.instance.playerInventory.boxItem.Clear();

                //#. 화폐교환
                PlayerManager.instance.totalGold += 500;
            }

            //#. 수거
            gold.GetGold();
            postion.GetPostion();

            //#. 스테이지 관련
            isTransitioning = true;
            InventoryUI.instance.isInventory = true;

            // 페이드 시작, 다음 스테이지
            fade.StartFadeOutAndLoadScene(doorIndex);
        }
        
        //#. 시작 스테이지면 리턴
        if (stageManager.stageIndex < 0) return;

        //#. 플레이어가 보상 상자를 열면
        if (compensationBox.isUse)
        {
            coll.enabled = true;
            gameObject.GetComponent<SpriteRenderer>().color = Color.white;
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerIn = true;
            NPC.npc.ShowPrompt(massage, transform.position + worldOffset, Vector2.zero);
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

}
