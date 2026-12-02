using TMPro;
using UnityEngine;

public class highScoreManager : MonoBehaviour
{  
    public TMP_Text label;

    const string HighScoreKey = "HighScore";

    public static int HighScore => PlayerPrefs.GetInt(HighScoreKey, 0);

    void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (label)
            label.text = HighScore.ToString();
    }

    public void CheckHighScore()
    {
        if (Loop.CompletedLoops > HighScore)
        {
            PlayerPrefs.SetInt(HighScoreKey, Loop.CompletedLoops);
            PlayerPrefs.Save();
        }
        Refresh();
    }

    public void ResetCounter()
    {
        CheckHighScore();
        Loop.ResetLoopCount();
        Refresh();
    }
}