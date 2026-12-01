//Mehdy ELOUARADI & COUSIN Pierre

using UnityEngine;

[CreateAssetMenu(fileName = "Enm_Data", menuName = "Scriptable Objects/Enm_Data")]
public class Enm_Data : ScriptableObject
{
    [Header ("Enemy Info")]
    [SerializeField] private string Enemy_name;

    [SerializeField] private string Enemy_description;

    [Header("Enemy Stats")]

    [SerializeField] private float Health;

    [SerializeField] public int Speed;

    [SerializeField] private float Damage;

    [SerializeField] private int   Gold_Drop;

    [SerializeField] public float DistanceToStop;


}
