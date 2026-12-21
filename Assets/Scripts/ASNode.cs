using UnityEngine;

public class ASNode
{
    public Vector2Int Coord;
    public int FCost;
    public int GCost;
    public int HCost;
    public Vector2Int PrevCoord;
    public bool Blocked;

    // Constructor
    public ASNode()
    {
        Coord = new Vector2Int(-1, -1);
        FCost = -1;
        GCost = -1;
        HCost = -1;
        PrevCoord = new Vector2Int(-1, -1);
        Blocked = false;
    }

}
