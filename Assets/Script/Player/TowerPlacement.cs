//Mehdy ELOUARADI

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
public class TowerPlacement : MonoBehaviour
{
    [SerializeField] private Grid grid;
    [SerializeField] private GameObject CellInicator;
    [SerializeField] private GameObject[] TowerPrefab;
    [SerializeField] private GameObject[] GhostPrefab;
    [SerializeField] private LayerMask groundLayer;

    private GameObject GhostTower;
    private int selectedIndex;
    private Camera cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        
    }

    // Update is called once per frame
    void Update()
    {

        if (GhostTower == null) return;
        Vector2 mousePosition = Mouse.current.position.ReadValue();


        Ray ray = cam.ScreenPointToRay(mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, groundLayer) )
        {

            Vector3Int gridPosition = grid.WorldToCell(hit.point);
            gridPosition.y = 0;


            Vector3 cellCenter = grid.GetCellCenterWorld(gridPosition);
            cellCenter.y = hit.point.y;

            CellInicator.transform.position = cellCenter;

            GhostTower.transform.position = cellCenter;
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                PlaceTower(selectedIndex, cellCenter);
            }
            if (Mouse.current.rightButton.wasPressedThisFrame) 
            {
                CancelPlacement();
            }
        }

    }
    public void SelectTower(int index)
    {
        CancelPlacement();
        GhostTower = Instantiate(GhostPrefab[index]);
        selectedIndex = index;
    }
    public void PlaceTower(int index,Vector3 Pos)
    {
        Instantiate(TowerPrefab[index], Pos, Quaternion.identity);
        CancelPlacement();
    }
    public void CancelPlacement()
    {
        if (GhostTower != null) Destroy(GhostTower);
        GhostTower = null;
    }
}
