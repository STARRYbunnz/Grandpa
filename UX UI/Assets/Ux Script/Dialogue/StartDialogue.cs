using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class CustomerDialogueStarter : MonoBehaviour
{
    public DialogueManager dialogue;
    public GameObject DialoguePanel;
    public float startDelay = 1f;
    public UnityEvent onDialogueFinished;

    void Awake()
    {
        var img = DialoguePanel.GetComponent<Image>();
        if (!img) img = DialoguePanel.AddComponent<Image>();

        var btn = DialoguePanel.GetComponent<Button>();
        if (!btn) btn = DialoguePanel.AddComponent<Button>();
        btn.targetGraphic = img;

        btn.onClick.AddListener(OnDialoguePanelClicked);
        DialoguePanel.SetActive(false);
    }

    void Start()
    {
        StartCoroutine(ShowPanelAfterDelay());
    }

    IEnumerator ShowPanelAfterDelay()
    {
        yield return new WaitForSecondsRealtime(startDelay);
        DialoguePanel.SetActive(true);
    }

    void OnDialoguePanelClicked()
    {
        DialoguePanel.SetActive(false);
        StartCoroutine(RunDialogue());
    }

    IEnumerator RunDialogue()
    {
        dialogue.StartDialogue();
        yield return new WaitUntil(() => !dialogue.dialoguePanel.activeSelf);
        onDialogueFinished?.Invoke();
    }
}