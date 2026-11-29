using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TypewriterDialogue : MonoBehaviour
{
    [SerializeField] private Text dialogueText;
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private string message = "Hello";
    [SerializeField] private float charDelay = 0.08f;

    void Start()
    {
        dialoguePanel.SetActive(true);   
        StartCoroutine(TypeText());
    }

    IEnumerator TypeText()
    {
        dialogueText.text = "";
        foreach (char c in message)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(charDelay);
        }
    }
}