using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FadeController : MonoBehaviour
{
    [Header("# FadeCotrol")]
    public Image fadeImage;
    public float fadeDuration = 1f;

    [Header("# 스테이지 매니저")]
    public StageManager stageManager;

    void Start()
    {
        StartCoroutine(FadeIn());
    }

    public void StartFadeOutAndLoadScene(int curStageNum)
    {
        StartCoroutine(FadeOut(curStageNum));
    }

    // 페이드 아웃 (밝은 → 어두운)
    IEnumerator FadeOut(int curStageNum)
    {
        InventoryUI.instance.isNpc = true;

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

        // 잠깐 멈춤 (원하면 기다림 시간 조정 가능)
        //yield return new WaitForSeconds(0.5f);

        // 씬 전환
        StartCoroutine(FadeIn());
        stageManager.NextStage(curStageNum);
    }

    // 페이드 인(어두운 → 밝은)
    IEnumerator FadeIn()
    {
        Time.timeScale = 0f;
        InventoryUI.instance.isNpc = true;
        
        float elapsed = 0f;
        Color c = fadeImage.color;
        float startAlpha = 1f;
        float endAlpha = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed /  fadeDuration);
            c.a = Mathf.Lerp(startAlpha, endAlpha, t);
            fadeImage.color = c;

            yield return null;
        }

        c.a = endAlpha;
        fadeImage.color = c;

        Time.timeScale = 1f;
        InventoryUI.instance.isNpc = false;
    }
}
