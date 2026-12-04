using UnityEngine;

public enum EndingKind
{
    Abort,   // обрыв сессии (Шум / Внимание)
    Rank     // ранг по итогу в 19:20
}

[CreateAssetMenu(fileName = "Ending_", menuName = "Game/Ending")]
public class EndingData : ScriptableObject
{
    public string id;            // например: noise, attention, trainee
    public string rank;          // ПУСТОЙ, ИЗЪЯТИЕ, СТАЖЁР...
    public string condition;     // условие текстом, для справки
    public EndingKind kind;

    [Tooltip("Для рангов: Итог < старт × это число. 0 = без верхней границы")]
    public float resultBelowMultiplier;

    [TextArea(3, 8)] public string text;
}