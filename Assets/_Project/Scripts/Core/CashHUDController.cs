using UnityEngine;
using UnityEngine.UI;

public class CashHUDController : MonoBehaviour
{
    [Header("UI Reference")]
    public Text cashText;
    public string prefix = "₹";

    private void Update()
    {
        if (cashText == null) return;

        long currentCash = EconomyManager.Instance != null ? EconomyManager.Instance.cash : 0;
        cashText.text = prefix + currentCash.ToString("N0");
    }
}
