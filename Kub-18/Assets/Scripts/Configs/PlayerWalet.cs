using UnityEngine;
using TMPro;
using System;
public class PlayerWallet : MonoBehaviour
{
public static PlayerWallet Instance;
public GameProcent config;
public float balance;
public float noise;
public float noiseMax = 100f;
public TMP_Text balanceText;
public TMP_Text noiseText;
public event Action OnNoiseFull;
void Awake()
{
if (Instance != null)
{
if (Instance != this)
{
Destroy(this);
return;
}
}
Instance = this;
balance = config != null ? config.StartBalance : 12000f;
noise = 0f;
UpdateUI();
}
void OnDestroy()
{
if (Instance == this) Instance = null;
}
public bool CanAfford(float price)
{
return balance >= price;
}
public bool Spend(float price)
{
if (balance < price) return false;
balance -= price;
UpdateUI();
return true;
}
public void Earn(float amount)
{
balance += amount;
UpdateUI();
}
public void AddNoise(float value)
{
noise = Mathf.Min(noiseMax, noise + value);
UpdateUI();
if (noise >= noiseMax)
{
Debug.Log("Шум 100%, концовка ПУСТОЙ");
if (OnNoiseFull != null) OnNoiseFull.Invoke();
}
}
void UpdateUI()
{
if (balanceText != null) balanceText.text = "баланс: " + balance.ToString("N0") + " ₡";
if (noiseText != null) noiseText.text = "Шум: " + noise.ToString("F0") + "%";
}
}
