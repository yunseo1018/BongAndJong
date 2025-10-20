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
        StartCoroutine(StartFade());
        //PlayerManager.instace.PlayerStop();
    }

    public void StartFadeOutAndLoadScene( int doorIndex)
    {
        StartCoroutine(FadeOut( doorIndex));
    }

    // 페이드 아웃 (밝은 → 어두운)
    IEnumerator FadeOut( int doorIndex)
    {
        InventoryUI.instance.isScene = true;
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
        PlayerManager.instance.PlayerStop();
        stageManager.NextStage(doorIndex);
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

        PlayerManager.instance.PlayerSpawn();
        stageManager.EnemySpawn();
    }

    // 페이드 인(어두운 → 밝은)
    IEnumerator StartFade()
    {
        float elapsed = 0f;
        Color c = fadeImage.color;
        float startAlpha = 1.5f;
        float endAlpha = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / fadeDuration);
            c.a = Mathf.Lerp(startAlpha, endAlpha, t);
            fadeImage.color = c;

            yield return null;
        }

        c.a = endAlpha;
        fadeImage.color = c;
    }

}
