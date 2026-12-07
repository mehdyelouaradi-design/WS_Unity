//AINE Noe
using System.Collections;
using UnityEngine;

public class Rafinery : MonoBehaviour
{
    [Tooltip("Level of the rafinery")]
    [SerializeField] private int _RafineryLevel;

    [Header("RessourcesBySecond")]
    [Tooltip("Quantity of ressource produce each second")]
    [SerializeField] private float _CurrencyProduce;
    [Tooltip("Quantity of ressource spent each second")]
    [SerializeField] private float _currencyNeeded;
    [SerializeField] private EnrichmenterSpecialization _EnrichmenterSpecialization;

    private Rafinery_Upgrade upRaf;
    private RessourceManager _RessourceManager;
    [SerializeField] private RessourceType ressourceToUse;
    [SerializeField] private RessourceType ressourcToGet;
    private Rafinery_Upgrade _rafineryUP;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _RafineryLevel = 1;
        _RessourceManager = FindFirstObjectByType<RessourceManager>();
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
        Rafine();
        /*switch (_RafineryLevel)
        {
            case 1:
                if (_RessourceManager.GetComponent<RessourceManager>()._ConcreteNumber >= _currencyNeeded)
                {
                    _RessourceManager.SendMessage("ConcreteModification", -_currencyNeeded);
                    _RessourceManager.SendMessage("MoxiteModification", _CurrencyProduce);
                }
                break;

            case 2:
                if (_RessourceManager.GetComponent<RessourceManager>()._MoxiteNumber >= _currencyNeeded)
                {
                    _RessourceManager.SendMessage("MoxiteModification", -_currencyNeeded);
                    _RessourceManager.SendMessage("PratanixModification", _CurrencyProduce);
                }
                break;

            case 3:
                if (_RessourceManager.GetComponent<RessourceManager>()._PratanixNumber >= _currencyNeeded)
                {
                    _RessourceManager.SendMessage("PratanixModification", -_currencyNeeded);
                    _RessourceManager.SendMessage("PlaxtaphoreModification", _CurrencyProduce);
                }
                break;

            case 4:
                if (_RessourceManager.GetComponent<RessourceManager>()._PlaxtaphoreNumber >= _currencyNeeded)
                {
                    _RessourceManager.SendMessage("PlaxtaphoreModification", -_currencyNeeded);
                    _RessourceManager.SendMessage("CorbaniumModification", _CurrencyProduce);
                }
                break;

            case 5:
                if (_RessourceManager.GetComponent<RessourceManager>()._CorbaniumNumber >= _currencyNeeded)
                {
                    _RessourceManager.SendMessage("CorbaniumModification", -_currencyNeeded);
                    _RessourceManager.SendMessage("PhymboniumModification", _CurrencyProduce);
                }
                break;

            case 6:
                switch (_EnrichmenterSpecialization)
                {
                    case EnrichmenterSpecialization.Concrete:
                        if (_RessourceManager.GetComponent<RessourceManager>()._ConcreteNumber >= _CurrencyProduce)
                        {
                            _RessourceManager.SendMessage("ConcreteModification", -_CurrencyProduce);
                            _RessourceManager.SendMessage("ConcreteModification", _currencyNeeded);
                        }
                        break;

                    case EnrichmenterSpecialization.Moxite:
                        if (_RessourceManager.GetComponent<RessourceManager>()._MoxiteNumber >= _CurrencyProduce)
                        {
                            _RessourceManager.SendMessage("MoxiteModification", -_CurrencyProduce);
                            _RessourceManager.SendMessage("MoxiteModification", _currencyNeeded);
                        }
                        break;

                    case EnrichmenterSpecialization.Pratanix:
                        if (_RessourceManager.GetComponent<RessourceManager>()._PratanixNumber >= _CurrencyProduce)
                        {
                            _RessourceManager.SendMessage("PratanixModification", -_CurrencyProduce);
                            _RessourceManager.SendMessage("PratanixModification", _currencyNeeded);
                        }
                        break;

                    case EnrichmenterSpecialization.Plaxtaphore:
                        if (_RessourceManager.GetComponent<RessourceManager>()._PlaxtaphoreNumber >= _CurrencyProduce)
                        {
                            _RessourceManager.SendMessage("PlaxtaphoreModification", -_CurrencyProduce);
                            _RessourceManager.SendMessage("PlaxtaphoreModification", _currencyNeeded);
                        }
                        break;

                    case EnrichmenterSpecialization.Corbanium:
                        if (_RessourceManager.GetComponent<RessourceManager>()._CorbaniumNumber >= _CurrencyProduce)
                        {
                            _RessourceManager.SendMessage("CorbaniumModification", -_CurrencyProduce);
                            _RessourceManager.SendMessage("CorbaniumModification", _currencyNeeded);
                        }
                        break;

                    case EnrichmenterSpecialization.Phymbonium:
                        if (_RessourceManager.GetComponent<RessourceManager>()._PhymboniumNumber >= _CurrencyProduce)
                        {
                            _RessourceManager.SendMessage("PhymboniumModification", -_CurrencyProduce);
                            _RessourceManager.SendMessage("PhymboniumModification", _currencyNeeded);
                        }
                        break;
                }
                break;
        }*/

        yield return new WaitForSeconds(1);
        StartCoroutine(RessourceProducton());
    }

    public void Rafine()
    {
        if (_RessourceManager.GetRessourcestAmount(ressourceToUse) >= _currencyNeeded)
        {
            _RessourceManager.Modify(ressourceToUse, -_currencyNeeded);
            _RessourceManager.Modify(ressourcToGet, _CurrencyProduce);
        }
    }
    public void ApplyQuantityUpgrade()
    {
        ressourceToUse = upRaf._typeNeed;
        _currencyNeeded = upRaf.ressourcesUse;
    }
}

