using System.Collections.Generic;
using UnityEngine;
public class WitnessSpawner : MonoBehaviour
{
public GameProcent config;
public CardDataBase database;
public Cart cartPrefab;
public Transform container;
public Transform storage;
public ClueDirector director;
public float sessionLength = 480f;
public float stopSpawnBefore = 20f;
public int maxOnScreen = 3;
public float minLife = 25f;
public float maxLife = 40f;
private List<WitheesCards> pool = new List<WitheesCards>();
private List<Cart> alive = new List<Cart>();
private float elapsed = 0f;
private float nextSpawnAt = 3f;
private int spawned = 0;
void Start()
{
BuildPool();
if (config != null) nextSpawnAt = config.FirstWithessTime;
}
void BuildPool()
{
pool.Clear();
if (database == null) return;
foreach (WitheesCards c in database.Cards)
{
if (c != null && !pool.Contains(c)) pool.Add(c);
}
for (int i = pool.Count - 1; i > 0; i--)
{
int j = Random.Range(0, i + 1);
WitheesCards tmp = pool[i];
pool[i] = pool[j];
pool[j] = tmp;
}
int size = config != null ? Mathf.RoundToInt(config.PoolWitness) : pool.Count;
if (size > 0 && size < pool.Count)
{
pool.RemoveRange(size, pool.Count - size);
}
}
void Update()
{
if (pool.Count == 0 || cartPrefab == null) return;
elapsed += Time.deltaTime;
alive.RemoveAll(c => c == null || c.Bought);
if (elapsed < nextSpawnAt) return;
if (alive.Count >= maxOnScreen) return;
Spawn();
ScheduleNext();
}
void Spawn()
{
WitheesCards data = pool[pool.Count - 1];
pool.RemoveAt(pool.Count - 1);
Cart cart = Instantiate(cartPrefab, container);
cart.Init(storage, director);
cart.Setup(data);
cart.SetLife(Random.Range(minLife, maxLife));
alive.Add(cart);
spawned++;
}
void ScheduleNext()
{
if (pool.Count == 0) return;
if (spawned == 1 && config != null)
{
nextSpawnAt = config.SecondWithessTime;
return;
}
float remaining = Mathf.Max(0f, sessionLength - stopSpawnBefore - elapsed);
float interval = remaining / pool.Count * Random.Range(0.75f, 1.25f);
nextSpawnAt = elapsed + interval;
}
}