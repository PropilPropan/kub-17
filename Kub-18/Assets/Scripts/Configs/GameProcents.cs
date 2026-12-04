using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Game/GameProcent")]
public class GameProcent : ScriptableObject
{
    // Базовые значения влияний
    public float EVEpi = -18f, EVProc = -34f, EVEmo = -12f, EVSem = 40f;
    public float ZEpi = -30f, ZProc = -22f, ZEmo = 55f, ZSem = -8f;
    public float GrEpi = 12f, GrProc = 30f, GrEmo = -6f, GrSem = 26f;
    public float AVEpi = 45f, AVProc = 6f, AVEmo = 28f, AVSem = -20f;
    public float KASEpi = -24f, KASProc = -12f, KASEmo = -28f, KASSem = 18f;

    public float StartBalance = 12000f; //стартовый баланс 
    

    public float PoolWitness = 24f; //количество свидетелей за сессию

    public float CardLifeTime = 30f; //время жизьни карты (лучше задавать диапазон и генерировать в рантайме)
    public float MinOrderVol = 5f; //минимальный обьем сделки
    public float MaxOrderVol = 100f; //максимальный обьем сделки

    public float EpiWithessPrise = 700f; //цена епизодического воспоминания о событии
    public float EpiWithessNoise = 6f; //шум епизодического воспоминания о событии

    public float ProcWthessPrise = 1150f; //цена процедурного воспоминания о событии
    public float ProcWthessNoise = 8f; //шум процедурного воспоминания о событии

    public float EmoWithessPrise = 1500f; //цена эмоциионального воспоминания о событии
    public float EmoWithessNoise = 10.0f; //шум эмоциионального воспоминания о событии

    public float SemWithessPrise = 400f;
    public float SemWithessNoise = 4.0f;

    public float sellUp = 1.3f; //наценка при продаже
    public float DownPrisePS = 0.3f; //падение цены в секунду

    public float SellStoreProsent = 0.9f; //процент продажи склада
    public float SellStoreProsentWithKasy; //процент продажи склада при кассиане на табло

    public float StafRetern = 0.45f; //процент возврата денег при вбросе
    public float AttentionForStaf = 8f; //значение поднятия внимания к Нэйму при вбросе
    public float AttentionForOrder; //значение поднятия внимания за сделку
    public float DownAtentionPS = 0.05f; //затухание внимания каждую секунду

    public float MaxClarity = 1.61f; //максимальная ясность
    public float MaxReputation; //максимальная репутация

    public float OpenIpoTime = 240f; //время с которого можно попробовать открыть ИПО (в секундах)
    public bool isOpenIpo = false; //пытался лт игрок открыть ипо до этого меняется на true после 1 попытки

    public float ReputationPrise = 25f; //цена еденицы репутации

    public float StartPanikMult = 0.6f; //стартовый множитель паники
    public float MaxPanikMult = 2.4f; //пиковый множитель паники
    public float MinPanikMult = 0.4f; //финальный множитель паники

    public float FirstWithessTime = 3f;
    public float SecondWithessTime = 10f;

    public float ClueClearProsent = 60f; // лучше задавать диапазон и генерировать в рантайме

    public float OrderPrise;

    // Вычисляемые стартовые цены
    public float startEpiPrice;
    public float startProcPrise;
    public float startEmoPrise;
    public float startSemPrice;

    private void OnEnable()
    {
        Recalculate();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        Recalculate();
    }
#endif

    public void Recalculate()
    {
        startEpiPrice  = 100f * (1f + (EVEpi + ZEpi + GrEpi + AVEpi + KASEpi) * 0.2f / 100f);
        startProcPrise = 100f * (1f + (EVProc + ZProc + GrProc + AVProc + KASProc) * 0.2f / 100f);
        startEmoPrise  = 100f * (1f + (EVEmo + ZEmo + GrEmo + AVEmo + KASEmo) * 0.2f / 100f);
        startSemPrice  = 100f * (1f + (EVSem + ZSem + GrSem + AVSem + KASSem) * 0.2f / 100f);

        SellStoreProsentWithKasy = SellStoreProsent * 0.2f; //процент продажи склада при кассиане на табло
        AttentionForOrder = OrderPrise / 2500f; //значение поднятия внимания за сделку
        MaxReputation = MaxClarity * 100f; //максимальная репутация
    }
}