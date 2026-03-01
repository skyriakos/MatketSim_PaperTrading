using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Graph : MonoBehaviour
{
    public MarketMain market;

    [Header("Chart Settings")]
    public float chartWidth = 10f;
    public float chartHeight = 5f;
    public Color lineColor = Color.green;
    public float lineWidth = 0.05f;
    
    private LineRenderer lineRenderer;
    
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.startColor = lineColor;
        lineRenderer.endColor = lineColor;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
    }
    
    void Update()
    {
        DrawChart();
        
    }



    

    void DrawChart()
    {
        if (market == null || market.priceHistory.Count < 2) return;
        
        var history = market.priceHistory;
        
        // Min/Max finden
        float minPrice = float.MaxValue;
        float maxPrice = float.MinValue;
        
        foreach (float price in history)
        {
            if (price < minPrice) minPrice = price;
            if (price > maxPrice) maxPrice = price;
        }
        
        // Padding
        float padding = (maxPrice - minPrice) * 0.1f;
        minPrice -= padding;
        maxPrice += padding;
        
        // Punkte zeichnen
        lineRenderer.positionCount = history.Count;
        
        for (int i = 0; i < history.Count; i++)
        {
            float x = (i / (float)(history.Count - 1)) * chartWidth;
            float normalizedPrice = (history[i] - minPrice) / (maxPrice - minPrice);
            float y = normalizedPrice * chartHeight;
            
            Vector3 position = transform.position + new Vector3(x, y, 0);
            lineRenderer.SetPosition(i, position);
        }
    }
}