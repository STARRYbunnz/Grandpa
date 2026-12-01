using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ChangeController : MonoBehaviour
{
    enum Phase { Idle, Calculating, CollectingMoney, GivingChange, Done }

    public CustomerPayment payment;
    public CalculationChecker checker;
    public DropZone[] cashierZones;
    public SlidePanel cashierPanel;

    public bool autoCheck = false;
    public float finishDelay = 1.5f;

    public Button confirmButton;

    public UnityEvent onCustomerFinished;
    Phase phase = Phase.Idle;

    DropZone CustomerZone => payment ? payment.dropZone : null;
    int RequiredChange => payment.moneyGiven - payment.totalPrice;

    void Start()
    {
        SetConfirmVisible(false);
    }

    void OnEnable()
    {
        if (payment) payment.OnMoneyPutDown += OnMoneyPutDown;
        if (confirmButton) confirmButton.onClick.AddListener(ConfirmChange);
        if (checker) checker.OnCorrect += OnCalculatedCorrectly;

        if (CustomerZone != null) CustomerZone.OnTotalValueChanged += OnZoneChanged;
        foreach (DropZone z in cashierZones) if (z) z.OnTotalValueChanged += OnZoneChanged;
    }

    void OnDisable()
    {
        if (payment) payment.OnMoneyPutDown -= OnMoneyPutDown;
        if (confirmButton) confirmButton.onClick.RemoveListener(ConfirmChange);
        if (checker) checker.OnCorrect -= OnCalculatedCorrectly;

        if (CustomerZone != null) CustomerZone.OnTotalValueChanged -= OnZoneChanged;
        foreach (DropZone z in cashierZones) if (z) z.OnTotalValueChanged -= OnZoneChanged;
    }

    void OnMoneyPutDown()
    {
        phase = Phase.Calculating;
        SetConfirmVisible(false);
    }

    void OnCalculatedCorrectly()
    {
        phase = Phase.CollectingMoney;
        Evaluate();
    }

    void OnZoneChanged(int _)
    {
        Evaluate();
    }

    void Evaluate()
    {
        if (phase == Phase.CollectingMoney && AllCustomerMoneyInCashier())
        {
            phase = Phase.GivingChange;

            if (RequiredChange <= 0)
            {
                Finish();
                return;
            }

            SetConfirmVisible(true);
        }

        if (phase == Phase.GivingChange && autoCheck)
        {
            if (GivenChange() == RequiredChange) Finish();
        }
    }

    public void ConfirmChange()
    {
        if (phase != Phase.GivingChange) return;

        if (GivenChange() == RequiredChange) Finish();
    }

    bool AllCustomerMoneyInCashier()
    {
        if (cashierZones == null || cashierZones.Length == 0) return false;
        if (payment.customerStacks.Count == 0) return false;

        foreach (MoneyStack s in payment.customerStacks)
        {
            if (!s || !InAnyCashierZone(s)) return false;
        }
        return true;
    }

    bool InAnyCashierZone(MoneyStack s)
    {
        foreach (DropZone z in cashierZones)
        {
            if (z && z.stacks.Contains(s)) return true;
        }
        return false;
    }

    int GivenChange()
    {
        int sum = 0;
        foreach (MoneyStack s in CustomerZone.stacks)
        {
            if (!s) continue;
            if (payment.customerStacks.Contains(s)) continue;
            if (s.transform.parent != CustomerZone.Rect) continue;
            sum += s.Value;
        }
        return sum;
    }

    void Finish()
    {
        if (phase == Phase.Done) return;
        phase = Phase.Done;
        SetConfirmVisible(false);

        StartCoroutine(FinishRoutine());
    }

    IEnumerator FinishRoutine()
    {
        yield return new WaitForSeconds(finishDelay);

        CustomerZone.stacks.RemoveAll(s => s == null);
        for (int i = CustomerZone.stacks.Count - 1; i >= 0; i--)
        {
            MoneyStack s = CustomerZone.stacks[i];
            if (payment.customerStacks.Contains(s)) continue;
            CustomerZone.RemoveStack(s);
            Destroy(s.gameObject);
        }

        if (cashierPanel) cashierPanel.SlideIn();
        payment.ResetForNewCustomer();
        phase = Phase.Idle;

        onCustomerFinished?.Invoke();
    }

    void SetConfirmVisible(bool visible)
    {
        if (confirmButton) confirmButton.gameObject.SetActive(visible);
    }
}