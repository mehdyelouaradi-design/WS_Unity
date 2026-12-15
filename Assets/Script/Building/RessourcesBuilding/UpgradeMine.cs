//Mehdy EL OUARADI // COUSIN Pierre
//using NUnit.Framework;
using System.Collections.Generic;
//using System.Resources;
using TMPro;
//using UnityEditor.Search;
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
    [SerializeField] private int currentLevel;
    private int QualityLevel;
    private int QuantityLevel = 1;

    [Header("Modèles par niveau")]
    [SerializeField] private List<GameObject> levelModels = new List<GameObject>();

  
    [Header("Upgrade quality")]
    [SerializeField] private List<UpgradeQualityCost> upQuality = new List<UpgradeQualityCost>();

    [Header("Upgrade quantity")]
    [SerializeField] private List<UpgradeQuantityCost> upQuantity = new List<UpgradeQuantityCost>();

    [SerializeField] private int maxLevel;
    [SerializeField] private GameObject upgradePanel;

    [Header("Affichage des Stats")]
    [SerializeField] private TextMeshProUGUI Ressource_Mined;
    [SerializeField] private TextMeshProUGUI Quantity_Mined;
    [SerializeField] private TextMeshProUGUI Level;

    [Header("Affichage des Stats apres Upgrade")]
    [SerializeField] private TextMeshProUGUI Upgrade_Ressource_Mined;
    [SerializeField] private TextMeshProUGUI Upgrade_Quantity_Mined;
    [SerializeField] private GameObject _UpgradedQuantityStatPannel;
    [SerializeField] private GameObject _UpgradedQualityStatPannel;
    [SerializeField] private GameObject _NextLevel;

    [SerializeField] private TextMeshProUGUI NextLevel;

    void Start()
    {
        mine = GetComponent<Mine>();
        CloseUpgradePannel();
        _ressourceManager = FindFirstObjectByType<RessourceManager>();

        UpdateModel();

        dontShowNextLevel();
        DontShowNextQualityLevelStats();
        DontShowNextQuantityLevelStats();
        SetStat();
        
    }

    private void UpdateModel()
    {
        if (levelModels.Count == 0) return;

        int index = Mathf.Clamp(currentLevel, -1, levelModels.Count - 1);

        for (int i = 0; i < levelModels.Count; i++)
            levelModels[i].SetActive(i == index);
    }

    public void UpgradeCurrencyQuantity()
    {
        if (currentLevel >= maxLevel || QuantityLevel >= upQuantity.Count) return;
        UpgradeQuantityCost nextLevel = upQuantity[QuantityLevel];
        if (!_ressourceManager.TrySpend(nextLevel.costs))
        {
            print("pas de sous");
            return;
        }
        mine.ApplyUpgrade(nextLevel);
        QuantityLevel++;
        currentLevel++;
        SetStat();
        UpdateModel();
    }
    public void UpgradeCurrencyQuality()
    {
        if (currentLevel >= maxLevel || QualityLevel >= upQuality.Count) return;
        UpgradeQualityCost nextLevel = upQuality[QualityLevel];
        if (!_ressourceManager.TrySpend(nextLevel.UpCosts))
        {
            print("pas de sous");
            return;
        }
        QualityLevel++; 
        currentLevel++;
        mine._MineLevel++;
        SetStat();
        UpdateModel();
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
    public void SetStat()
    {
        Quantity_Mined.text = mine._RessourcesValue.ToString() + " /s";
        if (QualityLevel < mine.type.Count)
            Ressource_Mined.text = mine.type[QualityLevel].ToString();
        Level.text = currentLevel.ToString();

        bool hasNext = currentLevel < maxLevel
            && QualityLevel + 1 < mine.type.Count
            && QuantityLevel < upQuantity.Count;

        if (hasNext)
        {
            Upgrade_Quantity_Mined.text = upQuantity[QuantityLevel].ressourcesValue.ToString() + " /s";
            Upgrade_Ressource_Mined.text = mine.type[QualityLevel + 1].ToString();
            NextLevel.text = (currentLevel + 1).ToString();
        }
        else
        {
            DontShowNextQualityLevelStats();
            DontShowNextQuantityLevelStats();
            dontShowNextLevel();
        }
    }


    public void ShowNextQualityLevelStats()
    {
        if (currentLevel < maxLevel)
        {
            _UpgradedQualityStatPannel.SetActive(true);
            showNextLevel();
        }
        else
            DontShowNextQualityLevelStats();
            dontShowNextLevel();
    }
    public void DontShowNextQualityLevelStats()
    {
        _UpgradedQualityStatPannel.SetActive(false);
        dontShowNextLevel();

    }


    public void ShowNextQuantityLevelStats()
    {
        if (currentLevel < maxLevel)
        {
            _UpgradedQuantityStatPannel.SetActive(true);
            showNextLevel();
        }

        else
            DontShowNextQuantityLevelStats();
            dontShowNextLevel();

    }
    public void DontShowNextQuantityLevelStats()
    {
        _UpgradedQuantityStatPannel.SetActive(false);
        dontShowNextLevel();
    }
    public void showNextLevel()
    {
        _NextLevel.SetActive(true);
    }
    public void dontShowNextLevel()
    {
        _NextLevel.SetActive(false);
    }
}

