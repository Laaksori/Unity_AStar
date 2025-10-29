using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.UI;

public class TileManager : MonoBehaviour
{
    [SerializeField] private Sprite tile1;
    [SerializeField] private Sprite tile2;
    [SerializeField] private Sprite tile3;
    [SerializeField] private Sprite tile4;
    [SerializeField] private GameObject tilePrefab;
    [SerializeField] private AStar_v2 aStar_v2;

    [SerializeField] private int columns = 5;
    [SerializeField] private int rows = 5;
    public float paddingX;
    public float paddingY;


    [SerializeField] private SimulationState currentState = SimulationState.Default;

    public Tile startTile;
    public Tile endTile;

    public Color startTileColor = Color.cyan;
    public Color endTileColor = Color.red;
    public Color unpassableColor = Color.black;
    public Color defaultColor = Color.green;

    public Button setStartTileButton;
    public Button setEndTileButton;
    public Button setUnpassablesButton;
    public Button simulateButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateTiles();
    }

    // Update is called once per frame
    void Update()
    {
        switch (currentState)
        {
            case SimulationState.SetStartTile:
                break;

            case SimulationState.SetEndTile:
                break;

            case SimulationState.SetUnpassables:
                break;

            case SimulationState.Default:
                break;

        }
    }
    private void GenerateTiles() // Create the grid of tiles
    {
        Vector3 pos = new Vector3(paddingX, 0, 0);

        for (int x = 0; x < rows; x++)
        {
            pos.x = 0;
            for (int y = 0; y < columns; y++)
            {
                // Instantiate and position the tile
                GameObject tileObject = Instantiate(tilePrefab, pos, Quaternion.identity);
                Tile tile = tileObject.GetComponent<Tile>();
                tileObject.name += " " + x.ToString() + "," + y.ToString();
                pos.x += 1 + paddingX;
                // Add to dictionary

                tile.position.x = x;
                tile.position.y = y;
                tile.SetTileManager(this);
                tile.SetBackgroundColor(defaultColor);
                aStar_v2.tiles.Add((x, y), tile);
            }
            pos.y += 1 + paddingY;
        }
    }
    
    private (int x, int y) GetGridSize()
    {
        int maxX = 0;
        int maxY = 0;

        foreach (var key in aStar_v2.tiles.Keys)
        {
            if (key.Item1 > maxX) maxX = key.Item1; 
            if (key.Item2 > maxY) maxY = key.Item2; 
        }

        return (maxX + 1, maxY + 1); 
    }
    public void GetTile(Tile tile)
    {
        switch (currentState)
        {
            case SimulationState.SetStartTile:
                if(aStar_v2.startTile != null && aStar_v2.startTile != tile)
                {
                    aStar_v2.startTile.SetBackgroundColor(defaultColor);
                }
                if(aStar_v2.endTile != null && tile == aStar_v2.endTile)
                {
                    aStar_v2.endTile = null;
                    aStar_v2.startTile = tile;
                    tile.SetBackgroundColor(startTileColor);
                    currentState = SimulationState.Default;
                    break;
                }
                else
                {
                    aStar_v2.startTile = tile;
                    tile.SetBackgroundColor(startTileColor);
                    currentState = SimulationState.Default;
                    break;
                }
               
            case SimulationState.SetEndTile:
                if (aStar_v2.endTile != null && aStar_v2.endTile != tile)
                {
                    aStar_v2.endTile.SetBackgroundColor(defaultColor);
                }
                if(aStar_v2.startTile != null && tile == aStar_v2.startTile)
                {
                    aStar_v2.startTile = null;
                    aStar_v2.endTile = tile;
                    tile.SetBackgroundColor(startTileColor);
                    currentState = SimulationState.Default;
                    break;
                }
                else
                {
                    aStar_v2.endTile = tile;
                    currentState = SimulationState.Default;
                    tile.SetBackgroundColor(endTileColor);
                    break;
                }
            case SimulationState.SetUnpassables:
                if(tile == aStar_v2.startTile || tile == aStar_v2.endTile)
                {
                    Debug.Log("Can't assign start or end tile to unpassable");
                    break;
                }
                if(!tile.passable)
                {
                    tile.SetBackgroundColor(defaultColor);
                    tile.passable = true;
                }
                else
                {
                    tile.passable = false;
                    tile.SetBackgroundColor(unpassableColor);
                }
               
                break;

            case SimulationState.Default:
                break;

        }
    }

    public void SetStartTile()
    {
        currentState = SimulationState.SetStartTile;
    }
    public void SetEndTile()
    {
        currentState = SimulationState.SetEndTile;
    }
    public void SetUnpassables()
    {
        if (currentState != SimulationState.SetUnpassables)
        {
            currentState = SimulationState.SetUnpassables;
            setUnpassablesButton.image.color = Color.red;
        }
        else
        {
            currentState = SimulationState.Default;
            setUnpassablesButton.image.color = Color.white;
        }
    }
    public void Simulate()
    {
        currentState = SimulationState.Simulating;
        aStar_v2.FindPath();
    }
}



public enum SimulationState
{
    Default, SetStartTile, SetEndTile, SetUnpassables, Simulating
}