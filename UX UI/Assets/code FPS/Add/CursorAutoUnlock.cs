using UnityEngine;
using UnityEngine.SceneManagement;

public static class CursorAutoUnlock
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded += (scene, mode) =>
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        };
    }
}