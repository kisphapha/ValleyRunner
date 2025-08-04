using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HitFlash : MonoBehaviour
{
    public static HitFlash Instance;

    private Image overlayImage;
    private Coroutine flashCoroutine;

    private void Awake()
    {
        Instance = this;
        overlayImage = GetComponent<Image>();
    }

    public void FlashRed(float duration = 0.3f)
    {
        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(DoFlash(duration));
    }

    private IEnumerator DoFlash(float duration)
    {
        float half = duration / 2f;

        // Fade in
        for (float t = 0; t < half; t += Time.deltaTime)
        {
            float alpha = Mathf.Lerp(0, 0.6f, t / half);
            SetAlpha(alpha);
            yield return null;
        }

        // Fade out
        for (float t = 0; t < half; t += Time.deltaTime)
        {
            float alpha = Mathf.Lerp(0.6f, 0, t / half);
            SetAlpha(alpha);
            yield return null;
        }

        SetAlpha(0);
        flashCoroutine = null;
    }

    private void SetAlpha(float a)
    {
        var c = overlayImage.color;
        c.a = a;
        overlayImage.color = c;
    }
}
