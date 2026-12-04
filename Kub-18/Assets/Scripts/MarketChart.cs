using UnityEngine;
using TMPro;

public class MarketChart : MonoBehaviour
{
    [Header("Ссылки")]
    public Marketproto market;
    public Clock clock;
    public UILineChart[] lines;      // 0 EPI, 1 PROC, 2 EMO, 3 SEM

    [Header("Плавность")]
    public float sampleEvery = 1f;   // как часто добавлять точку, сек
    public float smoothSpeed = 2f;   // чем больше, тем быстрее линия догоняет цену

    [Header("Подписи")]
    public RectTransform labelsRoot;   // сюда перетащить Plot
    public TMP_Text[] labels;          // 0 EPI, 1 PROC, 2 EMO, 3 SEM
    public RectTransform[] dots;       // кружки на концах линий (можно не заполнять)
    public string[] names = { "EPI", "PROC", "EMO", "SEM" };
    public Vector2 labelOffset = new Vector2(16f, 0f);
    public float minGap = 22f;         // минимальное расстояние между подписями по вертикали

    float[] shown = new float[4];
    float timer;

    void Start()
    {
        for (int i = 0; i < 4; i++)
        {
            shown[i] = market.GetPrice(i);
            lines[i].points.Clear();
            lines[i].points.Add(new Vector2(0f, shown[i]));
            lines[i].points.Add(new Vector2(0f, shown[i]));
        }
    }

    void Update()
    {
        float t = clock.Elapsed;

        // плавно догоняем настоящую цену
        for (int i = 0; i < 4; i++)
            shown[i] = Mathf.Lerp(shown[i], market.GetPrice(i), Time.deltaTime * smoothSpeed);

        // раз в sampleEvery секунд фиксируем новую точку
        timer += Time.deltaTime;
        bool sample = timer >= sampleEvery;
        if (sample) timer = 0f;

        for (int i = 0; i < 4; i++)
        {
            var p = lines[i].points;
            if (sample) p.Insert(p.Count - 1, new Vector2(t, shown[i]));
            p[p.Count - 1] = new Vector2(t, shown[i]); // «голова» линии
            lines[i].Redraw();
        }

        UpdateLabels();
    }

    void UpdateLabels()
    {
        if (labelsRoot == null || labels == null || labels.Length < 4) return;

        float[] x = new float[4];
        float[] y = new float[4];

        for (int i = 0; i < 4; i++)
        {
            // конец линии → в координаты Plot
            Vector3 world = lines[i].transform.TransformPoint(lines[i].HeadLocal());
            Vector3 local = labelsRoot.InverseTransformPoint(world);
            x[i] = local.x;
            y[i] = local.y;

            if (dots != null && i < dots.Length && dots[i] != null)
                dots[i].localPosition = new Vector3(local.x, local.y, 0f);
        }

        // чтобы подписи не слипались, раздвигаем их по вертикали
        int[] order = { 0, 1, 2, 3 };
        System.Array.Sort(order, (a, b) => y[a].CompareTo(y[b]));
        float[] ly = (float[])y.Clone();
        for (int k = 1; k < 4; k++)
            if (ly[order[k]] - ly[order[k - 1]] < minGap)
                ly[order[k]] = ly[order[k - 1]] + minGap;

        for (int i = 0; i < 4; i++)
        {
            if (labels[i] == null) continue;
            labels[i].text = names[i] + " " + shown[i].ToString("F2");
            labels[i].rectTransform.localPosition = new Vector3(x[i] + labelOffset.x, ly[i], 0f);
        }
    }
}