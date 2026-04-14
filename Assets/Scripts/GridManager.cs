using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;

    [Header("Grid Dimensions")]
    public int rows = 6;
    public int cols = 9;
    public int layers = 2;
    public float cellSize = 1.2f;
    
    private Dictionary<string, GameObject> cellGrid = new Dictionary<string, GameObject>();
    
    [HideInInspector]
    public float topSurfaceY;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        GenerateGrid();
    }

    void GenerateGrid()
    {
        GameObject parentSystem = new GameObject("ContainerGridSystem");
        parentSystem.transform.position = transform.position;

        // Calculate start positions to center the grid
        float startX = -(cols * cellSize) / 2f + (cellSize / 2f);
        float startZ = -(rows * cellSize) / 2f + (cellSize / 2f);
        
        float maxY = float.MinValue;

        for (int l = 1; l <= layers; l++)
        {
            for (int r = 1; r <= rows; r++)
            {
                for (int c = 1; c <= cols; c++)
                {
                    string cellName = $"Cell_R{r}_C{c}_L{l}";
                    GameObject cell = new GameObject(cellName);
                    cell.transform.SetParent(parentSystem.transform);
                    
                    float xPos = startX + (c - 1) * cellSize;
                    float zPos = startZ + (r - 1) * cellSize;
                    float yPos = (l - 1) * cellSize;
                    
                    cell.transform.localPosition = new Vector3(xPos, yPos, zPos);
                    
                    BoxCollider box = cell.AddComponent<BoxCollider>();
                    box.size = new Vector3(cellSize, cellSize, cellSize);
                    box.isTrigger = true; // Make it invisible logically

                    cellGrid.Add(cellName, cell);
                    
                    if (yPos > maxY) maxY = yPos;
                }
            }
        }
        
        // Target surface height slightly above the highest container layer
        topSurfaceY = maxY + cellSize;
    }

    void Start()
    {
        if (AlertSystem.Instance != null)
        {
            AlertSystem.Instance.SetSurfaceHeight(topSurfaceY);
        }
    }

    public GameObject GetCell(int r, int c, int l)
    {
        string name = $"Cell_R{r}_C{c}_L{l}";
        if (cellGrid.TryGetValue(name, out GameObject cell))
        {
            return cell;
        }
        return null;
    }
}
