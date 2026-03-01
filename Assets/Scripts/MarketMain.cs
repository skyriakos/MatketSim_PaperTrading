using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MarketMain : MonoBehaviour
{
    [Header("Market Settings")]
    public float startPrice = 100f;
    public float mu = 0.05f;        // Drift (5% erwartete Rendite)
    public float sigma = 0.1f;      // Volatilität (20%)
    public float updateInterval = 1f;
    
    [Header("Data")]
    public List<float> priceHistory = new List<float>();
    public int maxHistoryPoints = 200;
    
    private float currentPrice;
    private System.Random random = new System.Random();
    private float timer = 0f;
    
    void Start()
    {
        currentPrice = startPrice;
        priceHistory.Add(currentPrice);
    }
    
    void Update()
    {
        timer += Time.deltaTime;
        
        if (timer >= updateInterval)
        {
            timer = 0f;
            UpdatePrice();
        }
    }
    
    void UpdatePrice()
    {
        // GBM Formel
        float Z = GenerateNormalRandom();
        float dt = 1f / 252f; // 1 Handelstag
        
        float drift = (mu - 0.5f * sigma * sigma) * dt;
        float diffusion = sigma * Mathf.Sqrt(dt) * Z;

        //StartCoroutine(Pause());

        currentPrice = currentPrice * Mathf.Exp(drift + diffusion);
        
        // Preis speichern
        priceHistory.Add(currentPrice);
        
        // Alte Daten löschen
        if (priceHistory.Count > maxHistoryPoints)
        {
            priceHistory.RemoveAt(0);
        }
        
        Debug.Log($"Preis: {currentPrice:F2}");

        


    }


    /*IEnumerator Pause()
    {
        yield return new WaitForSeconds(1f);
        Debug.Log("1Sec");
    }*/


    // Box-Muller Transformation für Normalverteilung
    float GenerateNormalRandom()
    {
        float u1 = (float)random.NextDouble();
        float u2 = (float)random.NextDouble();
        
        u1 = Mathf.Max(u1, 0.0001f); // Vermeidung von Log(0)
        
        return Mathf.Sqrt(-2f * Mathf.Log(u1)) * Mathf.Cos(2f * Mathf.PI * u2);
    }
}