using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ShrinkBar : MonoBehaviour
{
    [SerializeField] Image bar;
    public float duration = 2f;

    void Start() => StartShrink();

    public void StartShrink()
    {
        StopAllCoroutines();
        StartCoroutine(ShrinkCoroutine());
    }

    IEnumerator ShrinkCoroutine()
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            bar.fillAmount = 1f - elapsed / duration;
            yield return null;
        }
        bar.fillAmount = 0f;
    }
}