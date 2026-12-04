using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DivergencePanel : MonoBehaviour
{
    public PlayerBeliefs beliefs;
    public Marketproto market;

    // Массивы по 5 элементов: по одному на каждую гипотезу (порядок как в ClueDirector.Names)
    public Image[] youBars;        // цветные полосы "ты"
    public Image[] marketBars;     // серые полосы "рынок"
    public TMP_Text[] nameTexts;   // названия гипотез
    public TMP_Text[] youTexts;    // проценты "ты"
    public TMP_Text[] marketTexts; // проценты "рынок"

    public TMP_Text[] edgeTexts;   // 4 штуки: эдж для EPI, PROC, EMO, SEM

    void Start()
    {
        // Подписываем названия из готового списка, руками вводить не надо
        for (int i = 0; i < nameTexts.Length; i++)
            nameTexts[i].text = ClueDirector.Names[i];
    }

    void Update()
    {
        // Каждый кадр перерисовываем всё (так же сделано в TradeRow)
        for (int i = 0; i < youBars.Length; i++)
        {
            float you = beliefs.mine[i];       // число от 0 до 1
            float mkt = market.chances[i];

            youBars[i].fillAmount = you;       // длина полосы = вероятность
            marketBars[i].fillAmount = mkt;

            youTexts[i].text = (you * 100f).ToString("F0") + "%";   // 0.74 -> "74%"
            marketTexts[i].text = (mkt * 100f).ToString("F0") + "%";
        }

        for (int k = 0; k < edgeTexts.Length; k++)
        {
            float e = beliefs.Edge(k);
            // "+0.0;-0.0;0.0" = всегда показывать знак + или −
            edgeTexts[k].text = e.ToString("+0.0;-0.0;0.0") + "%";
        }
    }
}