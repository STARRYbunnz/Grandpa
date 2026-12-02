using TMPro;
using UnityEngine;

public class HighScoreManager : MonoBehaviour
{
    public TMP_Text label;

    const string HighScoreKey = "HighScore";

    int highScore;

    void Start()
    {
        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        UpdateLabel();
    }

    void Update()
    {
        int current = Loop.CompletedLoops;

        if (current > highScore)
        {
            highScore = current;
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
            UpdateLabel();
        }
    }

    void UpdateLabel()
    {
        if (label)
            label.text = highScore.ToString();
    }
}