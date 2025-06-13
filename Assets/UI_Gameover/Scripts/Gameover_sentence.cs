using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class Gameover_sentence : MonoBehaviour
{
    public TextMeshProUGUI text;
    [Header("フェードインするまでの時間")]
    public float fadespeed = 2.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public IEnumerator FadeinSentence()
    {
        Color color = text.color;
        color.a = 0;

        text.color = color;

        while (color.a < 0.85f)
        {
            color.a += Time.deltaTime / fadespeed;
            text.color = color;
            yield return null;
        }

        color.a = 0.85f;
        text.color = color;
    }

}
