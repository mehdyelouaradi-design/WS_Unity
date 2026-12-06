using Mono.Cecil;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class UpgradeData
{
    public float range;
    public float fireRate;
    public List<RessourceCost> upCosts = new List<RessourceCost>();
}
[System.Serializable]
public class UpgradeRessourceDrain
{
    public float RessourceDrain;
    public List<RessourceCost> upCosts = new List<RessourceCost>();
}
public class Upgrade_Tower : MonoBehaviour
{
    [SerializeField] private List<UpgradeData> upgradesStatsLevel = new List<UpgradeData>(); // upgrade stats defensives de la tour

    [SerializeField] private List<UpgradeRessourceDrain> upgradesRessourcesLevel = new List<UpgradeRessourceDrain>(); // upgrade le nb de ressources recuperer en tuant un ennemi
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] [Min(0)] private int CurrentLevel;
    [SerializeField] int MaxLevel;

    public float gainDamage;
    public float lossDamage;
    private UpgradeData UpData;
    private UpgradeData upCost;
    private RessourceManager ressourceManager;
    private Tower selectedTower;
    private Tower TowerToUpgrade;
    private int ressourceLevel = 0;
    private int DefenseLevel = 0;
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
        if (CurrentLevel >= MaxLevel)
        {
            print("nv max");
            return;
        }
        UpgradeRessourceDrain nextLevel = upgradesRessourcesLevel[ressourceLevel];
        if (ressourceLevel >= upgradesRessourcesLevel.Count -1) return;
        if (!ressourceManager.TrySpend(nextLevel.upCosts))
        {
            print("pas de sous");
            return;
        }
        ressourceLevel++;
        CurrentLevel++;
        print("ressource level " + ressourceLevel);
        TowerToUpgrade.ApplyRessourcesUpgrade(nextLevel);
    }

    public void UpgradeDefenseStats()
    {
        
        if (CurrentLevel >= MaxLevel)
        {
            print("nv max");
            return;
        }
        UpgradeData nextLevel = upgradesStatsLevel[DefenseLevel];
        if (DefenseLevel >= upgradesStatsLevel.Count -1) return;

        if (!ressourceManager.TrySpend(nextLevel.upCosts))
        {
            print("pas de sous");
            return;
        }
        DefenseLevel++;
        CurrentLevel++;
        TowerToUpgrade.ApplyUpgradeDefenseStats(nextLevel);
    }
}
