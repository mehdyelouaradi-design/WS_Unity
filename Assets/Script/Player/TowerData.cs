using UnityEngine;

[CreateAssetMenu(fileName = "TowerData", menuName = "Scriptable Objects/TowerData")]
public class TowerData : ScriptableObject
{
    
    [SerializeField] private string Tower_name;
    [SerializeField] private string Tower_description;
    
    [SerializeField] private float Damage;

    [SerializeField] private float FireRate;

    [SerializeField] private float Range;

    [SerializeField] private int   Tower_cost;
}
