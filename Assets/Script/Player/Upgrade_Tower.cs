//Mehdy EL OUARADI
using System.Collections.Generic;
using TMPro;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class UpgradeData
{
    public float range;
    public float fireRate;
    public float gainDamage;

    public List<RessourceCost> upStatCosts = new List<RessourceCost>();
}
[System.Serializable]
public class UpgradeRessourceDrain
{
    public float RessourceDrain;
    public float lossDamage;
    public List<RessourceCost> upResCosts = new List<RessourceCost>();
}
public class Upgrade_Tower : MonoBehaviour
{
    [SerializeField] private List<UpgradeData> upgradesStatsLevel = new List<UpgradeData>(); // upgrade stats defensives de la tour

    [SerializeField] private List<UpgradeRessourceDrain> upgradesRessourcesLevel = new List<UpgradeRessourceDrain>(); // upgrade le nb de ressources recuperer en tuant un ennemi
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] [Min(0)] private int CurrentLevel;
    [SerializeField] int MaxLevel;

    [Header ("Affichage des Stats")]
    [SerializeField] private TextMeshProUGUI Damage_Txt;
    [SerializeField] private TextMeshProUGUI FireRate_Txt;
    [SerializeField] private TextMeshProUGUI Range_Text;
    [SerializeField] private TextMeshProUGUI CurrentLevel_Text;
    [SerializeField] private Button _upgradeButton;
    [SerializeField] private GameObject _UpgradedStatPannel;

    [Header("Affichage des Stats apres Upgrade")]
    [SerializeField] private TextMeshProUGUI Upgrade_Damage_Txt;
    [SerializeField] private TextMeshProUGUI Upgrade_FireRate_Txt;
    [SerializeField] private TextMeshProUGUI Upgrade_Range_Text;
    [SerializeField] private TextMeshProUGUI NextLevel_text;

    private float getNextDamage;
    private float getNextRange;
    private float getNextFireRate;

    private UpgradeData getData;
    private RessourceManager ressourceManager;
    private Tower selectedTower;
    private Tower TowerToUpgrade;
    private int ressourceLevel = 0;
    private int DefenseLevel = 0;
    void Start()
    {
        DontShowNextLevelStats();
        ressourceManager = FindFirstObjectByType<RessourceManager>();
        CloseUpgradePannel();
        TowerToUpgrade = GetComponent<Tower>();
        print(CurrentLevel);
        SetStat(getData, 0);
        print(DefenseLevel);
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
        
        if (!ressourceManager.TrySpend(nextLevel.upResCosts))
        {
            print("pas de sous");
            return;
        }
        ressourceLevel++;
        CurrentLevel++;
        TowerToUpgrade.ApplyRessourcesUpgrade(nextLevel);
    }

    public void UpgradeDefenseStats()
    {
        if (CurrentLevel >= MaxLevel)
        {
            return;
        }

        UpgradeData nextLevel = upgradesStatsLevel[DefenseLevel];
       
        if (DefenseLevel >= MaxLevel) return;

        if (!ressourceManager.TrySpend(nextLevel.upStatCosts))
        {
            return;
        }
        DefenseLevel++;
        
        CurrentLevel++;
        

        TowerToUpgrade.ApplyUpgradeDefenseStats(nextLevel);
        SetStat(nextLevel, DefenseLevel);

    }
    public void SetStat(UpgradeData data , int index)
    {
        
        Damage_Txt.text = TowerToUpgrade._Damage.ToString("F1");
        FireRate_Txt.text = TowerToUpgrade._fireRate.ToString();
        Range_Text.text = TowerToUpgrade.Range.radius.ToString();
        CurrentLevel_Text.text = CurrentLevel.ToString();

        if(CurrentLevel < MaxLevel && index < upgradesStatsLevel.Count)
        {
            data = upgradesStatsLevel[index];
            float getDamage = TowerToUpgrade._Damage * data.gainDamage;
            Upgrade_Damage_Txt.text = getDamage.ToString("0.0");
            Upgrade_FireRate_Txt.text = data.fireRate.ToString();
            Upgrade_Range_Text.text = data.range.ToString();
            int nextLevel = CurrentLevel;
            nextLevel++;
            NextLevel_text.text = nextLevel++.ToString();
        }
        else
        {
            DontShowNextLevelStats();
        }
    }
    public void ShowNextLevelStats()
    {
        if(CurrentLevel < MaxLevel)
            _UpgradedStatPannel.SetActive(true);
        else 
            DontShowNextLevelStats();
    }
    public void DontShowNextLevelStats()
    {
        _UpgradedStatPannel.SetActive(false);
    }
}
