using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TimerManager : MonoBehaviour
{
    public Slider timerSlider;
    public float gameTime;
    public float startDelay = 0f;     

    private bool stopTimer;
    private float elapsed;

    void Start()
    {
        stopTimer = false;
        elapsed = 0f;
        timerSlider.maxValue = gameTime;
        timerSlider.value = gameTime;
    }

    void Update()
    {
        if (stopTimer) return;

    
        if (startDelay > 0f)
        {
            startDelay -= Time.deltaTime;
            return;
        }

        elapsed += Time.deltaTime;
        float time = gameTime - elapsed;

        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time - minutes * 60);

        if (time <= 0)
        {
            time = 0;
            stopTimer = true;
        }

        timerSlider.value = time;
        //Debug.Log(string.Format("{0:0}:{1:00}", minutes, seconds));
    }
}