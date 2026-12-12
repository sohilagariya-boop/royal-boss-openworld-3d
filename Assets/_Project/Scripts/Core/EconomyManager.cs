using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    public static EconomyManager Instance { get; private set; }

    [Header("Player Cash Balance")]
    public long cash = 25000000;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void AddMoney(long amount)
    {
        if (amount <= 0) return;
        cash += amount;
    }

    public bool SpendMoney(long amount)
    {
        if (amount <= 0) return true;
        if (cash < amount) return false;
        cash -= amount;
        return true;
    }
}
