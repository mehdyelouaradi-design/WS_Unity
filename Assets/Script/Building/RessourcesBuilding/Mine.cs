//AINE Noe
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mine : MonoBehaviour
{
    [Tooltip("Level of the mine")]
    public int _MineLevel;

    [Header("RessourcesBySecond")]
    [Tooltip("Quantity of ressource produce each second")]
    public float _RessourcesValue;
    public float _ProductionCD;
    [Header("Ressource Quality")]
    public List<RessourceType> type;

    private RessourceManager _RessourceManager;

    void Start()
    {
        _MineLevel = 1;
        _RessourceManager = FindFirstObjectByType<RessourceManager>();
        StartCoroutine(RessourceProducton());
    }

    IEnumerator RessourceProducton()
    {
        if (_MineLevel > type.Count) _MineLevel = type.Count;
        switch(_MineLevel)
        {
            case 1:
                print("produit frrrr");
                _RessourceManager.Modify(type[_MineLevel -1],  _RessourcesValue);
                break;

            case 2:
                _RessourceManager.Modify(type[_MineLevel - 1], _RessourcesValue);
                break;

            case 3:
                _RessourceManager.Modify(type[_MineLevel - 1], _RessourcesValue);
                break;

            case 4:
                _RessourceManager.Modify(type[_MineLevel - 1], _RessourcesValue);
                break;

            case 5:
                _RessourceManager.Modify(type[_MineLevel - 1], _RessourcesValue);
                break;

            case 6:
                _RessourceManager.Modify(type[_MineLevel - 1], _RessourcesValue);
                break;
        }

        yield return new WaitForSeconds(_ProductionCD);
        StartCoroutine(RessourceProducton());
    }
    public void ApplyUpgrade(UpgradeQuantityCost up)
    {
        _RessourcesValue = up.ressourcesValue;
        print(_RessourcesValue);
    }
}
