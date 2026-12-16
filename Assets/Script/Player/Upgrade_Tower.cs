//Mehdy EL OUARADI // Cousin Pierre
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
    [SerializeField] private TextMeshProUGUI UpgradeCostTxt;
    [SerializeField] private List<Sprite> _UpgradeCostSprite;
    [SerializeField] private Image currentSprite;

    [Header("Modèles par niveau")]
    [SerializeField] private List<GameObject> levelModels = new List<GameObject>();
     
    private int modelIndex = 0;

    private int spriteIndex;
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
        UpdateModel();   // <-- ajouté, en premier
        CloseUpgradePannel();
        DontShowNextLevelStats();
        ressourceManager = FindFirstObjectByType<RessourceManager>();
        
        TowerToUpgrade = GetComponent<Tower>();
        print(CurrentLevel);
        SetStat(getData, 0);
        
    }
    private void Update()
    {
        foreach (Canvas c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            Debug.Log($"Canvas : {c.name} | parent principal : {c.transform.root.name}", c);
        }
    }
    private void UpdateModel()
    {
        if (levelModels.Count == 0) return;

        int index = Mathf.Clamp(modelIndex, 0, levelModels.Count - 1);

        for (int i = 0; i < levelModels.Count; i++)
        {
            if (levelModels[i] != null)
                levelModels[i].SetActive(i == index);
        }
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
        if (CurrentLevel >= MaxLevel || ressourceLevel >= upgradesRessourcesLevel.Count)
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
        modelIndex++;       // <-- ajouté
        UpdateModel();      // <-- ajouté

        TowerToUpgrade.ApplyRessourcesUpgrade(nextLevel);
        SetStat(null, DefenseLevel);   // <-- ajouté, pour rafraîchir le niveau affiché
    }

    public void UpgradeDefenseStats()
    {
        if (CurrentLevel >= MaxLevel || DefenseLevel >= upgradesStatsLevel.Count)
        {
            return;
        }

        UpgradeData nextLevel = upgradesStatsLevel[DefenseLevel];

        if (!ressourceManager.TrySpend(nextLevel.upStatCosts))
        {
            return;
        }
        DefenseLevel++;
        CurrentLevel++;
        modelIndex++;       // <-- ajouté
        UpdateModel();      // <-- ajouté

        TowerToUpgrade.ApplyUpgradeDefenseStats(nextLevel);
        SetStat(nextLevel, DefenseLevel);
    }
    public void SetStat(UpgradeData data , int index)
    {
        
        Damage_Txt.text = TowerToUpgrade._Damage.ToString("F1");
        FireRate_Txt.text = TowerToUpgrade._fireRate.ToString();
        Range_Text.text = TowerToUpgrade.Range.radius.ToString();
        CurrentLevel_Text.text = CurrentLevel.ToString();
        if (spriteIndex < _UpgradeCostSprite.Count)
        {
            currentSprite.sprite = _UpgradeCostSprite[spriteIndex];
            spriteIndex++;
        }
        else 
        { 
            currentSprite = null;
            UpgradeCostTxt = null;
        }
        if (CurrentLevel < MaxLevel && index < upgradesStatsLevel.Count)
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
