//AINE Noe
using System.Collections;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private int _MineLevel;

    [Header("RessourcesBySecond")]
    [SerializeField] private float _Level1Ressources;
    [SerializeField] private float _Level2Ressources;
    [SerializeField] private float _Level3Ressources;
    [SerializeField] private float _Level4Ressources;
    [SerializeField] private float _Level5Ressources;
    [SerializeField] private float _Level6Ressources;

    private GameObject _RessourceManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _MineLevel = 1;
        _RessourceManager = GameObject.FindWithTag("RessourceManager");
        _RessourceManager.SendMessage("ConcreteModification", _Level1Ressources);
        StartCoroutine(RessourceProducton());
    }

    IEnumerator RessourceProducton()
    {
        switch(_MineLevel)
        {
            case 1:
                _RessourceManager.SendMessage("ConcreteModification", _Level1Ressources);
                break;

            case 2:
                _RessourceManager.SendMessage("MoxiteModification", _Level2Ressources);
                break;

            case 3:
                _RessourceManager.SendMessage("PratanixModification", _Level3Ressources);
                break;

            case 4:
                _RessourceManager.SendMessage("PlaxtaphoreModification", _Level4Ressources);
                break;

            case 5:
                _RessourceManager.SendMessage("CorbaniumModification", _Level5Ressources);
                break;

            case 6:
                _RessourceManager.SendMessage("PhymboniumModification", _Level6Ressources);
                break;
        }

        yield return new WaitForSeconds(1);
        StartCoroutine(RessourceProducton());
    }
}
