//Mehdy EL OUARADI
using UnityEngine;

public class GridDisplay : MonoBehaviour
{
    [SerializeField] private Grid grid;
    [SerializeField] private Material lineMaterial;
    [SerializeField] private int columns = 10;
    [SerializeField] private int rows = 10;
    [SerializeField] private float lineWidth = 0.05f;
    [SerializeField] private float height = 0f; 
    void Start()
    {
        for (int x = 0; x <= columns; x++)
        {
            CreateLine(new Vector3Int(x, 0, 0), new Vector3Int(x, rows, 0));
        }

        for (int y = 0; y <= rows; y++)
        {
            CreateLine(new Vector3Int(0, y, 0), new Vector3Int(columns, y, 0));
        }
        DisableGrid();
    }

    private void CreateLine(Vector3Int start, Vector3Int end)
    {
        GameObject lineObject = new GameObject("GridLine");
        lineObject.transform.SetParent(transform);

        LineRenderer line = lineObject.AddComponent<LineRenderer>();
        line.material = lineMaterial;
        line.startWidth = lineWidth;
        line.endWidth = lineWidth;
        line.positionCount = 2;
        line.SetPosition(0, grid.CellToWorld(start) + Vector3.up * height);
        line.SetPosition(1, grid.CellToWorld(end) + Vector3.up * height);
    }

    public void EnableGrid()
    {
        gameObject.SetActive(true);
    }
    public void DisableGrid()
    {
        gameObject.SetActive(false);
    }
}

