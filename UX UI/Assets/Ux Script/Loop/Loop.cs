using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Loop : MonoBehaviour
{
    public ConfirmController confirm;
    public CustomerPayment payment;
    public UISpawner candySpawner;
    public DropZone changeZone;
    public RectTransform customerImage;

    [Header("Scene Loop")]
    public float reloadDelay = 3f;      
    public bool loopSceneOnRightLine = true;

    public static int CompletedLoops
    {
        get => PlayerPrefs.GetInt("CompletedLoops", 0);
        private set { PlayerPrefs.SetInt("CompletedLoops", value); PlayerPrefs.Save(); }
    }

    bool isReloading;

    void OnEnable()
    {
        if (confirm) confirm.OnConfirmedCorrect += OnRightLineShown;
    }

    void OnDisable()
    {
        if (confirm) confirm.OnConfirmedCorrect -= OnRightLineShown;
    }

    void OnRightLineShown()
    {
        if (!loopSceneOnRightLine || isReloading) return;
        isReloading = true;               
        StartCoroutine(LoopScene());
    }

    IEnumerator LoopScene()
    {
        yield return new WaitForSeconds(reloadDelay);

        CompletedLoops++;
        Debug.Log($"Loop completed: {CompletedLoops}");

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public static void ResetLoopCount()
    {
        PlayerPrefs.DeleteKey("CompletedLoops");
    }
}