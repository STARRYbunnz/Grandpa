using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Restart : MonoBehaviour
{
    public string sceneName = "M_Main menu";
    public Button button;

    void Awake()
    {
        if (!button) button = GetComponent<Button>();
    }

    void OnEnable()
    {
        if (button) button.onClick.AddListener(GoBack);
    }

    void OnDisable()
    {
        if (button) button.onClick.RemoveListener(GoBack);
    }

    public void GoBack()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}