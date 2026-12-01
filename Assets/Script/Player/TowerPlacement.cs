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
    [SerializeField] private GridDisplay gridDisplay;

    private Color green = new Color(0f, 1f, 0f, 0.5f);
    private Color red = new Color(1f, 0f, 0f, 0.5f);
    private GameObject GhostTower;
    private int selectedIndex;
    private Camera cam;
    private Dictionary<Vector3Int, GameObject> occupiedCells = new Dictionary<Vector3Int, GameObject>();
    private GameObject Tower;
    private bool canSell;

    private GameObject towerCovered;
    void Start()
    {
        cam = Camera.main;

    }

    void Update()
    {


        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            CancelPlacement();
            LeaveSellMode();
            return;
        }

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, groundLayer))
        {

            Vector3Int gridPosition = grid.WorldToCell(hit.point);
            gridPosition.z = 0;
            bool NotOccupied = !occupiedCells.TryGetValue(gridPosition, out GameObject obj);
            bool clicked = Mouse.current.leftButton.wasPressedThisFrame
                       && !EventSystem.current.IsPointerOverGameObject();
            if (canSell)
            {
                SetTowerColor(obj);
                print(obj);
                if (clicked)
                {
                    SellTower(gridPosition);
                }
            }
            if (GhostTower == null) return;

            Vector3 cellCenter = grid.GetCellCenterWorld(gridPosition);
            cellCenter.y = hit.point.y;
            print(cellCenter.y);
            SetGhostColor(gridPosition);

            GhostTower.transform.position = cellCenter;

            if (clicked && NotOccupied)
            {
                PlaceTower(selectedIndex, cellCenter);
                occupiedCells.Add(gridPosition, Tower);
            }
            else
            {
                SetTowerColor(null); 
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
        Tower = Instantiate(TowerPrefab[index], Pos, Quaternion.identity);
        CancelPlacement();
    }
    public void CancelPlacement()
    {
        if (GhostTower != null) Destroy(GhostTower);
        GhostTower = null;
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
            foreach (Renderer r in towerCovered.GetComponentsInChildren<Renderer>())
            { 
                r.SetPropertyBlock(null);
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