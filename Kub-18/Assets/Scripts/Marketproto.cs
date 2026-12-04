using UnityEngine;
using TMPro;
using System.Collections.Generic;
public class Marketproto : MonoBehaviour
{
[Header("Ссылки")]
public GameProcent config;
public PlayerWallet wallet;
public Clock clock;
public Transform storage;
[Header("Текущие цены")]
public float EpiPrice;
public float ProcPrise;
public float EmoPrise;
public float SemPrice;
[Header("Шансы влияния (0: AV, 1: EV, 2: Gr, 3: MK, 4: Z)")]
public float[] chances = { 0.2f, 0.2f, 0.2f, 0.2f, 0.2f };
[Header("Деньги")]
public float balance;
public float PnL;
public float positionsValue;
public float allStoragePrise;
public float score;
public TMP_Text scoreLabel;
[Header("Позиции")]
public List<MarketPosition> positions = new List<MarketPosition>();
[Header("Рулетка")]
public float clear = 75f;
public float rnc;
public TMP_Text label;
public float sessionLength = 480f;

public float Atention;
void Start()
{
if (wallet == null) wallet = PlayerWallet.Instance;
UpdatePrices();
UpdateUI();
}
void Update()
{
if (config == null) return;
UpdatePrices();
if (wallet != null) balance = wallet.balance;
allStoragePrise = CalcStorageValue();
CalcPositions();
score = balance + positionsValue + allStoragePrise;
if (scoreLabel != null)
{
float diff = score - config.StartBalance;
string sign = diff >= 0f ? "+" : "";
scoreLabel.text = "Счет: " + score.ToString("N0"); //+ " ₡ (" + sign + diff.ToString("N0") + ")";
}
}
// Цена индекса = 100 x (1 + сумма вероятность x исход / 100)
float PriceOf(float ev, float z, float gr, float av, float mk)
{
return 100f * (1f + (chances[1] * ev + chances[4] * z + chances[2] * gr + chances[0] * av + chances[3] * mk) / 100f);
}
void UpdatePrices()
{
if (config == null) return;
EpiPrice = PriceOf(config.EVEpi, config.ZEpi, config.GrEpi, config.AVEpi, config.KASEpi);
ProcPrise = PriceOf(config.EVProc, config.ZProc, config.GrProc, config.AVProc, config.KASProc);
EmoPrise = PriceOf(config.EVEmo, config.ZEmo, config.GrEmo, config.AVEmo, config.KASEmo);
SemPrice = PriceOf(config.EVSem, config.ZSem, config.GrSem, config.AVSem, config.KASSem);
}
public float GetPrice(int index)
{
if (index == 0) return EpiPrice;
if (index == 1) return ProcPrise;
if (index == 2) return EmoPrise;
return SemPrice;
}
float CalcStorageValue()
{
    if (storage == null) return 0f;
    float total = 0f;
    Cart[] carts = storage.GetComponentsInChildren<Cart>();
    foreach (Cart c in carts)
    {
        if (c == null || c.Data == null || c.Dumped) continue;
        total += c.GetCurrentValue(sessionLength);
    }
    return total;
}
public MarketPosition GetPosition(int index)
{
foreach (MarketPosition p in positions)
{
if (p.index == index) return p;
}
return null;
}
public bool OpenPosition(int index, int direction, float lots)
{
if (wallet == null) return false;
if (config == null) return false;
if (GetPosition(index) != null)
{
Debug.Log("По этому индексу уже есть позиция, сначала закрой её");
return false;
}
MarketPosition p = new MarketPosition();
p.index = index;
p.direction = direction;
p.lots = Mathf.Clamp(lots, config.MinOrderVol, config.MaxOrderVol);
p.entryPrice = GetPrice(index);
if (!wallet.Spend(p.Margin()))
{
Debug.Log("Не хватает баланса: нужно " + p.Margin() + ", есть " + wallet.balance);
return false;
}
positions.Add(p);
return true;
}
public bool ClosePosition(int index)
{
MarketPosition p = GetPosition(index);
if (p == null) return false;
if (wallet == null) return false;
wallet.Earn(p.Value(GetPrice(index)));
positions.Remove(p);
return true;
}
void CalcPositions()
{
float total = 0f;
float pnlSum = 0f;
foreach (MarketPosition p in positions)
{
float now = GetPrice(p.index);
total += p.Value(now);
pnlSum += p.Pnl(now);
}
positionsValue = total;
PnL = pnlSum;
}
public void Roulet()
{
rnc = Random.Range(0f, 100f);
float first = rnc >= clear ? 1f : -1f;
float others = rnc >= clear ? -0.3f : 0.3f;
chances[0] = Mathf.Exp(Mathf.Log(chances[0]) + first);
for (int i = 1; i < chances.Length; i++)
{
chances[i] = Mathf.Exp(Mathf.Log(chances[i]) + others);
}
float sum = 0f;
for (int i = 0; i < chances.Length; i++)
{
sum += chances[i];
}
for (int i = 0; i < chances.Length; i++)
{
chances[i] /= sum;
}
UpdatePrices();
UpdateUI();
Debug.Log($"Epi: {EpiPrice:F1} | Proc: {ProcPrise:F1} | Emo: {EmoPrise:F1} | Sem: {SemPrice:F1}");
}
void UpdateUI()
{
if (label != null)
{
label.text = $"AV:{chances[0] / 0.01f:F2}%, EV:{chances[1] / 0.01f:F2}%, Gr:{chances[2] / 0.01f:F2}%, MK:{chances[3] / 0.01f:F2}%, Z:{chances[4] / 0.01f:F2}%";
}
}
}
[System.Serializable]
public class MarketPosition
{
public int index;
public int direction; // 1 лонг, -1 шорт
public float lots;
public float entryPrice;
public float Margin()
{
return lots * entryPrice;
}
public float Pnl(float nowPrice)
{// карина писка
    return lots * (nowPrice - entryPrice) * direction;
}
public float Value(float nowPrice)
{
return Mathf.Max(0f, Margin() + Pnl(nowPrice));
}

void blef()
{
    Atention += 8;
    
} 

public void ApplyDump(int hypothesisIndex, float strength = 0.6f)
{
    if (chances == null || chances.Length == 0) return;
    if (hypothesisIndex < 0 || hypothesisIndex >= chances.Length) return;

    float clarityBefore = CalcMarketClarity();

    float targetDelta = strength;
    float otherDelta = -strength * 0.25f;

    float sum = 0f;
    for (int i = 0; i < chances.Length; i++)
    {
        float p = Mathf.Max(0.001f, chances[i]);
        float delta = (i == hypothesisIndex) ? targetDelta : otherDelta;
        chances[i] = Mathf.Exp(Mathf.Log(p) + delta);
        sum += chances[i];
    }

    if (sum > 0f)
    {
        for (int i = 0; i < chances.Length; i++)
            chances[i] /= sum;
    }

    float clarityAfter = CalcMarketClarity();
    float repGain = Mathf.Max(0f, (clarityBefore - clarityAfter) * 100f);

    UpdatePrices();
    UpdateUI();
}

private float CalcMarketClarity()
{
    float entropy = 0f;
    for (int i = 0; i < chances.Length; i++)
    {
        float p = Mathf.Max(0.001f, chances[i]);
        entropy -= p * Mathf.Log(p);
    }
    return entropy;
}
}