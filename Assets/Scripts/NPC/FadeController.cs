using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FadeController : MonoBehaviour
{
    public Image fadeImage;
    public float fadeDuration = 1f;

    void Start()
    {
        StartCoroutine(FadeIn());
    }

    public void StartFadeOutAndLoadScene(string sceneName)
    {
        StartCoroutine(FadeOut(sceneName));
    }

    IEnumerator FadeOut(string sceneName)
    {
        // 페이드 아웃 (밝은 → 어두운)
        float t = 0f;
        Color c = fadeImage.color;
        while (t < 1f)
        {
            t += Time.deltaTime / fadeDuration;
            c.a = Mathf.Clamp01(t);
            fadeImage.color = c;
            yield return null;
        }

        // 잠깐 멈춤 (원하면 기다림 시간 조정 가능)
        yield return new WaitForSeconds(0.5f);

        // 씬 전환
        SceneManager.LoadScene(sceneName);
        InventoryUI.instance.isNpc = false;
    }

    IEnumerator FadeIn()
    {
        // 페이드 인(어두운 → 밝은)
        float t = 1f;
        Color c = fadeImage.color;

        while (t > 0f)
        {
            t -= Time.deltaTime / fadeDuration;
            c.a = Mathf.Clamp01(t);
            fadeImage.color = c;

            if (c.a >= 0.8f)
            {
            }

            yield return null;
        }
    }
}
