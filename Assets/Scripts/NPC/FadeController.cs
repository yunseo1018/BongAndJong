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

    void Start()
    {
        //StartCoroutine(FadeIn());
        //PlayerManager.instace.PlayerStop();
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
        PlayerManager.instace.PlayerStop();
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

        PlayerManager.instace.PlayerSpawn();
        yield return new WaitForSeconds(0.25f);
        PlayerManager.instace.PlayerStart();
    }

}
