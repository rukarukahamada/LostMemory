using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Gameover_Manager : MonoBehaviour
{
    [Header("Gameover_sentence‚ğ“ü‚ê‚é")]
    public Gameover_sentence gameover_Sentence;
    [Header("PlayerControler‚ğ“ü‚ê‚é")]
    public PlayerControler playercontroler;
    [Header("ƒtƒF[ƒhƒCƒ“‚·‚éŠÔ")]
    public float fadespeed = 2.0f;
    [Header("ƒtƒF[ƒhƒCƒ“‚·‚é‚Ü‚Å‚Ì’x‰„")]
    public float fade_delay;
    [Header("”wŒi‚Ì“§‰ß“x 0`1.0")]
    public float Transparency;

    private bool gameover = false; //ŒJ‚è•Ô‚µ‚ğ~‚ß‚é
    public Image image;            //•”wŒi

    private void Start()
    {
        gameover_Sentence.fadespeed = fadespeed;
        gameover_Sentence.fade_delay = fade_delay;
        gameover_Sentence.Transparency = Transparency;
    }

    private void Update()
    {
        if (playercontroler.hp <= 0&&gameover==false)
        {
            StartCoroutine(FadeinImage());
            gameover_Sentence.StartCoroutine(gameover_Sentence.FadeinSentence());
            gameover = true;
        }
    }

    private IEnumerator FadeinImage()
    {
        yield return new WaitForSeconds(fade_delay);
        Color color = image.color;
        color.a = 0;

        image.color = color;

        while(color.a< Transparency)
        {
            color.a += Time.deltaTime / fadespeed;
            image.color = color;
            yield return null;
        }
        color.a = Transparency;
        image.color = color;
    }
}