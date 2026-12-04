using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum LineStyle { Solid, Dashed, Dotted, DashDot }

public class UILineChart : MaskableGraphic
{
    public LineStyle style = LineStyle.Solid;
    public float thickness = 3f;
    public float yMin = 60f, yMax = 160f;
    public float xMax = 480f;
    public List<Vector2> points = new List<Vector2>(); // x = секунды, y = цена

    // Шаблон: чередуются «рисуем / пропускаем», длины в толщинах линии
    float[] Pattern()
    {
        switch (style)
        {
            case LineStyle.Dashed:  return new float[] { 5f, 3f };
            case LineStyle.Dotted:  return new float[] { 1f, 2f };
            case LineStyle.DashDot: return new float[] { 5f, 2f, 1f, 2f };
            default: return null;
        }
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (points.Count < 2) return;
        Rect r = GetPixelAdjustedRect();

        float[] pat = Pattern();
        int pi = 0;
        float left = pat != null ? pat[0] * thickness : 0f;

        Vector2 prev = ToLocal(points[0], r);
        for (int i = 1; i < points.Count; i++)
        {
            Vector2 cur = ToLocal(points[i], r);

            if (pat == null)
            {
                AddSegment(vh, prev, cur);
            }
            else
            {
                float len = Vector2.Distance(prev, cur);
                if (len > 0.001f)
                {
                    Vector2 dir = (cur - prev) / len;
                    float pos = 0f;
                    while (pos < len)
                    {
                        float step = Mathf.Min(left, len - pos);
                        if (pi % 2 == 0)
                            AddSegment(vh, prev + dir * pos, prev + dir * (pos + step));
                        pos += step;
                        left -= step;
                        if (left <= 0.0001f)
                        {
                            pi = (pi + 1) % pat.Length;
                            left = pat[pi] * thickness;
                        }
                    }
                }
            }
            prev = cur;
        }
    }

    Vector2 ToLocal(Vector2 p, Rect r)
    {
        float x = r.xMin + Mathf.Clamp01(p.x / xMax) * r.width;
        float y = r.yMin + Mathf.InverseLerp(yMin, yMax, p.y) * r.height;
        return new Vector2(x, y);
    }

    void AddSegment(VertexHelper vh, Vector2 a, Vector2 b)
    {
        Vector2 dir = (b - a).normalized;
        Vector2 n = new Vector2(-dir.y, dir.x) * thickness * 0.5f;
        int i = vh.currentVertCount;
        vh.AddVert(a - n, color, Vector2.zero);
        vh.AddVert(a + n, color, Vector2.zero);
        vh.AddVert(b + n, color, Vector2.zero);
        vh.AddVert(b - n, color, Vector2.zero);
        vh.AddTriangle(i, i + 1, i + 2);
        vh.AddTriangle(i + 2, i + 3, i);
    }

    public void Redraw() { SetVerticesDirty(); }

    // Где сейчас находится конец линии (в локальных координатах этой линии)
    public Vector2 HeadLocal()
    {
        if (points.Count == 0) return Vector2.zero;
        return ToLocal(points[points.Count - 1], GetPixelAdjustedRect());
    }

    [ContextMenu("Заполнить тестовыми точками")]
    void FillTest()
    {
        points.Clear();
        for (int i = 0; i <= 60; i++)
            points.Add(new Vector2(i * 8f, 110f + Mathf.Sin(i * 0.2f) * 30f));
        SetVerticesDirty();
    }
}