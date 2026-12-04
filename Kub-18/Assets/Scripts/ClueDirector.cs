using UnityEngine;
public class ClueDirector : MonoBehaviour
{
public static ClueDirector Instance;
public static readonly string[] Names =
{
"АУРЕЛИЯ ВОСС",
"ЕЛЕНА ВАСИЛЬЕВА",
"СТАРИК БЕЗ ИМЕНИ",
"МАЭСТРО КАССИАН",
"ЗЕРО"
};
public int truth;
void Awake()
{
if (Instance != null && Instance != this)
{
Debug.LogWarning("Второй ClueDirector на объекте " + gameObject.name + ", удаляю компонент");
Destroy(this);
return;
}
Instance = this;
truth = Random.Range(0, Names.Length);
Debug.Log("Истина забега: " + Names[truth]);
}
void OnDestroy()
{
if (Instance == this) Instance = null;
}
public int Roll(float purity)
{
if (Random.value <= purity) return truth;
int r = Random.Range(0, Names.Length - 1);
if (r >= truth) r++;
return r;
}
}