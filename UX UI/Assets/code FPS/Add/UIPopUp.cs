using System.Collections;
using UnityEngine;

public class UIPopUp : MonoBehaviour
{
    public RectTransform target;         
    public float targetY = 166f;         
    public float startOffset = 300f;      
    public float delay = 0f;              
    public float duration = 0.6f;         
    public float overshoot = 1.2f;        

    void Awake()
    {
        if (!target) target = transform as RectTransform;
    }

    void OnEnable()
    {
        Vector2 p = target.anchoredPosition;
        p.y = targetY - startOffset;
        target.anchoredPosition = p;

        StartCoroutine(PopUp());
    }

    IEnumerator PopUp()
    {
        if (delay > 0f) yield return new WaitForSecondsRealtime(delay);

        float startY = targetY - startOffset;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / duration;
            float eased = EaseOutBack(Mathf.Clamp01(t));

            Vector2 p = target.anchoredPosition;
            p.y = Mathf.LerpUnclamped(startY, targetY, eased);
            target.anchoredPosition = p;

            yield return null;
        }

        Vector2 final = target.anchoredPosition;
        final.y = targetY;          
        target.anchoredPosition = final;
    }

    float EaseOutBack(float x)
    {
        float c1 = overshoot;
        float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3) + c1 * Mathf.Pow(x - 1f, 2);
    }
}