//Mehdy ELOUARADI

using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
public class TowerPlacement : MonoBehaviour
{
    [SerializeField] private Grid grid;
    [SerializeField] private GameObject[] TowerPrefab;
    [SerializeField] private GameObject[] GhostPrefab;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private GridDisplay gridDisplay;

    private Upgrade_Tower upgrade_Tower;
    private Color green = new Color(0f, 1f, 0f, 0.9f);
    private Color red = new Color(1f, 0f, 0f, 0.9f);
    private GameObject GhostTower;
    private int selectedIndex;
    private Camera cam;
    private Dictionary<Vector3Int, GameObject> occupiedCells = new Dictionary<Vector3Int, GameObject>();
    private GameObject Tower;
    private bool canSell;
    private RessourceManager _Ressource;

    private GameObject towerCovered;

    void Start()
    {
        cam = Camera.main;
        _Ressource = FindFirstObjectByType<RessourceManager>();
    }

    void Update()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            CancelPlacement();
            LeaveSellMode();
            if(upgrade_Tower)
                upgrade_Tower.CloseUpgradePannel();
            return;
        }

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePosition);

        LayerMask mask = GhostTower == null ? groundLayer | playerLayer : groundLayer;

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, mask))
        {

            Vector3Int gridPosition = grid.WorldToCell(hit.point);
            gridPosition.z = 0;
            bool NotOccupied = !occupiedCells.TryGetValue(gridPosition, out GameObject obj);
            bool clicked = Mouse.current.leftButton.wasPressedThisFrame
                       && !EventSystem.current.IsPointerOverGameObject();
            foreach (var getTower in occupiedCells)
            {
                if (hit.collider.transform.IsChildOf(getTower.Value.transform))
                {
                    gridPosition = getTower.Key;
                    obj = getTower.Value;
                    break;
                }
            }
            if (canSell)
            { 
                SetTowerColor(obj);
                if (clicked)
                {
                    SellTower(gridPosition);
                }
                return;
            }
            else if (GhostTower == null)
            {
                
                if (clicked) 
                {
                    if (upgrade_Tower) upgrade_Tower.CloseUpgradePannel();
                    upgrade_Tower = obj != null ? obj.GetComponentInChildren<Upgrade_Tower>() : null;

                    Debug.Log($"Script trouvé : {upgrade_Tower}");

                    if (upgrade_Tower) upgrade_Tower.Select(obj);
                }
                return;
            }
            

            Vector3 cellCenter = grid.GetCellCenterWorld(gridPosition);
            cellCenter.y = hit.point.y;
            SetGhostColor(gridPosition);

            GhostTower.transform.position = cellCenter;

            if (clicked && NotOccupied)
            {
                Tower = null;
                PlaceTower(selectedIndex, cellCenter);
                if(Tower != null)
                    occupiedCells.Add(gridPosition, Tower);
            }
          
        }


    }
    public void SelectTower(int index)
    {
        CancelPlacement();
        LeaveSellMode();
        gridDisplay.EnableGrid();
        GhostTower = Instantiate(GhostPrefab[index]);
        selectedIndex = index;

    }
    public void PlaceTower(int index, Vector3 Pos)
    {
        GetTowerCost cost = GhostTower.GetComponent<GetTowerCost>();
        if (_Ressource._ConcreteNumber >= cost._towerCost)
        {
            Tower = Instantiate(TowerPrefab[index], Pos, Quaternion.identity);
            GameObject.FindWithTag("RessourceManager").SendMessage("ConcreteModification", - cost._towerCost);
            CancelPlacement();
        }
        else
            print("pas assez de sous");
    }
    public void CancelPlacement()
    {
        if (GhostTower != null) Destroy(GhostTower);
        GhostTower = null;
        if (upgrade_Tower) upgrade_Tower.CloseUpgradePannel();
        gridDisplay.DisableGrid();
    }
    public void SetGhostColor(Vector3Int ghostPos)
    {
        Color color = occupiedCells.ContainsKey(ghostPos) ? red : green;
        GhostTower.GetComponentInChildren<Renderer>().material.color = color;
    }
    public void SellTower(Vector3Int towerPos)
    {
        if (!occupiedCells.TryGetValue(towerPos, out GameObject tower)) return;
        Tower data = tower.GetComponentInChildren<Tower>();

        int gain = Mathf.RoundToInt(data._TowerCost * 0.4f);

        GameObject.FindWithTag("RessourceManager").SendMessage("ConcreteModification", gain);

        SetTowerColor(null);
        Destroy(occupiedCells[towerPos]);
        occupiedCells.Remove(towerPos);
        LeaveSellMode();
    }
    public void SellMode()
    {
        CancelPlacement();
        gridDisplay.EnableGrid();
        canSell = true;
    }
    public void LeaveSellMode()
    {
        canSell = false;
        gridDisplay.DisableGrid();
        SetTowerColor(null);
    }
     public void SetTowerColor(GameObject _tower)
     {
        if (_tower == towerCovered) return;

        if (towerCovered != null)
        {
            foreach (Renderer renderer in towerCovered.GetComponentsInChildren<Renderer>())
            { 
                renderer.SetPropertyBlock(null);
            }
        }
            towerCovered = _tower;
        if (towerCovered != null)
        {

            MaterialPropertyBlock block = new MaterialPropertyBlock();
            block.SetColor("_Color", red);
            block.SetColor("_BaseColor", red);   

            foreach (Renderer r in towerCovered.GetComponentsInChildren<Renderer>())
            {
                r.GetComponent<Renderer>().SetPropertyBlock(block);
            }
        }
    }
}