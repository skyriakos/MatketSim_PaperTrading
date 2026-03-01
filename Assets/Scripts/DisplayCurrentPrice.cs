using UnityEngine;
using TMPro;

public class DisplayCurrentPrice : MonoBehaviour
{
    public MarketMain market;
    public TextMeshProUGUI priceText;

    void Update()
    {
        //if (market == null || priceText == null) return;

        if (market.priceHistory.Count > 0)
        {
            
            float currentPrice = market.priceHistory[market.priceHistory.Count - 1];

            
            priceText.text = $"{currentPrice:F2}€";
        }
    }
}