//Mehdy EL OUARADI
using NUnit.Framework;
using System.Collections.Generic;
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

    public RessourceType TypeToGet => _typeToGet;
    public RessourceType TypeToUse => _typeToUse;
    void Start()
    {
        print(_ressourceNeeded[0]);
        _ressourceManager = FindFirstObjectByType<RessourceManager>();
        _rafinery = GetComponent<Rafinery>();
        _typeToGet = _ressourceproduce[qualityGet];
        _rafinery.ApplyUpgrade();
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
        _typeToUse = _ressourceNeeded[_ressourceNeedIndex];
        _typeToGet = _ressourceproduce[qualityGet];
        _rafinery.ApplyUpgrade();
    }
    public void CloseUpgradePannel()
    {
        UpgradePannel.SetActive(false);
    }

    public void Select(GameObject towerObject)
    {

        if (towerObject == null)
        {
            CloseUpgradePannel();
            return;
        }
        UpgradePannel.SetActive(towerObject != null);
    }
    
}
