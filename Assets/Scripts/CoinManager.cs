using System;
using TMPro;
using Unity.Behavior;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CoinManager : MonoBehaviour
{
    [Header("General")]
    public int enemyAddAmount = 1; 
    [SerializeField] private EventChannel killedEnemyChannel;

    [Header("UI")] public TMP_Text currentCoinsUI;
    public Image coinUI;
    public float shakeDuration = 0.8f;
    public Vector3 shakeStrength = new Vector3(25, 25, 25);
    

    private int currentCoins;
    private void Start()
    {
        killedEnemyChannel.Event += AddCoins;
    }

    public void AddCoins()
    {
        Debug.Log("Added coin from killed enemy");
        currentCoins += enemyAddAmount;
        UpdateUI();
    }

    public int GetCoinBalance()
    {
        return currentCoins;
    }

    public bool SpendCoins(int amount)
    {
        if (currentCoins - amount < 0)
        {
            return false;
        }
        else
        {
            currentCoins -= amount;
            UpdateUI();
            return true;
        }
    }

    private void UpdateUI()
    {
        coinUI.rectTransform.DOShakePosition(shakeDuration, shakeStrength, 10, 90);
        currentCoinsUI.text = currentCoins.ToString();
    }
}
