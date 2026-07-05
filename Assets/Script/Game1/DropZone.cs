using UnityEngine;
using System.Collections.Generic;

public class DropZone : MonoBehaviour
{
    public int capacity = 1;
    private List<UIDraggable> snappedItems = new List<UIDraggable>();

    [HideInInspector] public bool occupied = false;

    public bool IsOccupied()
    {
        return snappedItems.Count >= capacity;
    }

    public void AddSnappedItem(UIDraggable item)
    {
        if (!snappedItems.Contains(item))
        {
            snappedItems.Add(item);
        }
        occupied = IsOccupied();
    }

    public void RemoveSnappedItem(UIDraggable item)
    {
        if (snappedItems.Contains(item))
        {
            snappedItems.Remove(item);
        }
        occupied = IsOccupied();
    }

    // Backwards compatibility for other scenes
    public void SetOccupied(bool value)
    {
        occupied = value;
        if (value)
        {
            if (DropZoneManager.Instance != null)
                DropZoneManager.Instance.CheckAllZonesFilled();
        }
    }
}
