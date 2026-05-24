

//using UnityEngine;

//public class PuzzleSlot : MonoBehaviour
//{
//    public string correctGate;
//    public string placedGate;

//    // Prevent slot from being reused
//    public bool isFilled = false;

//    public bool IsCorrect()
//    {
//        return placedGate == correctGate;
//    }
//}

using UnityEngine;

public class PuzzleSlot : MonoBehaviour
{
    public string correctGate;

    [HideInInspector]
    public string placedGate = "";

    [HideInInspector]
    public bool isFilled = false;

    [HideInInspector]
    public LogicTile currentTile;

    public bool IsCorrect()
    {
        return placedGate == correctGate;
    }

    // Place tile in slot
    public void PlaceTile(LogicTile tile)
    {
        currentTile = tile;

        placedGate = tile.gateType;
        isFilled = true;

        tile.isPlaced = true;

        tile.transform.position = transform.position;
        tile.transform.SetParent(transform);
    }

    // Remove tile from slot
    public void RemoveTile()
    {
        if (currentTile != null)
        {
            currentTile.ReturnToOriginalPosition();
        }

        currentTile = null;
        placedGate = "";
        isFilled = false;
    }
}