using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class FadeUIController : MonoBehaviour
{
    [Header("フェード対象")]
    public Image backgroundImage;           // 黒背景 (Image の色を黒にするだけ)
    public TextMeshProUGUI messageText;     // テキスト

    [Header("フェード設定")]
    public float fadeInTime = 0.5f;
    public float displayTime = 2.0f;
    public float fadeOutTime = 0.5f;

    private Coroutine fadeRoutine;

    void Awake()
    {
        // 背景 Image の色を黒にしておく（アルファは 0 に）
        if (backgroundImage != null)
        {
            Color bg = Color.black;
            bg.a = 0f;
            backgroundImage.color = bg;
        }

        // テキストも透明にしておく
        SetTextAlpha(0f);
    }

    /// <summary>
    /// フェード演出を行う
    /// </summary>
    public void PlayFade(string text)
    {
        if (messageText != null)
            messageText.text = text;

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(FadeSequence());
    }

    private IEnumerator FadeSequence()
    {
        // フェードイン
        yield return Fade(0f, 1f, fadeInTime);

        // 表示時間
        yield return new WaitForSeconds(displayTime);

        // フェードアウト
        yield return Fade(1f, 0f, fadeOutTime);
    }

    private IEnumerator Fade(float start, float end, float time)
    {
        float t = 0f;

        while (t < time)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(start, end, t / time);

            SetBackgroundAlpha(a);
            SetTextAlpha(a);

            yield return null;
        }

        SetBackgroundAlpha(end);
        SetTextAlpha(end);
    }

    private void SetBackgroundAlpha(float alpha)
    {
        if (backgroundImage == null) return;

        Color c = backgroundImage.color;
        c.a = Mathf.Clamp01(alpha);
        backgroundImage.color = c;
    }

    private void SetTextAlpha(float alpha)
    {
        if (messageText == null) return;

        Color c = messageText.color;
        c.a = Mathf.Clamp01(alpha);
        messageText.color = c;
    }
}
