using UnityEngine;
using TMPro;

public class CoinUI : MonoBehaviour
{
    public static CoinUI Instance;
    public TMP_Text coinText;

    void Awake() => Instance = this;

    public void UpdateDisplay(int coins) => coinText.text = "Coins: " + coins;
}
