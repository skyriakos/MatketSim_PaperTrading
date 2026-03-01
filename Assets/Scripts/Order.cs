using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Order : MonoBehaviour
{
    public Account account;
    public OrderBook orderBook;
    public MarketMain market;
    public Arrows Arrows;
    public TMP_InputField BuyInput;
    public TMP_InputField SellInput;

   
    [System.Serializable]
    public class Position
    {
        public int quantity;
        public float buyPrice;
    }

    private static List<Position> openPositions = new List<Position>();
    

    void OnMouseDown()
    {
        float currentPrice = market.priceHistory[market.priceHistory.Count - 1];

        if (tag == "Buy")
        {
            string eingabe = BuyInput.text;
            int menge = int.Parse(eingabe);
            float kosten = currentPrice * menge;

            if (kosten <= account.balance)
            {
                account.balance -= kosten;

                
                Position newPosition = new Position();
                newPosition.quantity = menge;
                newPosition.buyPrice = currentPrice;
                openPositions.Add(newPosition);
                

                orderBook.AddOrder("LONG", menge, currentPrice);

                if (Arrows != null)
                {
                    int currentIndex = market.priceHistory.Count - 1;
                    float minPrice = GetMinPrice();
                    float maxPrice = GetMaxPrice();
                    Arrows.AddBuyMarker(currentIndex, currentPrice, minPrice, maxPrice);
                }

                Debug.Log($" bought {menge}x for {kosten:F2}€ at {currentPrice:F2}€");
                Debug.Log($" OPEN POSITIONS: {openPositions.Count}");
                Debug.Log($" BALANCE: {account.balance:F2}€");
            }
            else////////////////
            {
                Debug.Log($" NOT ENOUGH MONEY! NEEDED: {kosten:F2}€, AVAILABLE: {account.balance:F2}€");
            }
        }
        else if (tag == "Sell")
        {
           
            if (openPositions.Count == 0)
            {
                Debug.Log(" NO POSITIONS TO SELL!");
                return;
            }
            

            string eingabe = SellInput.text;
            int mengeZuVerkaufen = int.Parse(eingabe);

            int remaining = mengeZuVerkaufen;
            float totalProfit = 0f;
            float totalValue = 0f;

            while (remaining > 0 && openPositions.Count > 0)
            {
                Position firstPosition = openPositions[0];

                if (firstPosition.quantity <= remaining)
                {
                    
                    float value = currentPrice * firstPosition.quantity;
                    float profit = (currentPrice - firstPosition.buyPrice) * firstPosition.quantity;

                    totalValue += value;
                    totalProfit += profit;

                    Debug.Log($"   SOLLD POSITIONS: {firstPosition.quantity}x @ {firstPosition.buyPrice:F2}€");

                    remaining -= firstPosition.quantity;
                    openPositions.RemoveAt(0);
                    orderBook.CloseOrder(0);
                }
                else
                {
                    
                    float value = currentPrice * remaining;
                    float profit = (currentPrice - firstPosition.buyPrice) * remaining;

                    totalValue += value;
                    totalProfit += profit;

                    Debug.Log($"   SELL PARTLY: {remaining}x @ {firstPosition.buyPrice:F2}€");

                    firstPosition.quantity -= remaining;
                    remaining = 0;
                }
            }

            account.balance += totalValue;


            if (Arrows != null)
            {
                int currentIndex = market.priceHistory.Count - 1;
                float minPrice = GetMinPrice();
                float maxPrice = GetMaxPrice();
                Arrows.AddSellMarker(currentIndex, currentPrice, minPrice, maxPrice);
            }

            Debug.Log($" sold {mengeZuVerkaufen}x for {totalValue:F2}€ at {currentPrice:F2}€");/////////////////

            if (totalProfit >= 0)
            {
                Debug.Log($" TOTAL PROFIT: +{totalProfit:F2}€");//////
            }
            else
            {
                Debug.Log($" TOTAL LOSS: {totalProfit:F2}€");////
            }

            Debug.Log($" REMAINING POSITIONS: {openPositions.Count}");
            Debug.Log($" Balance: {account.balance:F2}€");////////////////////
            
        }
    }



    float GetMinPrice()
    {
        float min = float.MaxValue;
        foreach (float price in market.priceHistory)
        {
            if (price < min) min = price;
        }
        return min;
    }

    float GetMaxPrice()
    {
        float max = float.MinValue;
        foreach (float price in market.priceHistory)
        {
            if (price > max) max = price;
        }
        return max;
    }
}