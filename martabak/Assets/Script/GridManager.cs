
using UnityEngine;

/// <summary>
/// Grid 5 baris x 9 kolom.
/// Posisi GameObject ini = titik tengah petak kiri-bawah.
/// </summary>
public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    [Header("Ukuran Grid")]
    public int rows = 5;
    public int cols = 9;
    public float cellSize = 1.2f;

    [Header("Opsional")]
    public GameObject cellVisualPrefab;

    [Header("Tampilan Grid")]
    public Color gridLineColor = new Color(1f, 0.9f, 0.7f, 0.4f);
    public float gridLineWidth = 0.025f;
    public Material gridLineMaterial;

    GameObject[,] occupants;

    public float LoseX => transform.position.x - cellSize;

    public float SpawnX =>
        transform.position.x + (cols - 1) * cellSize + cellSize * 2f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("GridManager duplikat ditemukan.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        occupants = new GameObject[rows, cols];

        CreateGridLines();

        if (cellVisualPrefab != null)
        {
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Instantiate(
                        cellVisualPrefab,
                        CellToWorld(r, c),
                        Quaternion.identity,
                        transform
                    );
                }
            }
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    void CreateGridLines()
    {
        if (gridLineMaterial == null)
        {
            Shader shader = Shader.Find("Sprites/Default");

            if (shader == null)
            {
                Debug.LogError("Shader Grid Line tidak ditemukan!");
                return;
            }

            gridLineMaterial = new Material(shader);
        }

        Vector3 origin = transform.position;

        float left = origin.x - cellSize / 2f;
        float right = origin.x + (cols - 0.5f) * cellSize;
        float bottom = origin.y - cellSize / 2f;
        float top = origin.y + (rows - 0.5f) * cellSize;

        // Garis horizontal
        for (int r = 0; r <= rows; r++)
        {
            float y = bottom + r * cellSize;

            CreateLine(
                new Vector3(left, y, 0f),
                new Vector3(right, y, 0f)
            );
        }

        // Garis vertikal
        for (int c = 0; c <= cols; c++)
        {
            float x = left + c * cellSize;

            CreateLine(
                new Vector3(x, bottom, 0f),
                new Vector3(x, top, 0f)
            );
        }
    }

    void CreateLine(Vector3 start, Vector3 end)
    {
        GameObject lineObject = new GameObject("GridLine");
        lineObject.transform.SetParent(transform);

        LineRenderer line = lineObject.AddComponent<LineRenderer>();

        line.positionCount = 2;
        line.useWorldSpace = true;

        line.SetPosition(0, start);
        line.SetPosition(1, end);

        line.startWidth = gridLineWidth;
        line.endWidth = gridLineWidth;

        line.material = gridLineMaterial;
        line.startColor = gridLineColor;
        line.endColor = gridLineColor;

        line.sortingOrder = 1;
    }

    public Vector3 CellToWorld(int row, int col)
    {
        Vector3 origin = transform.position;

        return new Vector3(
            origin.x + col * cellSize,
            origin.y + row * cellSize,
            0f
        );
    }

    public bool TryWorldToCell(
        Vector2 world,
        out int row,
        out int col)
    {
        Vector2 local = world - (Vector2)transform.position;

        col = Mathf.RoundToInt(local.x / cellSize);
        row = Mathf.RoundToInt(local.y / cellSize);

        return row >= 0 && row < rows &&
               col >= 0 && col < cols;
    }

    public bool IsFree(int row, int col)
    {
        return occupants[row, col] == null;
    }

    public void Occupy(int row, int col, GameObject obj)
    {
        occupants[row, col] = obj;
    }

    public void Free(int row, int col, GameObject obj)
    {
        if (row < 0 || row >= rows ||
            col < 0 || col >= cols)
        {
            return;
        }

        if (occupants[row, col] == obj)
        {
            occupants[row, col] = null;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.white;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                Vector3 center = transform.position +
                    new Vector3(c * cellSize, r * cellSize, 0f);

                Gizmos.DrawWireCube(
                    center,
                    new Vector3(cellSize, cellSize, 0f)
                );
            }
        }

        // Garis kalah
        Gizmos.color = Color.red;

        float top = transform.position.y + rows * cellSize;
        float bottom = transform.position.y - cellSize;

        Gizmos.DrawLine(
            new Vector3(LoseX, bottom, 0f),
            new Vector3(LoseX, top, 0f)
        );

        // Garis spawn
        Gizmos.color = Color.green;

        Gizmos.DrawLine(
            new Vector3(SpawnX, bottom, 0f),
            new Vector3(SpawnX, top, 0f)
        );
    }
}
