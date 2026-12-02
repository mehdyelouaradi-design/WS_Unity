//AINE Noe
using System.Collections;
using UnityEngine;

public class Mine : MonoBehaviour
{
    [Tooltip("Level of the mine")]
    [SerializeField] private int _MineLevel;

    [Header("RessourcesBySecond")]
    [Tooltip("Quantity of ressource produce each second")]
    [SerializeField] private float _RessourcesValue;

    private GameObject _RessourceManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _MineLevel = 1;
        _RessourceManager = GameObject.FindWithTag("RessourceManager");
        StartCoroutine(RessourceProducton());
    }

    IEnumerator RessourceProducton()
    {
        switch(_MineLevel)
        {
            case 1:
                _RessourceManager.SendMessage("ConcreteModification", _RessourcesValue);
                break;

            case 2:
                _RessourceManager.SendMessage("MoxiteModification", _RessourcesValue);
                break;

            case 3:
                _RessourceManager.SendMessage("PratanixModification", _RessourcesValue);
                break;

            case 4:
                _RessourceManager.SendMessage("PlaxtaphoreModification", _RessourcesValue);
                break;

            case 5:
                _RessourceManager.SendMessage("CorbaniumModification", _RessourcesValue);
                break;

            case 6:
                _RessourceManager.SendMessage("PhymboniumModification", _RessourcesValue);
                break;
        }

        yield return new WaitForSeconds(1);
        StartCoroutine(RessourceProducton());
    }
}
