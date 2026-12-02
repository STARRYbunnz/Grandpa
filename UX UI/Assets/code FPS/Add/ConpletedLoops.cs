using TMPro;
using UnityEngine;

public class ConpletedLoops : MonoBehaviour
{
    public TMP_Text label;

    void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (label) label.text = "You got " + Loop.CompletedLoops + " cutomers.";
    }

    public void ResetCounter()
    {
        Loop.ResetLoopCount();
        Refresh();
    }
}