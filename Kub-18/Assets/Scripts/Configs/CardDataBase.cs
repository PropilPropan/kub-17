using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "CardDatabase", menuName = "Inventory/Database")]
public class CardDataBase : ScriptableObject
{
public List<WitheesCards> Cards = new List<WitheesCards>();
private Dictionary<int, WitheesCards> cardDictionary;
public void Init()
{
cardDictionary = new Dictionary<int, WitheesCards>();
foreach (WitheesCards card in Cards)
{
if (card == null) continue;
if (!cardDictionary.ContainsKey(card.id))
{
cardDictionary.Add(card.id, card);
}
else
{
Debug.LogWarning($"Дубликат ID предмета: {card.id}");
}
}
}
public WitheesCards GetCardById(int id)
{
if (cardDictionary == null) Init();
if (cardDictionary.TryGetValue(id, out WitheesCards card))
{
return card;
}
Debug.LogError($"Предмет с ID {id} не найден!");
return null;
}
[ContextMenu("Проверить базу")]
public void ValidateDatabase()
{
string[] types = { "Семантическая", "Эпизодическая", "Процедурная", "Эмоциональная" };
int[] prices = { 400, 700, 1150, 1500 };
int[] noiseMin = { 3, 5, 7, 9 };
int[] noiseMax = { 5, 7, 9, 12 };
if (Cards.Count != 24) Debug.LogWarning("В базе " + Cards.Count + " карт, по концепту должно быть 24");
float puritySum = 0f;
for (int t = 0; t < types.Length; t++)
{
int count = 0;
foreach (WitheesCards c in Cards)
{
if (c == null) continue;
if (c.Type == null) continue;
if (c.Type.Trim() != types[t]) continue;
count++;
puritySum += c.Clear;
if (c.Prise != prices[t]) Debug.LogWarning(c.WitheesName + ": цена " + c.Prise + ", ожидалось " + prices[t]);
if (c.Noise < noiseMin[t]) Debug.LogWarning(c.WitheesName + ": шум " + c.Noise + " ниже коридора " + noiseMin[t] + "-" + noiseMax[t]);
if (c.Noise > noiseMax[t]) Debug.LogWarning(c.WitheesName + ": шум " + c.Noise + " выше коридора " + noiseMin[t] + "-" + noiseMax[t]);
if (c.Clear < 0.3f) Debug.LogWarning(c.WitheesName + ": чистота " + c.Clear + " ниже 0.30");
if (c.Clear > 0.95f) Debug.LogWarning(c.WitheesName + ": чистота " + c.Clear + " выше 0.95");
if (c.description != null) { if (c.description.Length > 90) Debug.LogWarning(c.WitheesName + ": фрагмент длиннее 90 знаков"); }
if (c.shopDescription != null) { if (c.shopDescription.Length > 40) Debug.LogWarning(c.WitheesName + ": чек длиннее 40 знаков"); }
}
if (count != 6) Debug.LogWarning("Тип " + types[t] + ": " + count + " карт, должно быть 6");
}
Debug.Log("Сумма чистот: " + puritySum + " (по концепту около 15.01)");
}
}