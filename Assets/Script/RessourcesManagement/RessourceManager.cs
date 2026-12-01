//AINE Noe
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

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

    void ConcreteModification(float _ConcreteModification)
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
    }

    //CheatCode
    public void OnAddConcrete()
    {
        _ConcreteNumber += _CheatCodeRessourcesNumber;
        _ConcreteValue.text = _ConcreteNumber.ToString();
    }

    public void OnAddMoxite()
    {
        _MoxiteNumber += _CheatCodeRessourcesNumber;
        _MoxiteValue.text = _MoxiteNumber.ToString();
    }

    public void OnAddPratanix()
    {
        _PratanixNumber += _CheatCodeRessourcesNumber;
        _PratanixValue.text = _PratanixNumber.ToString();
    }

    public void OnAddPlaxtaphore()
    {
        _PlaxtaphoreNumber += _CheatCodeRessourcesNumber;
        _PlaxtaphoreValue.text = _PlaxtaphoreNumber.ToString();
    }

    public void OnAddCorbanium()
    {
        _CorbaniumNumber += _CheatCodeRessourcesNumber;
        _CorbaniumValue.text = _CorbaniumNumber.ToString();
    }

    public void OnAddPhymbonium()
    {
        _PhymboniumNumber += _CheatCodeRessourcesNumber;
        _PhymboniumValue.text = _PhymboniumNumber.ToString();
    }
}
