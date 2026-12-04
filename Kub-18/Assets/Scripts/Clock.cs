using UnityEngine;
using TMPro;
public class Clock : MonoBehaviour
{
public float sec;
public float min = 12f;
public float hour = 19f;
public TMP_Text HourCounter;
public bool finished = false;
void Update()
{
if (finished) return;
sec += Time.deltaTime;
if (sec >= 60f)
{
sec -= 60f;
min += 1;
if (min >= 60)
{
min = 0;
hour += 1;
}
}
if (HourCounter != null) HourCounter.text = $"{hour:00}:{min:00}:{Mathf.FloorToInt(sec):00}";
if (min >= 20)
{
finished = true;
GameOver();
}
}
void GameOver()
{
Debug.Log("19:20, резолюция");
}
public float Elapsed
{
get { return (hour - 19f) * 3600f + (min - 12f) * 60f + sec; }
}
}