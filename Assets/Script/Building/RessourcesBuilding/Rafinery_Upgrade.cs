//Mehdy EL OUARADI
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RessourceNeeded
{
    public List<RessourceType> _ressourceUse = new List<RessourceType>();
}
public class RessourceProduce
{
    public List<RessourceType> _ressourceProduce = new List<RessourceType>();
}
public class Rafinery_Upgrade : MonoBehaviour
{
    [SerializeField] private GameObject UpgradePannel;
    [SerializeField] private float test;
    [SerializeField] private int currentLevel;
    [SerializeField] private int maxLevel;
    [SerializeField] private List<RessourceNeeded> _ressourceNeeded = new List<RessourceNeeded>();
    [SerializeField] private List<RessourceProduce> _ressourceproduce = new List<RessourceProduce>();
    [HideInInspector] public RessourceType _typeNeed;
    private int quantityLevel;
    public int ressourcesUse = 3;
    private int qualityLevel;
    private RessourceManager _ressourceManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
        _ressourceManager = FindFirstObjectByType<RessourceManager>();
    }

    // Update is called once per frame
    public void UpgradeRessourcesNeed() // reduis le nombre de ressources necessaire pouur craft et si ressource arrive a 0 ressource d'en dessous pour craft
    {
        RessourceNeeded ressourceUse = _ressourceNeeded[quantityLevel];
        _typeNeed = ressourceUse._ressourceUse[quantityLevel];
        if (ressourcesUse <= 0)
        {
            quantityLevel--;
            qualityLevel++;
            ressourcesUse = 3;
        }
        else ressourcesUse--;
    }
    public void UpgradeQuality()
    {

    }
}
