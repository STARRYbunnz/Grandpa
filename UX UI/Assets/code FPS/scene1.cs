using UnityEngine;
using UnityEngine.SceneManagement;

public class scene1 : MonoBehaviour
{
    [SerializeField] private string loadingSceneName = "Loading"; //namescene

    public void GoToLoading()
    {
        SceneManager.LoadScene(loadingSceneName); //on click
    }
}