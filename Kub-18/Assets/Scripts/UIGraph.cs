using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class UIGraph : MaskableGraphic
{
    [Header("Настройки линии")]
    public float lineThickness = 3f;
    public int maxDataPoints = 50;

    [Header("Масштаб значений")]
    public bool autoScaleY = true;
    public float minY = 0f;
    public float maxY = 100f;
    public float Valun;

    private List<float> dataPoints = new List<float>();

    // Метод для добавления нового значения переменной
    public void AddValue(float value)
    {
        dataPoints.Add(value);

        // Удаляем старые точки, чтобы график сдвигался влево
        if (dataPoints.Count > maxDataPoints)
        {
            dataPoints.RemoveAt(0);
        }

        // Перерисовываем UI-сетку
        SetVerticesDirty();
    }

    public void Clear()
    {
        dataPoints.Clear();
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        if (dataPoints.Count < 2) return;

        float width = rectTransform.rect.width;
        float height = rectTransform.rect.height;

        // Определяем границы по оси Y
        float currentMinY = minY;
        float currentMaxY = maxY;

        if (autoScaleY)
        {
            currentMinY = float.MaxValue;
            currentMaxY = float.MinValue;
            foreach (float val in dataPoints)
            {
                if (val < currentMinY) currentMinY = val;
                if (val > currentMaxY) currentMaxY = val;
            }
            // Защита от деления на ноль, если все значения одинаковые
            if (Mathf.Approximately(currentMinY, currentMaxY))
            {
                currentMinY -= 1f;
                currentMaxY += 1f;
            }
        }

        float xStep = width / (maxDataPoints - 1);

        // Строим сегменты линии между соседними точками
        for (int i = 0; i < dataPoints.Count - 1; i++)
        {
            Vector2 p1 = GetPointPosition(i, dataPoints[i], xStep, height, currentMinY, currentMaxY);
            Vector2 p2 = GetPointPosition(i + 1, dataPoints[i + 1], xStep, height, currentMinY, currentMaxY);

            DrawLineSegment(vh, p1, p2);
        }
    }

    private Vector2 GetPointPosition(int index, float value, float xStep, float height, float minVal, float maxVal)
    {
        // Смещаем координаты с учетом Pivot элемента UI
        float xOffset = -rectTransform.pivot.x * rectTransform.rect.width;
        float yOffset = -rectTransform.pivot.y * height;

        float x = xOffset + index * xStep;
        float normalizedY = Mathf.InverseLerp(minVal, maxVal, value);
        float y = yOffset + normalizedY * height;

        return new Vector2(x, y);
    }
    private void DrawLineSegment(VertexHelper vh, Vector2 p1, Vector2 p2)
    {
        Vector2 dir = (p2 - p1).normalized;
        Vector2 normal = new Vector2(-dir.y, dir.x) * (lineThickness * 0.5f);

        int vertexIndex = vh.currentVertCount;

        UIVertex vert = UIVertex.simpleVert;
        vert.color = color;

        vert.position = p1 - normal;
        vh.AddVert(vert);

        vert.position = p1 + normal;
        vh.AddVert(vert);

        vert.position = p2 + normal;
        vh.AddVert(vert);

        vert.position = p2 - normal;
        vh.AddVert(vert);

        vh.AddTriangle(vertexIndex, vertexIndex + 1, vertexIndex + 2);
        vh.AddTriangle(vertexIndex + 2, vertexIndex + 3, vertexIndex);
    }
    public void Hui()
    {
        Valun += Random.Range(-5,5);
    }
    void FixedUpdate()
    {
        Valun -= Random.Range(-0.01f, 0.02f);
        AddValue(Valun);
    }
}