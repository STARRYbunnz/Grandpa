using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImageÀ¡ÿπ : MonoBehaviour
{
    public RectTransform targetImage;
    public float distance = 50f;  
    public float speed = 2f;       

    float startX;

    void Start()
    {
        if (!targetImage) targetImage = GetComponent<RectTransform>();
        startX = targetImage.anchoredPosition.x;
    }

    void Update()
    {
        Vector2 pos = targetImage.anchoredPosition;
        pos.x = startX + Mathf.Sin(Time.unscaledTime * speed) * distance;
        targetImage.anchoredPosition = pos;
    }
}