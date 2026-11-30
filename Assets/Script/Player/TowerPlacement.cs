//Mehdy ELOUARADI

using System.Collections.Generic;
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
    void Start()
    {
        cam = Camera.main;
        
    }

    void Update()
    {

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            CancelPlacement();

            return;
        }

        Ray ray = cam.ScreenPointToRay(mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, groundLayer) )
        {

            Vector3Int gridPosition = grid.WorldToCell(hit.point);
            gridPosition.z = 0;
            bool NotOccupied = !occupiedCells.TryGetValue(gridPosition, out GameObject obj);
            bool clicked = Mouse.current.leftButton.wasPressedThisFrame
                       && !EventSystem.current.IsPointerOverGameObject();

            if (clicked && canSell)
            {
                SellTower(gridPosition);
            }
            if (GhostTower == null) return;

            Vector3 cellCenter = grid.GetCellCenterWorld(gridPosition);
            cellCenter.y = hit.point.y;

            SetGhostColor(gridPosition);

            GhostTower.transform.position = cellCenter;

            if (clicked && NotOccupied)
            {
                PlaceTower(selectedIndex, cellCenter);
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
    public void PlaceTower(int index,Vector3 Pos)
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
        
        if (!occupiedCells.TryGetValue(ghostPos, out Tower)) GhostTower.GetComponent<Renderer>().material.color = green;
        
        else GhostTower.GetComponent<Renderer>().material.color = red;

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
        canSell = true;
    }
    public void LeaveSellMode()
    {
        canSell = false;
    }
}
