using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class TradeRow : MonoBehaviour
{
public Marketproto market;
public int indexId; // 0 EPI, 1 PROC, 2 EMO, 3 SEM
public Slider lotsSlider;
public TMP_Text priceText;
public TMP_Text positionText;
public void OpenLong() { Open(1); }
public void OpenShort() { Open(-1); }
void Open(int dir)
{
if (market == null) return;
float lots = lotsSlider != null ? lotsSlider.value : 5f;
market.OpenPosition(indexId, dir, lots);
}
public void Close()
{
if (market != null) market.ClosePosition(indexId);
}
void Update()
{
if (market == null) return;
float now = market.GetPrice(indexId);
if (priceText != null) priceText.text = now.ToString("F1");
if (positionText != null)
{
MarketPosition p = market.GetPosition(indexId);
if (p == null)
{
positionText.text = "-";
}
else
{
string side = p.direction > 0 ? "ЛОНГ" : "ШОРТ";
positionText.text = side + " " + p.lots.ToString("F0") + " @ " + p.entryPrice.ToString("F1") + " | P&L " + p.Pnl(now).ToString("+0.0;-0.0;0.0");
}
}
}
}