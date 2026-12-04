using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EndingsDatabase", menuName = "Game/Endings Database")]
public class EndingsDatabase : ScriptableObject
{
    public List<EndingData> Endings = new List<EndingData>();

    public EndingData GetById(string id)
    {
        foreach (EndingData e in Endings)
        {
            if (e != null && e.id == id) return e;
        }
        Debug.LogError("Концовка " + id + " не найдена");
        return null;
    }

    // Ранг по итогу: Счёт после резолюции + выплата IPO
    public EndingData GetRank(float result, float startBalance)
    {
        EndingData best = null;
        foreach (EndingData e in Endings)
        {
            if (e == null || e.kind != EndingKind.Rank) continue;

            if (e.resultBelowMultiplier <= 0f)
            {
                if (best == null) best = e;   // ЛЕГЕНДА: запасной вариант
                continue;
            }
            if (result < startBalance * e.resultBelowMultiplier)
            {
                if (best == null || best.resultBelowMultiplier <= 0f
                    || e.resultBelowMultiplier < best.resultBelowMultiplier)
                    best = e;
            }
        }
        return best;
    }

    [ContextMenu("Проверить базу")]
    public void Validate()
    {
        if (Endings.Count != 7) Debug.LogWarning("Концовок " + Endings.Count + ", должно быть 7");
        foreach (EndingData e in Endings)
        {
            if (e == null) { Debug.LogWarning("Пустой слот в списке"); continue; }
            if (string.IsNullOrWhiteSpace(e.text)) Debug.LogWarning(e.name + ": пустой текст");
            if (string.IsNullOrWhiteSpace(e.rank)) Debug.LogWarning(e.name + ": пустой ранг");
        }
        Debug.Log("Проверка концовок завершена");
    }
}