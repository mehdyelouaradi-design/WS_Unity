//Mehdy ELOUARADI

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
public class TowerPlacement : MonoBehaviour
{
    [SerializeField] private Grid grid;
    [SerializeField] private GameObject CellInicator;

    [SerializeField] private GameObject TowerPrefab;
    [SerializeField] private GameObject GhostPrefab;
    [SerializeField] private LayerMask groundLayer;

    private GameObject GhostTower;
    private Camera cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        GhostTower = Instantiate(GhostPrefab);
        GhostTower.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
        if (!GhostTower.activeSelf) return;
     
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
                PlaceTower(TowerPrefab, cellCenter);
            }
            if (Mouse.current.rightButton.wasPressedThisFrame) 
            {
                CancelPlacement();
            }
        }

    }
    public void SelectTower()
    {
        GhostTower.SetActive(true);
    }
    public void PlaceTower(GameObject TowerPrefab, Vector3 Pos)
    {
        Instantiate(TowerPrefab, Pos, Quaternion.identity);
    }
    public void CancelPlacement()
    {
        GhostTower.SetActive(false);
    }
}
