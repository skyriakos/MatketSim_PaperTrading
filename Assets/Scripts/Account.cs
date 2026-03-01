using UnityEngine;
using TMPro;

public class Account : MonoBehaviour
{
    public MarketMain market;

    [Header("Account Balance")]
    public float balance = 1000f;
    public TextMeshProUGUI balanceText; // Zum Anzeigen

    void Start()
    {
        UpdateBalanceDisplay();
    }

    void Update()
    {
        UpdateBalanceDisplay();
    }

    void UpdateBalanceDisplay()
    {
        if (balanceText != null)
        {
            balanceText.text = $"Balance: {balance:F2}€";
        }
    }

    public void ACCBalance(float balance)
    {

    }
}