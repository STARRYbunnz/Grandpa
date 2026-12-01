using System.Collections.Generic;
using UnityEngine;

public class CustomerPayment : MonoBehaviour
{
    public UISpawner candySpawner;
    public DropZone dropZone;
    public RectTransform spawnParent;

    public List<MoneyStack> moneyPrefabs = new List<MoneyStack>();
    public int pricePerCandy = 20;
    public bool waitForDialogue = true;

    //Payment Randomness
    [SerializeField] private int maxPerPick = 5;
    [SerializeField, Range(0f, 1f)] private float extraChance = 0.7f;
    [SerializeField] private int maxOverpay = 200;

    public int candyCount;
    public int totalPrice;
    public int moneyGiven;

    public bool MoneyPutDown { get; private set; }
    public event System.Action OnMoneyPutDown;

    public readonly List<MoneyStack> customerStacks = new List<MoneyStack>();

    int pendingCandies = -1;
    bool dialogueFinished;

    public bool IsPaymentEnough => dropZone != null && dropZone.TotalValue > totalPrice;

    void OnEnable()
    {
        if (candySpawner) candySpawner.OnSpawned += OnCandiesSpawned;
        else Debug.LogError("CustomerPayment: Candy Spawner is not assigned.");
    }

    void OnDisable()
    {
        if (candySpawner) candySpawner.OnSpawned -= OnCandiesSpawned;
    }

    void Start()
    {
        if (candySpawner && candySpawner.LastSpawnCount > 0 && candyCount == 0)
            OnCandiesSpawned(candySpawner.LastSpawnCount);
    }


    public void OnDialogueFinished()
    {
        dialogueFinished = true;

        if (pendingCandies > 0)
        {
            int candies = pendingCandies;
            pendingCandies = -1;
            dialogueFinished = false;
            PutDownMoney(candies);
        }
    }

    public void ResetForNewCustomer()
    {
        pendingCandies = -1;
        dialogueFinished = false;
        MoneyPutDown = false;
    }
    void OnCandiesSpawned(int candies)
    {
        if (!waitForDialogue || dialogueFinished)
        {
            dialogueFinished = false;
            PutDownMoney(candies);
            return;
        }

        pendingCandies = candies;
        Debug.Log("CustomerPayment: " + candies + " candies spawned, waiting for dialogue to finish...");
    }

    void TestPutDownMoney()
    {
        PutDownMoney(Random.Range(1, 6));
    }

    void SortPrefabs()
    {
        moneyPrefabs.RemoveAll(m => m == null);
        moneyPrefabs.Sort((a, b) => a.Value.CompareTo(b.Value));
    }

    public void PutDownMoney(int candies)
    {
        Debug.Log("CustomerPayment: " + candies + " candies, putting down money...");
        SortPrefabs();
        if (!dropZone)
        {
            Debug.LogError("CustomerPayment: Drop Zone is not assigned.");
            return;
        }
        if (moneyPrefabs.Count == 0)
        {
            Debug.LogError("CustomerPayment: Money Prefabs list is empty (prefabs must have a MoneyStack component).");
            return;
        }

        MoneyPutDown = false;
        customerStacks.Clear();
        candyCount = candies;
        totalPrice = candies * pricePerCandy;
        moneyGiven = 0;


        int smallest = moneyPrefabs[0].Value;
        int overpay = Random.Range(0, maxOverpay / smallest + 1) * smallest;
        int target = totalPrice + overpay;

        while (true)
        {
            int remaining = target - moneyGiven;
            List<MoneyStack> fits = moneyPrefabs.FindAll(m => m.Value <= remaining);
            if (fits.Count == 0) break;

            MoneyStack pick = Random.value < 0.2f
                ? fits[fits.Count - 1]
                : fits[Random.Range(0, fits.Count)];

            int maxCount = remaining / pick.Value;

            int count = 1;
            while (count < Mathf.Min(maxCount, maxPerPick) && Random.value < extraChance)
                count++;

            for (int i = 0; i < count; i++)
            {
                PlaceInZone(pick);
                moneyGiven += pick.Value;
            }


            foreach (MoneyStack m in moneyPrefabs)
            {
                if (moneyGiven + m.Value > totalPrice)
                {
                    PlaceInZone(m);
                    moneyGiven += m.Value;
                    break;
                }
            }
        }
        Debug.Log("Candies: " + candyCount + " | Price: " + totalPrice +
                  " | Money in zone: " + dropZone.TotalValue +
                  " | Change: " + (dropZone.TotalValue - totalPrice));

        MoneyPutDown = true;
        OnMoneyPutDown?.Invoke();
    }

    void PlaceInZone(MoneyStack prefab)
    {
        if (!dropZone.CanAccept(prefab)) return;

        Transform parent = spawnParent;
        if (!parent)
        {
            Canvas canvas = dropZone.GetComponentInParent<Canvas>();
            if (!canvas)
            {
                Debug.LogError("CustomerPayment: DropZone is not inside a Canvas.");
                return;
            }
            parent = canvas.transform;
        }
        MoneyStack stack = Instantiate(prefab, parent, false);
        customerStacks.Add(stack);

        dropZone.PlaceMoney(stack);
    }
}