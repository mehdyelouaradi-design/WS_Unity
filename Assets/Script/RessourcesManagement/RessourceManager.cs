//AINE Noe
using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public enum RessourceType { Concrete, Moxite, Pratanix, Plaxtaphore, Corbanium, Phymbonium }

[System.Serializable]
public class RessourceCost
{
    public RessourceType type;  
    [Min(0)] public float amount;
}

public class RessourceManager : MonoBehaviour
{
    [Header("TextTarget")]
    [SerializeField] private TMP_Text _ConcreteValue;
    [SerializeField] private TMP_Text _MoxiteValue;
    [SerializeField] private TMP_Text _PratanixValue;
    [SerializeField] private TMP_Text _PlaxtaphoreValue;
    [SerializeField] private TMP_Text _CorbaniumValue;
    [SerializeField] private TMP_Text _PhymboniumValue;

    [Header("CheatCode")]
    [SerializeField] private float _CheatCodeRessourcesNumber;

    [Header("RessourceInStorage")]
    public float _ConcreteNumber;
    public float _MoxiteNumber;
    public float _PratanixNumber;
    public float _PlaxtaphoreNumber;
    public float _CorbaniumNumber;
    public float _PhymboniumNumber;

    void Start()
    {
        _ConcreteNumber = 500;
        _ConcreteValue.text = _ConcreteNumber.ToString();
        _MoxiteNumber = 0;
        _MoxiteValue.text = _MoxiteNumber.ToString();
        _PratanixNumber = 0;
        _PratanixValue.text = _PratanixNumber.ToString();
        _PlaxtaphoreNumber = 0;
        _PlaxtaphoreValue.text = _PlaxtaphoreNumber.ToString();
        _CorbaniumNumber = 0;
        _CorbaniumValue.text = _CorbaniumNumber.ToString();
        _PhymboniumNumber = 0;
        _PhymboniumValue.text = _PhymboniumNumber.ToString();
    }

  /*  void ConcreteModification(float _ConcreteModification)
    {
        _ConcreteNumber += _ConcreteModification;
        _ConcreteValue.text = _ConcreteNumber.ToString();
    }

    void MoxiteModification(float _MoxiteModification)
    {
        _MoxiteNumber += _MoxiteModification;
        _MoxiteValue.text = _MoxiteNumber.ToString();
    }

    void PratanixModification(float _PratanixModification)
    {
        _PratanixNumber += _PratanixModification;
        _PratanixValue.text = _PratanixNumber.ToString();
    }

    void PlaxtaphoreModification(float _PlaxtaphoreModification)
    {
        _PlaxtaphoreNumber += _PlaxtaphoreModification;
        _PlaxtaphoreValue.text = _PlaxtaphoreNumber.ToString();
    }

    void CorbaniumModification(float _CorbaniumModification)
    {
        _CorbaniumNumber += _CorbaniumModification;
        _CorbaniumValue.text = _CorbaniumNumber.ToString();
    }

    void PhymboniumModification(float _PhymboniumModification)
    {
        _PhymboniumNumber += _PhymboniumModification;
        _PhymboniumValue.text = _PhymboniumNumber.ToString();
    }*/

    public float GetRessourcestAmount(RessourceType type)
    {
        switch (type)
        {
            case RessourceType.Concrete: return _ConcreteNumber;
            case RessourceType.Moxite: return _MoxiteNumber;
            case RessourceType.Pratanix: return _PratanixNumber;
            case RessourceType.Plaxtaphore: return _PlaxtaphoreNumber;
            case RessourceType.Corbanium: return _CorbaniumNumber;
            case RessourceType.Phymbonium: return _PhymboniumNumber;
            default: return 0;
        }
    }
    public void Modify(RessourceType type, float value)
    {
        switch (type)
        {
            case RessourceType.Concrete: _ConcreteNumber += value; break;
            case RessourceType.Moxite: _MoxiteNumber += value; break;
            case RessourceType.Pratanix: _PratanixNumber += value; break;
            case RessourceType.Plaxtaphore: _PlaxtaphoreNumber += value; break;
            case RessourceType.Corbanium: _CorbaniumNumber += value; break;
            case RessourceType.Phymbonium: _PhymboniumNumber += value; break;
                
        }
        UpdateUI();
    }

    public void UpdateUI()
    {
        _ConcreteValue.text = _ConcreteNumber.ToString();
        _MoxiteValue.text = _MoxiteNumber.ToString();
        _PratanixValue.text = _PratanixNumber.ToString();
        _PlaxtaphoreValue.text = _PlaxtaphoreNumber.ToString();
        _CorbaniumValue.text = _CorbaniumNumber.ToString();
        _PhymboniumValue.text = _PhymboniumNumber.ToString();
        
    }
    public bool TrySpend(List<RessourceCost> costs)
    {
        foreach (RessourceCost c in costs)
            if (GetRessourcestAmount(c.type) < c.amount) return false;

        foreach (RessourceCost c in costs)
            Modify(c.type, -c.amount);  
        return true;
    }

    //CheatCode
    public void OnAddConcrete()
    {
        _ConcreteNumber += _CheatCodeRessourcesNumber;
        UpdateUI();

    }

    public void OnAddMoxite()
    {
        _MoxiteNumber += _CheatCodeRessourcesNumber;
        UpdateUI();
    }

    public void OnAddPratanix()
    {
        _PratanixNumber += _CheatCodeRessourcesNumber;
        UpdateUI();
    }

    public void OnAddPlaxtaphore()
    {
        _PlaxtaphoreNumber += _CheatCodeRessourcesNumber;
        UpdateUI();
    }
     
    public void OnAddCorbanium()
    {
        _CorbaniumNumber += _CheatCodeRessourcesNumber;
        UpdateUI();
    }

    public void OnAddPhymbonium()
    {
        _PhymboniumNumber += _CheatCodeRessourcesNumber;
        UpdateUI();
    }
}
