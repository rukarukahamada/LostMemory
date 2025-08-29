using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class Gameover_sentence : MonoBehaviour
{
    public TextMeshProUGUI text;
    [Header("フェードイン時間（確認用）")]
    public float fadespeed = 2.0f;
    [Header("フェードインするまでの遅延（確認用）")]
    public float fade_delay;
    [Header("背景の透過度（確認用）")]
    public float Transparency;

    // Update is called once per frame
    public IEnumerator FadeinSentence()
    {
        yield return new WaitForSeconds(fade_delay);
        Color color=text.color;
        color.a = 0;

        text.color = color;

        while(color.a<Transparency)
        {
            color.a += Time.deltaTime / fadespeed;
            text.color = color;
            yield return null;
        }
        color.a = Transparency;
        text.color = color;
    }
    public void GameoverSet()
    {
        Color color = text.color;
        color.a = 0;
        text.color = color;
    }
}
