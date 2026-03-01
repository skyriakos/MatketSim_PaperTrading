using UnityEngine;
using System.Collections.Generic;

public class Arrows : MonoBehaviour
{
    public GameObject buyMarkerPrefab;  
    public GameObject sellMarkerPrefab; 
    public Transform chartTransform;   
    public float chartWidth = 10f;
    public float chartHeight = 5f;

    private List<GameObject> markers = new List<GameObject>();

    
    public void AddBuyMarker(int historyIndex, float price, float minPrice, float maxPrice)
    {
        if (buyMarkerPrefab == null) return;

        
        Vector3 position = CalculatePosition(historyIndex, price, minPrice, maxPrice);

        
        GameObject marker = Instantiate(buyMarkerPrefab, position, Quaternion.identity);
        marker.transform.SetParent(chartTransform);
        markers.Add(marker);

        Debug.Log($" Buy Marker at price: {price:F2}€");
    }

    
    public void AddSellMarker(int historyIndex, float price, float minPrice, float maxPrice)
    {
        if (sellMarkerPrefab == null) return;

        
        Vector3 position = CalculatePosition(historyIndex, price, minPrice, maxPrice);

        
        GameObject marker = Instantiate(sellMarkerPrefab, position, Quaternion.identity);
        marker.transform.SetParent(chartTransform);
        markers.Add(marker);

        Debug.Log($" Sell Marker at price: {price:F2}€");
    }

    Vector3 CalculatePosition(int index, float price, float minPrice, float maxPrice)
    {
        
        float x = chartTransform.position.x + (index / 100f) * chartWidth;

        
        float normalizedPrice = (price - minPrice) / (maxPrice - minPrice);
        float y = chartTransform.position.y + normalizedPrice * chartHeight;

        return new Vector3(x, y, 0);
    }

    
    public void ClearMarkers()
    {
        foreach (GameObject marker in markers)
        {
            if (marker != null)
            {
                Destroy(marker);
            }
        }
        markers.Clear();
    }
}   