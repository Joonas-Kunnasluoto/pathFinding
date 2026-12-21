using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;

public class AStarPathFinding : MonoBehaviour
{
    [Header("Pathfinding")]
    // Map size
    public int Width = 20;
    public int Height = 20;

    // Start and end coords
    public Vector2Int StartCoord;
    public Vector2Int EndCoord;

    public bool RunAStar = false;

    [Header("Tile")]
    public GameObject Tile;

    // Data for the "graph"
    private ASNode[,] MapGrid;

    // Tile grid for representation
    private GameObject[,] Tiles;

    // "Queue" of seen nodes
    private List<ASNode> Queue = new List<ASNode>();

    // "Queue" of visited nodes
    private List<ASNode> Visited = new List<ASNode>();

    private bool IsComplete = false;

    private void SetRealCost(int i, int j, int c)
    {
        // Set the start coord cost to zero
        MapGrid[i, j].GCost = c;
        Tiles[i, j].GetComponentInChildren<TMP_Text>().text = c.ToString();
    }

    private void SetColor(int i, int j, Color color)
    {
        Tiles[i, j].GetComponentInChildren<MeshRenderer>().material.color = color;
    }

    private int GetNeighbourDistance(ASNode a, ASNode b)
    {
        //CAREFUL! a and b HAVE to be neighbours for this to work!
        if (a.Coord.x != b.Coord.x && a.Coord.y != b.Coord.y)
            return 14;
        else
            return 10;
    }

    private void ColorShortestPath()
    {
        ASNode current = MapGrid[EndCoord.x, EndCoord.y];
        while (current.PrevCoord != StartCoord)
        {
            current = MapGrid[current.PrevCoord.x, current.PrevCoord.y];
            SetColor(current.Coord.x, current.Coord.y, Color.yellow);
        }
    }

    private void StepAStar()
    {
        // - get the node with min cost: use Total Cost!!!
        int mincost = Queue.Min(x => x.FCost);
        ASNode current = Queue.Find(x => x.FCost == mincost);
        // - go through all its neighbours:
        for (int i = current.Coord.x - 1; i <= current.Coord.x + 1; i++)
        {
            for (int j = current.Coord.y - 1; j <= current.Coord.y + 1; j++)
            {
                if (i < 0 || i > Width - 1 || j < 0 || j > Height - 1 ||
                    (i == current.Coord.x && j == current.Coord.y))
                    continue;
                else
                {

                    ASNode neighbour = MapGrid[i, j];
                    if (neighbour.Blocked || Visited.Contains(neighbour)) continue;
                    //     - compute current cost + distance to neighbour
                    int distance = GetNeighbourDistance(current, neighbour);
                    int total_cost = current.GCost + distance;
                    Debug.Log("Dist: " + distance + ", Total cost: " + total_cost);

                    //     - if smaller than neighbour's cost: 
                    if (total_cost < neighbour.GCost) // ERROR!!!
                    {

                        //set neighbour's cost and prev coord
                        SetRealCost(i, j, total_cost);
                        neighbour.FCost = neighbour.GCost + neighbour.HCost;
                        neighbour.PrevCoord = current.Coord;
                    }


                    if(neighbour.Coord != StartCoord && neighbour.Coord != EndCoord)
                    SetColor(neighbour.Coord.x, neighbour.Coord.y, Color.aquamarine);

                    if(!Visited.Contains(neighbour) && !Queue.Contains(neighbour))
                        Queue.Add(neighbour);



                }
            }
            
        }
        //Remove current from queue
        Queue.Remove(current);
        // Add current to visited
        Visited.Add(current);
    }

    private void InitAStar()
    {

        ASNode n = MapGrid[StartCoord.x, StartCoord.y];
        n.FCost = n.GCost + n.HCost;
        Queue.Add(n);

        // Add all other nodes to queue (with Int.MaxValue cost)
       /* foreach (Node n in MapGrid)
        {
            if (!n.Blocked)
                Queue.Add(n);
        }*/
    }

    private int GetHeuristicDistance(Vector2Int a, Vector2Int b)
    {
        float dist_x = 10*(a.x - b.x);
        float dist_y = 10*(a.y - b.y);

        return (int) Mathf.Sqrt(dist_x*dist_x + dist_y*dist_y);


    }

