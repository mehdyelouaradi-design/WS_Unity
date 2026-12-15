//AINE Noe 
using System.Collections;
//using UnityEditor.U2D;
//using UnityEditor.UI;
using UnityEngine;
using UnityEngine.UI;

public class Rafinery : MonoBehaviour
{
    

    [Header("RessourcesBySecond")]
    [Tooltip("Quantity of ressource produce each second")]
    [SerializeField] private float _CurrencyProduce;
    [Tooltip("Quantity of ressource spent each second")]
    [SerializeField] private float _currencyNeeded;
    [SerializeField] private EnrichmenterSpecialization _EnrichmenterSpecialization;
    [SerializeField] private Button Start_Button;
    public Canvas canvas;
    [SerializeField] private bool RafineryIsStart;
    private Rafinery_Upgrade upRaf;
    private RessourceManager _RessourceManager;
    [SerializeField] private RessourceType ressourceToUse;
    [SerializeField] private RessourceType ressourcToGet;
    [SerializeField] private float ProductionSpeed = 1f;
    [SerializeField] private Sprite startIcon;
    [SerializeField] private Sprite PauseIcon;

    private Coroutine _productionCoroutine;
    private Camera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        _RessourceManager = FindFirstObjectByType<RessourceManager>();
        upRaf = GetComponent<Rafinery_Upgrade>();
        StartRafinery();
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
        while (_RessourceManager.GetRessourcestAmount(ressourceToUse) >= _currencyNeeded)
        {
            Rafine();
            yield return new WaitForSeconds(ProductionSpeed);
        }
        StopRafinery();
    }

    public void Rafine()
    {
        
        _RessourceManager.Modify(ressourceToUse, -_currencyNeeded);
        _RessourceManager.Modify(ressourcToGet, _CurrencyProduce);
        
    }
    public void ApplyUpgrade()
    {
        _currencyNeeded = upRaf.ressourcesUse;
        ressourceToUse = upRaf.TypeToUse;
        ressourcToGet = upRaf.TypeToGet;
    }
    public void StartRafinery()
    {
       
        if (!RafineryIsStart)
        {
            _productionCoroutine = StartCoroutine(RessourceProducton());

            Start_Button.image.sprite = startIcon;

            RafineryIsStart = true;
        }
        else
        {
            StopRafinery();
        } 
    }
    public void StopRafinery()
    {
        if (_productionCoroutine != null)
        {
            StopCoroutine(_productionCoroutine);
            Start_Button.image.sprite = PauseIcon;
            _productionCoroutine = null;
        }
        RafineryIsStart = false;
    }
}



