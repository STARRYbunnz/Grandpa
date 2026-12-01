using UnityEngine;
using TMPro;

public class startdialog : MonoBehaviour
{
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField][TextArea] private string[] lines;

    private int index = 0;

    void Start()
    {
        dialoguePanel.SetActive(true);
        ShowLine();
    }

    void Update()
    {
     
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            index++;
            if (index < lines.Length)
                ShowLine();
            else
                dialoguePanel.SetActive(false); 
        }
    }

    void ShowLine()
    {
        dialogueText.text = lines[index];
    }
}