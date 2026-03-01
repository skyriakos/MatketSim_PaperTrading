using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class OrderBook : MonoBehaviour
{
    public MarketMain market;
    public TextMeshProUGUI orderBookText;

    [System.Serializable]
    public class Order
    {
        public string type; //long oder short
        public int quantity;
        public float entryPrice;
        public string timestamp;

        public Order(string type, int qty, float price)
        {
            this.type = type;
            this.quantity = qty;
            this.entryPrice = price;
            this.timestamp = System.DateTime.Now.ToString("HH:mm:ss");
        }
    }

    public List<Order> openOrders = new List<Order>();

    void Update()
    {
        UpdateOrderBookDisplay();
    }

    // Neue Order hinzufügen
    public void AddOrder(string type, int quantity, float entryPrice)
    {
        Order newOrder = new Order(type, quantity, entryPrice);
        openOrders.Add(newOrder);

        Debug.Log($" ORDER ADDED: {type} {quantity}x @ {entryPrice:F2}€");
    }

    // Order schließen (erste vom Typ)
    public void CloseOrder(int index)
    {
        if (index >= 0 && index < openOrders.Count)
        {
            Order order = openOrders[index];
            float currentPrice = market.priceHistory[market.priceHistory.Count - 1];
            float pnl = (currentPrice - order.entryPrice) * order.quantity;

            Debug.Log($" ORDER CLOSE {order.type} {order.quantity}x");
            Debug.Log($"   ENTRY: {order.entryPrice:F2}€ | EXIT: {currentPrice:F2}€");
            Debug.Log($"   P/L: {pnl:F2}€");

            openOrders.RemoveAt(index);
        }
    }

    void UpdateOrderBookDisplay()
    {
        if (orderBookText == null || market == null) return;

        if (openOrders.Count == 0)
        {
            //orderBookText.text = " ORDER BOOK\n\n(Keine offenen Positionen)";
            orderBookText.text = " ORDER BOOK\n\n(NO OPEN POSITIONS)";
            return;
        }

        float currentPrice = market.priceHistory[market.priceHistory.Count - 1];

        string display = " ORDER BOOK\n\n";

        for (int i = 0; i < openOrders.Count; i++)
        {
            Order order = openOrders[i];
            float pnl = (currentPrice - order.entryPrice) * order.quantity;
            string pnlColor = pnl >= 0 ? "GREEN" : "RED";

            string arrow = order.type == "LONG" ? "/" : "//";

            display += $"{arrow} {order.type} #{i + 1}\n";
            display += $"   Qty: {order.quantity} | ENTRY: {order.entryPrice:F2}€\n";
            display += $"   CURRENT: {currentPrice:F2}€\n";
            display += $"   <color={pnlColor}>P/L: {pnl:F2}€</color>\n";
            display += $"   Time: {order.timestamp}\n\n";
        }

        orderBookText.text = display;
    }

    // Gesamte unrealisierte P/L
    public float GetTotalUnrealizedPnL()
    {
        if (market == null || market.priceHistory.Count == 0) return 0f;

        float currentPrice = market.priceHistory[market.priceHistory.Count - 1];
        float total = 0f;

        foreach (Order order in openOrders)
        {
            float pnl = (currentPrice - order.entryPrice) * order.quantity;
            total += pnl;
        }

        return total;
    }
}