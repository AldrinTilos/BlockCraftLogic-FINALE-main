//using UnityEngine;

//public class TilePlacement : MonoBehaviour
//{
//    private GameObject selectedTile;

//    private void Update()
//    {
//        if (Input.GetMouseButtonDown(0))
//        {
//            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
//            RaycastHit hit;

//            if (Physics.Raycast(ray, out hit))
//            {
//                // -------------------------
//                // SELECT TILE
//                // -------------------------
//                LogicTile tile = hit.collider.GetComponent<LogicTile>();

//                if (tile != null)
//                {
//                    // Don't select already placed tiles
//                    if (!tile.isPlaced)
//                    {
//                        selectedTile = tile.gameObject;
//                        Debug.Log("Selected: " + tile.gateType);
//                    }

//                    return;
//                }

//                // -------------------------
//                // PLACE TILE
//                // -------------------------
//                PuzzleSlot slot = hit.collider.GetComponent<PuzzleSlot>();

//                if (slot != null && selectedTile != null)
//                {
//                    // Prevent replacing filled slots
//                    if (slot.isFilled)
//                    {
//                        Debug.Log("Slot already filled!");
//                        return;
//                    }

//                    LogicTile selectedLogic =
//                        selectedTile.GetComponent<LogicTile>();

//                    // Check correct placement
//                    if (selectedLogic.gateType == slot.correctGate)
//                    {
//                        // Snap tile into slot
//                        selectedTile.transform.position =
//                            slot.transform.position;

//                        // Optional:
//                        // Make tile child of slot
//                        selectedTile.transform.SetParent(slot.transform);

//                        // Save placed gate
//                        slot.placedGate = selectedLogic.gateType;

//                        // Lock slot
//                        slot.isFilled = true;

//                        // Lock tile
//                        selectedLogic.isPlaced = true;

//                        Debug.Log("Correct placement!");
//                    }
//                    else
//                    {
//                        Debug.Log("Wrong tile!");
//                    }

//                    // Clear selected tile
//                    selectedTile = null;
//                }
//            }
//        }
//    }
//}

using UnityEngine;

public class TilePlacement : MonoBehaviour
{
    private LogicTile selectedTile;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                // =========================
                // SELECT TILE
                // =========================
                LogicTile tile =
                    hit.collider.GetComponent<LogicTile>();

                if (tile != null)
                {
                    // If tile already placed,
                    // remove it from slot first
                    if (tile.isPlaced)
                    {
                        PuzzleSlot parentSlot =
                            tile.transform.parent.GetComponent<PuzzleSlot>();

                        if (parentSlot != null)
                        {
                            parentSlot.RemoveTile();
                        }
                    }

                    selectedTile = tile;

                    Debug.Log("Selected: " + tile.gateType);

                    return;
                }

                // =========================
                // PLACE TILE IN SLOT
                // =========================
                PuzzleSlot slot =
                    hit.collider.GetComponent<PuzzleSlot>();

                if (slot != null && selectedTile != null)
                {
                    // If slot already has tile,
                    // return old tile first
                    if (slot.isFilled)
                    {
                        slot.RemoveTile();
                    }

                    // Place new tile
                    slot.PlaceTile(selectedTile);

                    Debug.Log("Placed: " + selectedTile.gateType);

                    selectedTile = null;
                }
            }
        }
    }
}