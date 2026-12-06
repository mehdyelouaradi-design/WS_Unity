//Mehdy ELOUARADI

using UnityEngine;

[CreateAssetMenu(fileName = "TowerData", menuName = "Scriptable Objects/TowerData")]
public class TowerData : ScriptableObject
{
    [Header ("Tower Info")]
    [SerializeField] private string _Tower_name;

    [SerializeField] private string _Tower_description;

    [Header("Tower Stats")]

    [SerializeField] private float _Damage;

    [SerializeField] private float _FireRate;

    [SerializeField] private float _Range;

    [SerializeField] private int   _Tower_cost;

    [SerializeField] private float _RessourcesDrain;
    public float Damage => _Damage;
    public float FireRate => _FireRate;
    public float Range => _Range;
    public int TowerCost => _Tower_cost;
    public float RessourcesDrain => _RessourcesDrain;
}
