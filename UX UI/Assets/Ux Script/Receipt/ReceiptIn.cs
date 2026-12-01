using System.Collections;
using UnityEngine;

public class SetStartPosition : MonoBehaviour
{
    [SerializeField] private float startPosY = -1288f;
    [SerializeField] private float targetPosY = -383f;     
    [SerializeField] private float duration = 0.6f;      
    [SerializeField] private float delay = 0f;           

    void Start()
    {
        RectTransform rt = GetComponent<RectTransform>();   
       
        Vector2 pos = rt.anchoredPosition;
        pos.y = startPosY;
        rt.anchoredPosition = pos;

        StartCoroutine(SlideUp(rt));
    }

    IEnumerator SlideUp(RectTransform rt)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
           
            float eased = 1f - Mathf.Pow(1f - t, 3f);

            Vector2 p = rt.anchoredPosition;
            p.y = Mathf.Lerp(startPosY, targetPosY, eased);
            rt.anchoredPosition = p;

            yield return null;
        }

        Vector2 final = rt.anchoredPosition;
        final.y = targetPosY;
        rt.anchoredPosition = final;
    }
}