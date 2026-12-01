using UnityEngine;

public class CalculationChecker : MonoBehaviour
{
    public enum ExpectedAnswer
    {
        TotalPrice,
        Change
    }

    public CustomerPayment payment;
    public SlidePanel cashierPanel;

    public ExpectedAnswer expected = ExpectedAnswer.TotalPrice;

    public event System.Action OnCorrect;
    public event System.Action OnWrong;

    bool solved;

    void OnEnable()
    {
        if (payment) payment.OnMoneyPutDown += OnNewPayment;
    }

    void OnDisable()
    {
        if (payment) payment.OnMoneyPutDown -= OnNewPayment;
    }

    void OnNewPayment()
    {
        solved = false;
        if (cashierPanel) cashierPanel.SlideIn();
    }

    int GetExpectedValue()
    {
        int price = payment.totalPrice;
        return expected == ExpectedAnswer.TotalPrice
            ? price
            : payment.moneyGiven - price;
    }

    public void CheckResult(float value)
    {
        if (!payment || !payment.MoneyPutDown || solved) return;

        int answer = GetExpectedValue();
        bool correct = Mathf.Abs(value - answer) < 0.01f;

        Debug.Log("CalculationChecker: player answered " + value + " | correct answer " + answer); //Debug

        if (correct)
        {
            solved = true;
            if (cashierPanel) cashierPanel.SlideOut();
            OnCorrect?.Invoke();
        }
        else
        {
            OnWrong?.Invoke();
        }
    }
}