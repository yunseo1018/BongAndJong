using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Description : MonoBehaviour
{
    public Text next;
    public AudioSource audio;
    public AudioClip clip;

    private void Start()
    {
        StartCoroutine(NextText());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            StartScene();
            Sound();
        }
    }

    void StartScene()
    {
        SceneManager.LoadScene(2);
    }

    IEnumerator NextText()
    {
        while (true)
        {
            Sound();
            next.color = new Color(0.1960784f, 0.1960784f, 0.1960784f, 1f);
            yield return new WaitForSeconds(0.5f);
            
            next.color = Color.clear;
            yield return new WaitForSeconds(0.5f);

            yield return null;
        }
    }

    void Sound()
    {
        audio.clip = clip;
        audio.Play();
    }
}
