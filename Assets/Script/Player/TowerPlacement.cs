//Mehdy ELOUARADI

using System.Collections.Generic;
using System.Resources;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static Unity.Collections.AllocatorManager;
public class TowerPlacement : MonoBehaviour
{
    [SerializeField] private Grid grid;
    [SerializeField] private GameObject[] TowerPrefab;
    [SerializeField] private GameObject[] GhostPrefab;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private GridDisplay gridDisplay;

    
    private Upgrade_Tower upgrade_Tower;
    private UpgradeMine upMine;
    private Rafinery_Upgrade upRaf;
    private Color green = new Color(0f, 1f, 0f, 0.9f);
    private Color red = new Color(1f, 0f, 0f, 0.9f);
    private GameObject GhostTower;
    private int selectedIndex;
    private Camera cam;
    private Dictionary<Vector3Int, GameObject> occupiedCells = new Dictionary<Vector3Int, GameObject>();
    private GameObject Tower;
    private bool canSell;
    private RessourceManager _Ressource;
    private Dictionary<Vector3Int, List<RessourceCost>> paidCosts = new Dictionary<Vector3Int, List<RessourceCost>>();
    private GameObject towerCovered;
    private InputAction pointerPos, pointerClick, pointerCancel;

    void Start()
    {
        cam = Camera.main;
        _Ressource = FindFirstObjectByType<RessourceManager>();
        pointerPos = InputSystem.actions["Player/MousePosition"];
        pointerClick = InputSystem.actions["Player/PointerInterract"];
        pointerCancel = InputSystem.actions["Player/PointerCancel"];
    }

    void Update()
    {

        if (pointerCancel.WasPressedThisFrame())
        {
            CancelPlacement();
            LeaveSellMode();
            
                
            return;
        }

        Vector2 mousePosition = pointerPos.ReadValue<Vector2>();
        Ray ray = cam.ScreenPointToRay(mousePosition);

        LayerMask mask = GhostTower == null ? groundLayer | playerLayer : groundLayer;

        
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, mask))
        {

            Vector3Int gridPosition = grid.WorldToCell(hit.point);
            gridPosition.z = 0;
            bool NotOccupied = !occupiedCells.TryGetValue(gridPosition, out GameObject obj);
            bool clicked = pointerClick.WasPressedThisFrame() && !EventSystem.current.IsPointerOverGameObject();
            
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
                    if(upMine) upMine.CloseUpgradePannel();
                    if(upRaf) upRaf.CloseUpgradePannel();

                    upgrade_Tower = obj != null ? obj.GetComponentInChildren<Upgrade_Tower>() : null;
                    upMine = obj != null ? obj.GetComponentInChildren<UpgradeMine>() : null;
                    upRaf = obj != null ? obj.GetComponentInChildren<Rafinery_Upgrade>() : null;

                    if (upMine) upMine.Select(obj);
                    if(upRaf) upRaf.Select(obj);
                    if (upgrade_Tower) upgrade_Tower.Select(obj);

                    

                }
                return;
            }
            

            Vector3 cellCenter = grid.GetCellCenterWorld(gridPosition);
            cellCenter.y = hit.point.y;

            GhostTower.transform.position = cellCenter;
            SetGhostColor(gridPosition);

            if (clicked && NotOccupied)
            {
                Tower = null;
                PlaceTower(selectedIndex, cellCenter);
                if(Tower != null)
                {
                    occupiedCells.Add(gridPosition, Tower);
                    GetTowerCost cost = GhostPrefab[selectedIndex].GetComponentInChildren<GetTowerCost>(true);
                    cost.HidePannel();
                    paidCosts[gridPosition] = cost.Costs;
                }
                    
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
        GetTowerCost cost = GhostPrefab[index].GetComponentInChildren<GetTowerCost>(true);

        if (cost == null) return;

        if (!_Ressource.TrySpend(cost.Costs))
        {
            print("baaah t'es brock");
            return;
        }
        
        Tower = Instantiate(TowerPrefab[index], Pos, Quaternion.identity);
        CancelPlacement();
    }
    public void CancelPlacement()
    {
        if (GhostTower != null) Destroy(GhostTower);
        GhostTower = null;
        if (upgrade_Tower) upgrade_Tower.CloseUpgradePannel();
        if (upRaf) upRaf.CloseUpgradePannel();
        if (upMine) upMine.CloseUpgradePannel();
        gridDisplay.DisableGrid();
    }
    public void SetGhostColor(Vector3Int ghostPos)
    {
        Color color = occupiedCells.ContainsKey(ghostPos) ? red : green;
        foreach (Renderer r in GhostTower.GetComponentsInChildren<Renderer>())
        {
            r.GetComponent<Renderer>().material.color = color;
        }

    }
    public void SellTower(Vector3Int towerPos)
    {
        if (!occupiedCells.TryGetValue(towerPos, out GameObject tower)) return;
        if(paidCosts.TryGetValue(towerPos, out List<RessourceCost> costs))
        {
            foreach(RessourceCost cost in costs)
            {
                RessourceType type = cost.type;
                float amount = cost.amount;

                int gain = Mathf.FloorToInt(amount * 0.4f);
                _Ressource.Modify(type, gain);
            }
            paidCosts.Remove(towerPos);
        }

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