using System.Collections.Generic;
using UnityEngine;

public class GetTowerCost : MonoBehaviour
{
    [SerializeField] private List<RessourceCost> costs = new List<RessourceCost>();
    public List<RessourceCost> Costs => costs;

}
