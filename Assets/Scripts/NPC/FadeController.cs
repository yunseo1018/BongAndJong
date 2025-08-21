using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FadeController : MonoBehaviour
{
    [Header("# FadeCotrol")]
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float sceneChangeTime = 1f;

    [Header("# 스테이지 매니저")]
    public StageManager stageManager;
    public Player player;

    void Start()
    {
        StartCoroutine(FadeIn());
        PlayerStop();
    }

    public void StartFadeOutAndLoadScene(int curStageNum)
    {
        StartCoroutine(FadeOut(curStageNum));
    }

    // 페이드 아웃 (밝은 → 어두운)
    IEnumerator FadeOut(int curStageNum)
    {
        float elapsed = 0f;
        Color c = fadeImage.color;
        float startAlpha = 0f;
        float endAlpha = 1f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / fadeDuration);
            c.a = Mathf.Lerp(startAlpha, endAlpha, t);
            fadeImage.color = c;
            yield return null;
        }

        // 씬 전환
        PlayerStop();
        stageManager.NextStage(curStageNum);
        yield return new WaitForSeconds(sceneChangeTime);
        StartCoroutine(FadeIn());
    }

    // 페이드 인(어두운 → 밝은)
    IEnumerator FadeIn()
    {
        float elapsed = 0f;
        Color c = fadeImage.color;
        float startAlpha = 1f;
        float endAlpha = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / fadeDuration);
            c.a = Mathf.Lerp(startAlpha, endAlpha, t);
            fadeImage.color = c;

            yield return null;
        }

        c.a = endAlpha;
        fadeImage.color = c;

        PlayerStart();
    }

    private void PlayerStart()
    {
        InventoryUI.instance.inInventory = false;
        InventoryUI.instance.isScene = false;
        player.GetComponent<Rigidbody2D>().gravityScale = 1f;
    }

    private void PlayerStop()
    {
        InventoryUI.instance.inInventory = true;
        InventoryUI.instance.isScene = true;

        Vector3 scale = player.transform.localScale;
        scale.x = 1f;
        player.transform.localScale = scale;
        player.GetComponent<Rigidbody2D>().gravityScale = 0f;
        player.GetComponent<Rigidbody2D>().velocity = Vector2.zero; 
        player.GetComponent<Animator>().SetBool("isRun", false);
    }
}