    private void Dijkstra()
    {
        // Set start node cost to zero -- Done in start
        // Add start node to "queue" -- We need a List (or PriorityQueue?)

        // Add all other nodes to queue (with Int.MaxValue cost)
        foreach (ASNode n in MapGrid)
        {
            if (!n.Blocked)
                Queue.Add(n);
        }

        // While the queue is not empty:
        while (Queue.Count > 0)
        {

            // - get the node with min cost
            int mincost = Queue.Min(x => + x.GCost);
            ASNode current = Queue.Find(x => x.GCost == mincost);
            // - go through all its neighbours:
            for (int i = current.Coord.x - 1; i <= current.Coord.x + 1; i++)
            {
                for (int j = current.Coord.y - 1; j <= current.Coord.y + 1; j++)
                {
                    if (i < 0 || i > Width - 1 || j < 0 || j > Height - 1 ||
                        (i == current.Coord.x && j == current.Coord.y))
                        continue;
                    else
                    {

                        ASNode neighbour = MapGrid[i, j];
                        if (neighbour.Blocked) continue;
                        //     - compute current cost + distance to neighbour
                        int distance = GetNeighbourDistance(current, neighbour);
                        int total_cost = current.GCost + distance;
                        Debug.Log("Dist: " + distance + ", Total cost: " + total_cost);

                        //     - if smaller than neighbour's cost: 
                        if (total_cost < neighbour.GCost)
                        {

                            neighbour.GCost = total_cost;
                            //neighbour.FCost = neighbour.GCost + neighbour.HCost;
                            neighbour.PrevCoord = current.Coord;
                           
                        }

                        neighbour.FCost = neighbour.GCost + neighbour.HCost;

                        SetColor(neighbour.Coord.x, neighbour.Coord.y, Color.aquamarine);
                    }
                }
                //Remove current from queue
                Queue.Remove(current);

            }

        }
        IsComplete = true;
    }

    private void UpdateTiles()
    {

    }

    private void Awake()
    {
        // This just creates the array, but DOES NOT initialize the node-objects
        MapGrid = new ASNode[Width, Height];
        // Go through the whole grid
        for (int i = 0; i < Width; i++)
        {
            for (int j = 0; j < Height; j++)
            {
                MapGrid[i, j] = new ASNode(); // NEED TO INITIALIZE EACH ELEMENT!!!
                MapGrid[i, j].Coord.x = i;
                MapGrid[i, j].Coord.y = j;
                MapGrid[i, j].GCost = int.MaxValue;  // Set the cost as "max value"
                MapGrid[i, j].HCost = GetHeuristicDistance(MapGrid[i, j].Coord, EndCoord);
                MapGrid[i, j].PrevCoord.x = -1; // Also set the "path from as undefined"
                MapGrid[i, j].PrevCoord.y = -1; // for both x and y coords

            }
        }



        Tiles = new GameObject[Width, Height];

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Create the graphic representation of the grid
        for (int i = 0; i < Width; i++)
        {
            for (int j = 0; j < Height; j++)
            {
                // Store the gameobject in Tiles-grid, set this transform as the parent
                Tiles[i, j] = Instantiate(Tile,
                    new Vector3(MapGrid[i, j].Coord.x, MapGrid[i, j].Coord.y, 0),
                    Quaternion.identity, transform);

                Tiles[i, j].GetComponent<Coord>().Position = new Vector2Int(i, j);
            }

        }

        // Set the start coord cost to zero
        SetRealCost(StartCoord.x, StartCoord.y, 0);

        SetColor(StartCoord.x, StartCoord.y, Color.green);

        SetColor(EndCoord.x, EndCoord.y, Color.red);

        //MapGrid[StartCoord.x, StartCoord.y].Cost = 0;
        //Tiles[StartCoord.x, StartCoord.y].GetComponentInChildren<TMP_Text>().text = "0";

    }

    // Update is called once per frame
    void Update()
    {

        if (!RunAStar && !IsComplete)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                Vector2 mousePos = Mouse.current.position.ReadValue();

                if (Physics.Raycast(Camera.main.ScreenPointToRay(mousePos), out RaycastHit hit))
                {
                    Vector2Int pos = hit.transform.gameObject.GetComponent<Coord>().Position;
                    MapGrid[pos.x, pos.y].Blocked = !MapGrid[pos.x, pos.y].Blocked;

                    if (MapGrid[pos.x, pos.y].Blocked)
                        SetColor(pos.x, pos.y, Color.black);
                    else
                    {
                        if (pos != StartCoord && pos != EndCoord)
                            SetColor(pos.x, pos.y, Color.white);
                    }

                }

            }
        }


        if (RunAStar && !IsComplete)
        {
            if (Visited.Count == 0)
            {
                InitAStar();
            }

            if (!Visited.Contains(MapGrid[EndCoord.x, EndCoord.y]))
            {
                // Jos tutkittavia ruutuja ei enää ole, reittiä ei löytynyt..
                if (Queue.Count == 0)
                {
                    Debug.Log("Reittia ei loytynyt.");
                    IsComplete = true;
                    return;
                }

                StepAStar();
                foreach (ASNode n in Visited)
                {
                    if (n.Coord != StartCoord && n.Coord != EndCoord)
                        SetColor(n.Coord.x, n.Coord.y, Color.magenta);
                }
            }
            else
            {
                IsComplete = true;
                ColorShortestPath();
            }

        }
    }
}
