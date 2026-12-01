using UnityEngine;
using UnityEngine.SceneManagement;

public class Endloop : MonoBehaviour
{
    [SerializeField] private TimerManager timerManager;
    [SerializeField] private string sceneName = "G_Conclude";

    private bool gameEnd;

    private void Update()
    {
        if (gameEnd || timerManager == null) return;

        if (Time.timeSinceLevelLoad >= timerManager.gameTime)
        {
            gameEnd = true;
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            SceneManager.LoadScene(sceneName);
        }
    }
}