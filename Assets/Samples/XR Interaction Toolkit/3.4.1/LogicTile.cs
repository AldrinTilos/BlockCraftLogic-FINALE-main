
//using UnityEngine;

//public class LogicTile : MonoBehaviour
//{
//    public string gateType;

//    // Prevent moving after correct placement
//    public bool isPlaced = false;
//}
using UnityEngine;

public class LogicTile : MonoBehaviour
{
    public string gateType;

    [HideInInspector]
    public bool isPlaced = false;

    [HideInInspector]
    public Vector3 originalPosition;

    private void Start()
    {
        // Save original spawn position
        originalPosition = transform.position;
    }

    // Return tile to original place
    public void ReturnToOriginalPosition()
    {
        transform.position = originalPosition;
        transform.SetParent(null);

        isPlaced = false;
    }
}