using System.Collections;
using UnityEngine;

public class ImageBounce : MonoBehaviour
{
    public Transform targetImage;   
    public float bounceScale = 1.3f; 
    public float duration = 0.3f;    

    Vector3 originalScale;
    Coroutine routine;

    void Awake()
    {
        originalScale = targetImage.localScale;
    }

    
    public void Bounce()
    {
        if (routine != null) StopCoroutine(routine);
        targetImage.localScale = originalScale; 
        routine = StartCoroutine(BounceRoutine());
    }

    IEnumerator BounceRoutine()
    {
        float half = duration / 2f;
        float t = 0f;

        // ขยายขึ้น
        while (t < half)
        {
            t += Time.unscaledDeltaTime;
            targetImage.localScale = Vector3.Lerp(originalScale, originalScale * bounceScale, t / half);
            yield return null;
        }

        // หดกลับ
        t = 0f;
        while (t < half)
        {
            t += Time.unscaledDeltaTime;
            targetImage.localScale = Vector3.Lerp(originalScale * bounceScale, originalScale, t / half);
            yield return null;
        }

        targetImage.localScale = originalScale;
    }
}