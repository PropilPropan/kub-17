using UnityEngine;


[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Card")]
public class WitheesCards : ScriptableObject
{
    public int id;
    public string WitheesName;
    [TextArea] public string shopDescription;
    [TextArea] public string description;
    [TextArea] public string Type;
    public int Noise;
    public int Prise;
    public float Clear;
}