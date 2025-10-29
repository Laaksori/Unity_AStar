using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AStar_v2 : MonoBehaviour
{
    public Tile startTile;
    public Tile endTile;
    public float delay = 1f;
    public int startTileX = 0;
    public int startTileY = 0;
    public int targetTileX = 0;
    public int targetTileY = 0;
    public List<Tile> path = new List<Tile>();
    public Dictionary<(int x, int y), Tile> tiles = new Dictionary<(int, int), Tile>();

    private HashSet<Tile> openList = new HashSet<Tile>();
    private HashSet<Tile> closedList = new HashSet<Tile>();

    public void FindPath()
    {
        StartCoroutine(FindPathCoroutine());
       
    }

    private Tile GetTileWithLowestFCost()
    {
        Tile cheapestTile = null;
        int lowestFCost = int.MaxValue;

        foreach (Tile tile in openList) // find the cheapest option in open tiles
        {
            if (tile.fCost < lowestFCost || (tile.fCost == lowestFCost && tile.hCost < (cheapestTile?.hCost ?? int.MaxValue)))
            {
                cheapestTile = tile;
                lowestFCost = tile.fCost;
            }
        }

        return cheapestTile;
    }

    private List<Tile> GetNeighbors(Tile tile)
    {
        List<Tile> neighbors = new List<Tile>();

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0) continue; // check surrounding tiles and add them to tile neighbors if eligible

                (int x, int y) neighborPos = (tile.position.x + x, tile.position.y + y);

                if (tiles.ContainsKey(neighborPos))
                {
                    Tile neighbor = tiles[neighborPos];
                    if (neighbor.passable)
                    {
                        neighbors.Add(neighbor);
                    }
                    else
                    {
                        Debug.Log("Unpassable tile");
                    }
                }
                else
                {
                    Debug.Log("out of bounds");
                }
            }
        }

        return neighbors;
    }

    private void ConstructPath(Tile targetTile)
    {
        Tile current = targetTile;

        while (current != null)
        {
            path.Add(current);
            current.SetBackgroundColor(Color.blue); // shortest path is set to blue
            current = current.parent;
        }

        path.Reverse(); // create the path from the start
    }
    
    public int GetDistance(Tile tile1, Tile tile2) // Get the euclidean distance as int
    {
        int dstX = Mathf.Abs(tile1.position.x - tile2.position.x);
        int dstY = Mathf.Abs(tile1.position.y - tile2.position.y);

        if (dstX > dstY)
            return 14 * dstY + 10 * (dstX - dstY);
        return 14 * dstX + 10 * (dstY - dstX);
    }

    public void SetStartAndEndTiles()
    {
        startTile = tiles[(startTileX, startTileY)];
        startTile.SetBackgroundColor(Color.cyan);
        endTile = tiles[(targetTileX, targetTileY)];
        endTile.SetBackgroundColor(Color.red);
    }
    private IEnumerator FindPathCoroutine()
    {
        openList.Clear();
        closedList.Clear();
        path.Clear();

        startTile.SetGCost(0);
        startTile.SetHCost(GetDistance(startTile, endTile));
        startTile.SetFCost();

        openList.Add(startTile);

        while (openList.Count > 0)
        {
            Tile currentTile = GetTileWithLowestFCost(); // current tile is the cheapest tile out of the open tiles

            if (currentTile == endTile)
            {
                ConstructPath(currentTile);
                Debug.Log("Path found!");
                yield break;
            }

            openList.Remove(currentTile); // remove current tile from open tiles and close it
            closedList.Add(currentTile); 
            currentTile.SetBackgroundColor(Color.white); 

            foreach (Tile neighbor in GetNeighbors(currentTile)) // Check neighbors that haven't been calculated and are passable
            {
                if (closedList.Contains(neighbor) || !neighbor.passable)
                    continue;

                int tentativeGCost = currentTile.gCost + GetDistance(currentTile, neighbor);

                if (!openList.Contains(neighbor) || tentativeGCost < neighbor.gCost)
                {
                    neighbor.SetGCost(tentativeGCost);
                    neighbor.SetHCost(GetDistance(neighbor, endTile));
                    neighbor.SetFCost();
                    neighbor.parent = currentTile; // Set the parent to use for pathbuilding

                    if (!openList.Contains(neighbor)) // add neighbor to open tiles if it isn't there
                    {
                        openList.Add(neighbor);
                        neighbor.SetBackgroundColor(Color.green); 
                    }
                }
            }

            yield return new WaitForSeconds(delay); // Wait for the specified delay
        }

        Debug.Log("No path found.");
    }
}