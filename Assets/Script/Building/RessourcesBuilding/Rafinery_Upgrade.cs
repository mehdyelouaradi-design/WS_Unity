//Mehdy EL OUARADI
using NUnit.Framework;
using System.Collections.Generic;
using System.Transactions;
using TMPro;
using UnityEngine;

[System.Serializable]
public class RessourceNeeded
{
    public List<RessourceCost> costs = new List<RessourceCost>();
}
[System.Serializable]
public class RessourceProduce
{
    public List<RessourceCost> costs = new List<RessourceCost>();
}
public class Rafinery_Upgrade : MonoBehaviour
{
    [SerializeField] private GameObject UpgradePannel;
    [SerializeField] private float test;
    [SerializeField] private int currentLevel;
    [SerializeField] private int maxLevel;
    

    [Header("Ressources Upgrade")]
    [SerializeField] private List<RessourceType> _ressourceNeeded = new List<RessourceType>();
    [SerializeField] private List<RessourceNeeded>_RessCost = new List<RessourceNeeded>();

    [Header("Quality Upgrade")]
    [SerializeField] private List<RessourceType> _ressourceproduce = new List<RessourceType>();
    [SerializeField] private List<RessourceProduce> upQualityCost = new List<RessourceProduce>();

    private RessourceType _typeToUse; 
    private RessourceType _typeToGet;
    private int _RessLevel;
    private int _qualityLevel;
    private int _ressourceNeedIndex = 0;
    public int ressourcesUse = 3;
    private int qualityGet = 0;
    private RessourceManager _ressourceManager;
    private Rafinery _rafinery;

    private bool showQuality;
    private bool showQuantity;
    public RessourceType TypeToGet => _typeToGet;
    public RessourceType TypeToUse => _typeToUse;


    [Header("Affichage des Stats")]
    [SerializeField] private TextMeshProUGUI Quality_Rafine;
    [SerializeField] private TextMeshProUGUI Quantity_Used;
    [SerializeField] private TextMeshProUGUI Level;

    [Header("Affichage des Stats apres Upgrade")]
    [SerializeField] private TextMeshProUGUI Upgraded_Quality_Rafine;
    [SerializeField] private TextMeshProUGUI Upgraded_Quantity_Used;
    [SerializeField] private GameObject _UpgradedPannel;

    [SerializeField] private TextMeshProUGUI NextLevel;
    void Start()
    {
        _ressourceManager = FindFirstObjectByType<RessourceManager>();
        _ressourceManager = FindFirstObjectByType<RessourceManager>();
        _rafinery = GetComponent<Rafinery>();
        _typeToGet = _ressourceproduce[qualityGet];
        _rafinery.ApplyUpgrade();
        DontShowUpgradedQualityStat();
        DontShowUpgradedQuantityStat();
        SetStat();
        CloseUpgradePannel();
    }

    // reduis le nombre de ressources necessaire pouur craft et si ressource arrive a 0 ressource d'en dessous pour craft
    public void UpgradeRessourcesNeed() 
    {
        if (currentLevel >= maxLevel) return;
        RessourceNeeded nextLevel = _RessCost[_RessLevel];

        if (!_ressourceManager.TrySpend(nextLevel.costs))
        {
            print("pas de sous");
            return;
        }
        if (ressourcesUse <= 1 && _ressourceNeedIndex <= 0)
        {
            return;
        }

        if (ressourcesUse <= 1)
        {
            ressourcesUse = 3;
            _ressourceNeedIndex--;
            _typeToUse = _ressourceNeeded[_ressourceNeedIndex];

        }
        else
        {
            ressourcesUse--;
        }
        currentLevel++;
        _RessLevel++;
        print(ressourcesUse);
        _rafinery.ApplyUpgrade();
        SetStat();
    }
    public void UpgradeQuality()
    {
        if (currentLevel >= maxLevel) return;

        RessourceProduce nextLevel = upQualityCost[_qualityLevel];

        if (!_ressourceManager.TrySpend(nextLevel.costs))
        {
            print("pas de sous");
            return;
        }

        print("upgradeQuality");

        currentLevel++;
        _ressourceNeedIndex++;
        qualityGet++;
        _qualityLevel++;
        _typeToUse = _ressourceNeeded[_ressourceNeedIndex];
        _typeToGet = _ressourceproduce[qualityGet];
        _rafinery.ApplyUpgrade();
        SetStat();
    }
    public void CloseUpgradePannel()
    {
        UpgradePannel.SetActive(false);
        _rafinery.canvas.enabled = false;
    }

    public void Select(GameObject towerObject)
    {

        if (towerObject == null)
        {
            CloseUpgradePannel();
            return;
        }
        UpgradePannel.SetActive(towerObject != null);
        _rafinery.canvas.enabled = true;
    }

    public void SetStat()
    {
        Level.text = currentLevel.ToString();
        Quantity_Used.text = TypeToUse.ToString() + " x" + ressourcesUse.ToString();
        Quality_Rafine.text = TypeToGet.ToString() + " x1";


        if (currentLevel >= maxLevel)
        {
            showQuality = false;
            showQuantity = false;
            _UpgradedPannel.SetActive(false);
            return;
        }

        if (showQuality && qualityGet + 1 < _ressourceproduce.Count)
        {
            Upgraded_Quality_Rafine.text = _ressourceproduce[qualityGet + 1].ToString() + " x1";
            Upgraded_Quantity_Used.text = _ressourceNeeded[_ressourceNeedIndex + 1].ToString() + " x" + ressourcesUse.ToString();
        }
        if (showQuantity)
        {
            float resUse = ressourcesUse - 1;
            Upgraded_Quantity_Used.text = TypeToUse.ToString() + " x" + resUse.ToString();
            Upgraded_Quality_Rafine.text = Quality_Rafine.text;
            if (resUse<= 1 && _ressourceNeedIndex < _ressourceNeeded.Count) 
            {
                resUse = 1;
                Upgraded_Quantity_Used.text = TypeToUse.ToString() + " x" + resUse.ToString();
                Upgraded_Quality_Rafine.text = Quality_Rafine.text;
            }
            if (resUse <= 1 && _ressourceNeedIndex < _ressourceNeeded.Count)
            {
                resUse = 3;
                Upgraded_Quantity_Used.text = _ressourceNeeded[_ressourceNeedIndex - 1].ToString() + " x" + resUse.ToString();
                Upgraded_Quality_Rafine.text = Quality_Rafine.text;
            }
        }
    }
    
    public void ShowUpgradedQualityStat()
    {
        if(currentLevel >= maxLevel)
        {
            SetStat();
            
            return;
        }
        showQuality = true;
        SetStat();
        _UpgradedPannel.SetActive(true);
    }

    public void DontShowUpgradedQualityStat()
    {
        showQuality = false;
        _UpgradedPannel.SetActive(false);
    }

    public void ShowUpgradedQuantityStat()
    {
        if(currentLevel >= maxLevel)
        {
            SetStat();
            
            return;
        }
        showQuantity = true;
        SetStat();

        _UpgradedPannel.SetActive(true);
    }

    public void DontShowUpgradedQuantityStat()
    {
        _UpgradedPannel.SetActive(false);
        showQuantity = false;
    }


}
