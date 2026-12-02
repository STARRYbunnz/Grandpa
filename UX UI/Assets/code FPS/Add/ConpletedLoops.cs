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
        if (label) label.text = "You got " + Loop.CompletedLoops + " customers.";
    }

    public void ResetCounter()
    {
        Loop.ResetLoopCount();
        Refresh();
    }
}