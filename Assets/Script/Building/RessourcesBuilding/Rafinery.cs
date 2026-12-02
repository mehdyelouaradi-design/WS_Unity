//AINE Noe
using System.Collections;
using UnityEngine;

public class Rafinery : MonoBehaviour
{
    [Tooltip("Level of the rafinery")]
    [SerializeField] private int _RafineryLevel;

    [Header("RessourcesBySecond")]
    [Tooltip("Quantity of ressource produce each second")]
    [SerializeField] private float _RessourcesValue;
    [Tooltip("Quantity of ressource spent each second")]
    [SerializeField] private float _ChangeValue;
    [SerializeField] private EnrichmenterSpecialization _EnrichmenterSpecialization;

    private GameObject _RessourceManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _RafineryLevel = 1;
        _RessourceManager = GameObject.FindWithTag("RessourceManager");
        StartCoroutine(RessourceProducton());
    }

    public enum EnrichmenterSpecialization
    {
        Concrete,
        Moxite,
        Pratanix,
        Plaxtaphore,
        Corbanium,
        Phymbonium
    }

    IEnumerator RessourceProducton()
    {
        switch (_RafineryLevel)
        {
            case 1:
                if (_RessourceManager.GetComponent<RessourceManager>()._ConcreteNumber >= _ChangeValue)
                {
                    _RessourceManager.SendMessage("ConcreteModification", -_ChangeValue);
                    _RessourceManager.SendMessage("MoxiteModification", _RessourcesValue);
                }
                break;

            case 2:
                if (_RessourceManager.GetComponent<RessourceManager>()._MoxiteNumber >= _ChangeValue)
                {
                    _RessourceManager.SendMessage("MoxiteModification", -_ChangeValue);
                    _RessourceManager.SendMessage("PratanixModification", _RessourcesValue);
                }
                break;

            case 3:
                if (_RessourceManager.GetComponent<RessourceManager>()._PratanixNumber >= _ChangeValue)
                {
                    _RessourceManager.SendMessage("PratanixModification", -_ChangeValue);
                    _RessourceManager.SendMessage("PlaxtaphoreModification", _RessourcesValue);
                }
                break;

            case 4:
                if (_RessourceManager.GetComponent<RessourceManager>()._PlaxtaphoreNumber >= _ChangeValue)
                {
                    _RessourceManager.SendMessage("PlaxtaphoreModification", -_ChangeValue);
                    _RessourceManager.SendMessage("CorbaniumModification", _RessourcesValue);
                }
                break;

            case 5:
                if (_RessourceManager.GetComponent<RessourceManager>()._CorbaniumNumber >= _ChangeValue)
                {
                    _RessourceManager.SendMessage("CorbaniumModification", -_ChangeValue);
                    _RessourceManager.SendMessage("PhymboniumModification", _RessourcesValue);
                }
                break;

            case 6:
                switch(_EnrichmenterSpecialization)
                {
                    case EnrichmenterSpecialization.Concrete:
                        if (_RessourceManager.GetComponent<RessourceManager>()._ConcreteNumber >= _RessourcesValue)
                        {
                            _RessourceManager.SendMessage("ConcreteModification", -_RessourcesValue);
                            _RessourceManager.SendMessage("ConcreteModification", _ChangeValue);
                        }
                        break;

                    case EnrichmenterSpecialization.Moxite:
                        if (_RessourceManager.GetComponent<RessourceManager>()._MoxiteNumber >= _RessourcesValue)
                        {
                            _RessourceManager.SendMessage("MoxiteModification", -_RessourcesValue);
                            _RessourceManager.SendMessage("MoxiteModification", _ChangeValue);
                        }
                        break;

                    case EnrichmenterSpecialization.Pratanix:
                        if (_RessourceManager.GetComponent<RessourceManager>()._PratanixNumber >= _RessourcesValue)
                        {
                            _RessourceManager.SendMessage("PratanixModification", -_RessourcesValue);
                            _RessourceManager.SendMessage("PratanixModification", _ChangeValue);
                        }
                        break;

                    case EnrichmenterSpecialization.Plaxtaphore:
                        if (_RessourceManager.GetComponent<RessourceManager>()._PlaxtaphoreNumber >= _RessourcesValue)
                        {
                            _RessourceManager.SendMessage("PlaxtaphoreModification", -_RessourcesValue);
                            _RessourceManager.SendMessage("PlaxtaphoreModification", _ChangeValue);
                        }
                        break;

                    case EnrichmenterSpecialization.Corbanium:
                        if (_RessourceManager.GetComponent<RessourceManager>()._CorbaniumNumber >= _RessourcesValue)
                        {
                            _RessourceManager.SendMessage("CorbaniumModification", -_RessourcesValue);
                            _RessourceManager.SendMessage("CorbaniumModification", _ChangeValue);
                        }
                        break;

                    case EnrichmenterSpecialization.Phymbonium:
                        if (_RessourceManager.GetComponent<RessourceManager>()._PhymboniumNumber >= _RessourcesValue)
                        {
                            _RessourceManager.SendMessage("PhymboniumModification", -_RessourcesValue);
                            _RessourceManager.SendMessage("PhymboniumModification", _ChangeValue);
                        }
                        break;
                }
                break;
        }

        yield return new WaitForSeconds(1);
        StartCoroutine(RessourceProducton());
    }
}
