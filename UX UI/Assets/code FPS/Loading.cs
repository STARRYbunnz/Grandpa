using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class Loading : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "FPS";
    [SerializeField] private float loadingDuration = 5f;
    [SerializeField] private Slider progressBar;
    [SerializeField] private Text percentText;

    private void Start()
    {
        StartCoroutine(LoadRoutine());
    }

    private IEnumerator LoadRoutine()
    {

        AsyncOperation op = SceneManager.LoadSceneAsync(nextSceneName);
        op.allowSceneActivation = false;

        float timer = 0f;
        while (timer < loadingDuration)
        {
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / loadingDuration);

            if (progressBar != null) progressBar.value = progress;
            if (percentText != null) percentText.text = Mathf.FloorToInt(progress * 100f) + "%";

            yield return null;
        }


        while (op.progress < 0.9f)
            yield return null;

        if (progressBar != null) progressBar.value = 1f;
        if (percentText != null) percentText.text = "100%";

        op.allowSceneActivation = true;
    }
}