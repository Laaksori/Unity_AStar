using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Tile : MonoBehaviour
{

    public bool passable = true;
    
    public (int x, int y) position; // tile position in grid

    public int gCost = 100;
    public int hCost = 100;
    public int fCost = 100;

    public Color defaultColor = Color.green;

    public TextMeshProUGUI gCost_text;
    public TextMeshProUGUI hCost_text;
    public TextMeshProUGUI fCost_text;
    [SerializeField] public Image backGround;
    public Tile parent;
    private TileManager tileManager;
    public Tile((int x, int y) position)
    {
        this.position = position;
    }
    void Start()
    {
        backGround = GetComponentInChildren<Image>();
        
    }
    public void SetTileManager(TileManager tileManager)
    {
        this.tileManager = tileManager;
    }
    public void SetGCost(int cost)
    {
        this.gCost = cost;
        gCost_text.text = "G: " + gCost.ToString();
    }
    public void SetHCost(int cost)
    {
        this.hCost = cost;
        hCost_text.text = "H: " + hCost.ToString();
    }
    public void SetFCost(int cost) 
    { 
        this.fCost = cost;
        fCost_text.text = "F: " + fCost.ToString();
    }
    public void SetFCost()
    {
        this.fCost = this.gCost + this.hCost;
        fCost_text.text = fCost.ToString();
    }
    public void UpdateCostsTexts()
    {
        gCost_text.text = gCost.ToString();
        hCost_text.text = hCost.ToString();
        fCost_text.text = fCost.ToString();
    }
    public void SetBackgroundColor(Color color)
    {
        backGround.color = color;
    }
    public void OnClick()
    {
        tileManager.GetTile(this);
    }


}


