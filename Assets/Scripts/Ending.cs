using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class EndingSequence : MonoBehaviour
{
    public TextMeshProUGUI endtext;
    public Image fadeImage;
    public float fadeDuration = 0.8f;
    public float textDelay = 1.5f;

    void Start()
    {
        StartCoroutine(PlaySequence());
    }

    IEnumerator PlaySequence()
    {
        // Line 1
        yield return StartCoroutine(FadeIn());
        endtext.text = "YOUR SINS WERE TOO HEAVY";
        yield return new WaitForSeconds(textDelay);
        yield return StartCoroutine(FadeOut());

        // Line 2
        endtext.text = "BETTER LUCK NEXT TIME";
        yield return StartCoroutine(FadeIn());
        yield return new WaitForSeconds(textDelay);
        yield return StartCoroutine(FadeOut());

        // Line 3
        endtext.text = "THE END";
        yield return StartCoroutine(FadeIn());
        yield return new WaitForSeconds(textDelay);
        yield return StartCoroutine(FadeOut());

        SceneManager.LoadScene("Play Again");
    }

    IEnumerator FadeIn()
    {
        float t = 1f;
        while (t > 0f)
        {
            t -= Time.deltaTime / fadeDuration;
            SetAlpha(t);
            yield return null;
        }
        SetAlpha(0f);
    }

    IEnumerator FadeOut()
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / fadeDuration;
            SetAlpha(t);
            yield return null;
        }
        SetAlpha(1f);
    }

    void SetAlpha(float a)
    {
        Color c = fadeImage.color;
        c.a = a;
        fadeImage.color = c;
    }
}
