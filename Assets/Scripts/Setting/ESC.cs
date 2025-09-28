using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ESC : MonoBehaviour
{
    public GameObject escPanel;
    public GameObject settingPanel;
    bool isSetting = false;
    bool isActive = false;

    void Awake()
    {
        escPanel.transform.localScale = Vector3.zero;
    }

    void Update()
    {
        EscActive();
    }
    

    public void EscActive()
    {
        bool isReplacing = PlayerManager.instance.playerInventory.isReplacing;
        bool isShop = InventoryUI.instance.isShop;
        bool isInven = InventoryUI.instance.isInventory;

        //#. 아이템 교체, 아이템 샵, 인벤토리가 아닐때만
        if (Input.GetKeyDown(KeyCode.Escape) && !isReplacing && !isShop && !isInven)
        {
            SoundManager.instance.SoundPlayer(SoundType.SlotMove);

            if(isSetting) 
            {
                Setting(); 
                return; 
            }

            isActive = !isActive;
            InventoryUI.instance.isEsc = isActive;

        }

        //#. 활성화 비활성화
        if (isActive)
        {
            Time.timeScale = 0f;
            escPanel.transform.localScale = Vector3.one;
        }
        else if(!isActive && !isInven)
        {
            Time.timeScale = 1f;
            escPanel.transform.localScale = Vector3.zero;
        }
    }

    //#. 돌아가기
    public void Return()
    {
        SoundManager.instance.SoundPlayer(SoundType.SlotMove);
        isActive = false;
    }

    //#. 새 게임
    public void ReStart()
    {
        SceneManager.LoadScene(0);
    }
    
    //#. 설정
    public void Setting()
    {
        SoundManager.instance.SoundPlayer(SoundType.SlotMove);
        isSetting = !isSetting;
        settingPanel.SetActive(isSetting);
    }

    //#. 컨트롤
    public void Control()
    {
        SoundManager.instance.SoundPlayer(SoundType.SlotMove);
        // 키보드키 사용자에 맞춰서 바꾸게할지 고민
    }

    //#. 게임종료
    public void GameEnd()
    {
        Application.Quit();
        // Json 으로 저장해서
        // 현재 위치
        // 현재 상태 저장
    }
}
