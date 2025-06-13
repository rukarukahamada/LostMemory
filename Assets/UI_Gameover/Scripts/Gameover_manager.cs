using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Gameover_manager : MonoBehaviour
{
    public Gameover_sentence gameover_Sentence;

    public Image image;
    [Header("フェードインするまでの時間")]
    public float fadespeed = 2.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(FadeinImage());
        gameover_Sentence.StartCoroutine(gameover_Sentence.FadeinSentence());
    }

    // Update is called once per frame
    private IEnumerator FadeinImage()
    {
        Color color = image.color;
        color.a = 0;

        image.color = color;

        while(color.a<0.85f)
        {
            color.a += Time.deltaTime / fadespeed;
            image.color = color;
            yield return null;
        }

        color.a = 0.85f;
        image.color = color;
    }
    
}
