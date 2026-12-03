using UnityEngine;

public class GetTowerCost : MonoBehaviour
{
    public TowerData TowerData;
    [HideInInspector] public int _towerCost;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _towerCost = TowerData.TowerCost;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
