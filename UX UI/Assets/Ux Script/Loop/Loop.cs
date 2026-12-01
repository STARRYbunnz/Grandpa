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

    public float leaveDelay = 2f;     
    public float slideDistance = 800f;
    public float slideSpeed = 1500f;
    public float nextCustomerDelay = 1f;

    [Header("Scene Loop")]
    public float reloadDelay = 3f;
    public bool reloadSceneAfterPayment = true;

    public static int CompletedLoops
    {
        get => PlayerPrefs.GetInt("CompletedLoops", 0);
        private set { PlayerPrefs.SetInt("CompletedLoops", value); PlayerPrefs.Save(); }
    }

    Vector2 homePos;

    void Start()
    {
        if (customerImage) homePos = customerImage.anchoredPosition;
    }
void OnEnable()
{
    if (confirm) confirm.OnConfirmedCorrect += OnCustomerDone;
    if (payment) payment.OnMoneyPutDown += OnMoneyPlaced;
}

void OnDisable()
{
    if (confirm) confirm.OnConfirmedCorrect -= OnCustomerDone;
    if (payment) payment.OnMoneyPutDown -= OnMoneyPlaced;
}

void OnMoneyPlaced()
{
    if (reloadSceneAfterPayment)
        StartCoroutine(ReloadScene());
}

IEnumerator ReloadScene()
{
    yield return new WaitForSeconds(reloadDelay);
    CompletedLoops++;   // นับรอบที่จบแล้ว
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}
    void OnCustomerDone()
    {
        StartCoroutine(CustomerLeavesAndNextArrives());
    }

    IEnumerator CustomerLeavesAndNextArrives()
    {
        yield return new WaitForSeconds(leaveDelay);

        yield return Slide(homePos + Vector2.right * slideDistance);

        ClearChangeZone();
        payment.ResetForNewCustomer();

        yield return new WaitForSeconds(nextCustomerDelay);

        if (customerImage)
            customerImage.anchoredPosition = homePos + Vector2.left * slideDistance;
        yield return Slide(homePos);

        candySpawner.Spawn();
    }

    IEnumerator Slide(Vector2 target)
    {
        if (!customerImage) yield break;
        while (Vector2.Distance(customerImage.anchoredPosition, target) > 0.5f)
        {
            customerImage.anchoredPosition = Vector2.MoveTowards(
                customerImage.anchoredPosition, target, slideSpeed * Time.deltaTime);
            yield return null;
        }
        customerImage.anchoredPosition = target;
    }

    void ClearChangeZone()
    {
        if (!changeZone) return;
        changeZone.stacks.RemoveAll(s => s == null);
        for (int i = changeZone.stacks.Count - 1; i >= 0; i--)
        {
            MoneyStack s = changeZone.stacks[i];
            changeZone.RemoveStack(s);
            Destroy(s.gameObject);
        }
    }
}