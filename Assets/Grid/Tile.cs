using Unity.VisualScripting;
using UnityEngine;

public enum TileState 
{ 
    clear, water, road, building
}

public class Tile : MonoBehaviour
{
    public Tile prevTile;
    Sprite sprite;
    public int x, y;

    public TileState curState;

    public void SetUp(int x, int y) 
    {
        this.x = x;
        this.y = y;

        curState = TileState.clear;
    }

    public bool CheckClear() 
    {
        return curState == TileState.clear;
    }

    public void SetState(TileState state) 
    { 
        curState = state;
    }

    public void ChangeColour(Color colour) 
    { 
        GetComponent<SpriteRenderer>().color = colour;
    }
}
