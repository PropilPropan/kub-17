using UnityEngine;
using System;

public class PlayerBeliefs : MonoBehaviour
{
    // Singleton: к этому скрипту можно обратиться из любого места как PlayerBeliefs.Instance
    public static PlayerBeliefs Instance;

    public GameProcent config;   // сюда перетащим файл с настройками (матрица выплат)
    public Marketproto market;   // сюда перетащим объект с рынком

    // Твои вероятности для 5 гипотез. Старт: все по 20%, как у рынка
    public float[] mine = { 0.2f, 0.2f, 0.2f, 0.2f, 0.2f };

    // Событие: "мои вероятности изменились". Панель на него подпишется
    public event Action OnChanged;

    void Awake()
    {
        Instance = this; // запоминаем себя, чтобы Cart мог нас найти
    }

    // Вызывается при покупке. hypothesis — куда ведёт улика, purity — чистота (0.3–0.95)
    public void ApplyClue(int hypothesis, float purity)
    {
        purity = Mathf.Clamp(purity, 0.01f, 0.99f); // защита, чтобы ничего не обнулилось

        // Если улика "неверная", она ведёт на одну из 4 остальных гипотез поровну
        float wrong = (1f - purity) / (mine.Length - 1);

        float sum = 0f;
        for (int i = 0; i < mine.Length; i++)
        {
            // Выбранную гипотезу умножаем на чистоту, остальные на "wrong"
            mine[i] *= (i == hypothesis) ? purity : wrong;
            sum += mine[i];
        }
        // Нормализация: делим на сумму, чтобы все пять снова давали ровно 1 (100%)
        for (int i = 0; i < mine.Length; i++) mine[i] /= sum;

        if (OnChanged != null) OnChanged.Invoke(); // сообщаем всем подписчикам
    }

    // Выплата индекса idx (0 EPI,1 PROC,2 EMO,3 SEM) при гипотезе hyp, в процентах
    public float Payoff(int hyp, int idx)
    {
        float[,] t =
        {
            { config.AVEpi,  config.AVProc,  config.AVEmo,  config.AVSem  }, // 0 Аурелия
            { config.EVEpi,  config.EVProc,  config.EVEmo,  config.EVSem  }, // 1 Елена
            { config.GrEpi,  config.GrProc,  config.GrEmo,  config.GrSem  }, // 2 Старик
            { config.KASEpi, config.KASProc, config.KASEmo, config.KASSem }, // 3 Кассиан
            { config.ZEpi,   config.ZProc,   config.ZEmo,   config.ZSem   }, // 4 Зеро
        };
        return t[hyp, idx];
    }

    // Эдж = Σ (твоя − рынок) × выплата. Результат сразу в процентах
    public float Edge(int idx)
    {
        float e = 0f;
        for (int h = 0; h < mine.Length; h++)
            e += (mine[h] - market.chances[h]) * Payoff(h, idx);
        return e;
    }
}