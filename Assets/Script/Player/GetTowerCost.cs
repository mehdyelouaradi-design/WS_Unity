using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GetTowerCost : MonoBehaviour
{
    [SerializeField] private List<RessourceCost> costs = new List<RessourceCost>();
    public List<RessourceCost> Costs => costs;
    public GameObject statspannel;


    public void HidePannel()
    {
        statspannel.SetActive(false);
    }
}


