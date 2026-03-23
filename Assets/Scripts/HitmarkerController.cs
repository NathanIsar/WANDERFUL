using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HitmarkerController : MonoBehaviour
{
    [SerializeField] private Image hitmarkerImage;
    [SerializeField] private float fadeDuration = 0.2f;
    [SerializeField] private float stayDuration = 0.1f;

    private Coroutine fadeRoutine;

    public void ShowHitmarker()
    {
        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(FadeSequence());
    }

    private IEnumerator FadeSequence()
    {
        // Make visible instantly
        SetAlpha(1f);
        yield return new WaitForSeconds(stayDuration);

        // Fade out smoothly
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            SetAlpha(alpha);
            yield return null;
        }

        SetAlpha(0f);
        fadeRoutine = null;
    }

    private void SetAlpha(float a)
    {
        if (hitmarkerImage != null)
        {
            Color c = hitmarkerImage.color;
            c.a = a;
            hitmarkerImage.color = c;
        }
    }
}
