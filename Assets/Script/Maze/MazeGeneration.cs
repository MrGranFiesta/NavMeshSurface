
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;

public class Maze : MonoBehaviour
{
    [Header("Variables de la configuracion del laberinto")]
    public int width = 10;
    public int height = 10;
    public float cellSize = 1.0f;

    [Header("Variables de los prefab")]
    public GameObject cellPrefab;

    public NavMeshSurface navMesh;

    private MazeCell[,] grid;

    void Start()
    {
        InitialGrid();
        GenerateMaze(0, 0);
        CreateEntranceAndExit();
        navMesh.BuildNavMesh();
    }

    private void InitialGrid()
    {
        grid = new MazeCell[width, height];
        for (int x = 0; x < width; x++) {
            for (int y = 0; y < height; y++) {
                Vector3 position = new Vector3(x * cellSize, 0, y * cellSize);
                GameObject newCell = Instantiate(cellPrefab, position + gameObject.transform.position, Quaternion.identity, transform);
                grid[x, y] = new MazeCell(x, y, newCell);
            }
        }
    }

    private void GenerateMaze(int x, int y)
    {
        grid[x, y].isVisited = true;

        List<(int dx, int dy, Dirrection wallA, Dirrection wallB)> directions = new List<(int dx, int dy, Dirrection wallA, Dirrection wallB)>
        {
            (0, 1, Dirrection.NORTH, Dirrection.SOUTH),
            (0, -1, Dirrection.SOUTH, Dirrection.NORTH),
            (1, 0, Dirrection.EAST, Dirrection.WEST),
            (-1, 0, Dirrection.WEST, Dirrection.EAST),
        };

        for (int i = 0; i < directions.Count; i++)
        {
            var temp = directions[i];
            int r = Random.Range(i, directions.Count);
            directions[i] = directions[r];
            directions[r] = temp;
        }

        foreach (var direction in directions) {
            int nx = x + direction.dx;
            int ny = y + direction.dy;

            if (nx >= 0 && ny >= 0 && nx < width && ny < height && !grid[nx, ny].isVisited)
            {
                grid[x, y].RemoveWall(direction.wallA);
                grid[nx, ny].RemoveWall(direction.wallB);
                GenerateMaze(nx, ny);
            }
        }
    }

    private void CreateEntranceAndExit()
    {
        // Entrada abajo
        int entranceX = Random.Range(0, width);
        grid[entranceX, 0].RemoveWall(Dirrection.SOUTH);

        // Salida arriba
        int exitX = Random.Range(0, width);
        grid[exitX, height - 1].RemoveWall(Dirrection.NORTH);
    }
}
