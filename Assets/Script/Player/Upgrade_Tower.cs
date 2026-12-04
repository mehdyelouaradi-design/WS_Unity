using Mono.Cecil;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class UpgradeData
{
    public float range;
    public float damage;
    public float fireRate;
    public List<RessourceCost> upCosts = new List<RessourceCost>();
}
public class Upgrade_Tower : MonoBehaviour
{
    [SerializeField] private List<UpgradeData> upgradesLevel = new List<UpgradeData>();
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] [Min(0)] private int CurrentLevel;

    private UpgradeData UpData;
    private UpgradeData upCost;
    private RessourceManager ressourceManager;
    private Tower selectedTower;
    private Tower TowerToUpgrade;
    void Start()
    {
        ressourceManager = FindFirstObjectByType<RessourceManager>();
        CloseUpgradePannel();
        TowerToUpgrade = GetComponent<Tower>();
    }
    public void Select(GameObject towerObject)
    {
        
        if (towerObject == null)
        {
            CloseUpgradePannel();
            return;
        }

        selectedTower = towerObject.GetComponentInChildren<Tower>();
        upgradePanel.SetActive(selectedTower != null);
    }
    public void CloseUpgradePannel()
    {
        selectedTower = null;
        upgradePanel.SetActive(false);
    }
    public void UpgradeRessourcesDrain()
    {
        if(CurrentLevel >= upgradesLevel.Count)return;
    }

    public void UpgradeDefenseStats()
    {
        print(CurrentLevel);
        if (CurrentLevel >= upgradesLevel.Count) return;
        UpgradeData next = upgradesLevel[CurrentLevel]; 

        if (!ressourceManager.TrySpend(next.upCosts))
        {
            print("pas de sous");
            return;
        }
        CurrentLevel++;
        TowerToUpgrade.ApplyUpgradeDefenseStats(next);
    }
}
