//Mehdy EL OUARADI
using NUnit.Framework;
using System.Collections.Generic;
using System.Resources;
using UnityEngine;

[System.Serializable]
public class UpgradeQuantityCost
{
    public List<RessourceCost> costs = new List<RessourceCost>();
    public float ressourcesValue;
}

[System.Serializable]   
public class UpgradeQualityCost
{
    public List<RessourceCost> UpCosts = new List<RessourceCost>();
}
public class UpgradeMine : MonoBehaviour
{
   
    private Mine mine;
    

    private RessourceManager _ressourceManager;
    private int currentLevel;
    private int QualityLevel;
    private int QuantityLevel = 1;

    
    [Header("Upgrade quality")]
    [SerializeField] private List<UpgradeQualityCost> upQuality = new List<UpgradeQualityCost>();

    [Header("Upgrade quantity")]
    [SerializeField] private List<UpgradeQuantityCost> upQuantity = new List<UpgradeQuantityCost>();

    [SerializeField] private int maxLevel;
    [SerializeField] private GameObject upgradePanel;

    void Start()
    {
        mine = GetComponent<Mine>();
        CloseUpgradePannel();
        _ressourceManager = FindFirstObjectByType<RessourceManager>();

        
    }
    public void UpgradeCurrencyQuantity()
    {
        if (currentLevel >= maxLevel) return;
        UpgradeQuantityCost nextLevel = upQuantity[QuantityLevel];
        if (!_ressourceManager.TrySpend(nextLevel.costs))
        {
            print("pas de sous");
            return;
        }
        mine.ApplyUpgrade(nextLevel);
        QuantityLevel++;
        currentLevel++;
    }
    public void UpgradeCurrencyQuality()
    {
        if (currentLevel >= maxLevel) return;
        UpgradeQualityCost nextLevel = upQuality[QualityLevel];
        if (!_ressourceManager.TrySpend(nextLevel.UpCosts))
        {
            print("pas de sous");
            return;
        }
        QualityLevel++; 
        currentLevel++;
        mine._MineLevel++;
    }

    public void CloseUpgradePannel()
    {
        upgradePanel.SetActive(false);
    }

    public void Select(GameObject towerObject)
    {

        if (towerObject == null)
        {
            CloseUpgradePannel();
            return;
        }
        upgradePanel.SetActive(towerObject != null);
    }
}
