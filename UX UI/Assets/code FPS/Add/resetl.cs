using UnityEngine;
using UnityEngine.SceneManagement;

public class resetl : MonoBehaviour
{
    public void Restart()
    {
        Loop.ResetLoopCount();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}