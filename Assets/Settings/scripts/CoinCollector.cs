using UnityEngine;

public class CoinCollector : MonoBehaviour
{
    public int TotalCoins = 0;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Coin")) return;
        TotalCoins++;
        CoinUI.Instance.UpdateDisplay(TotalCoins);
        Destroy(other.gameObject);
    }
}
