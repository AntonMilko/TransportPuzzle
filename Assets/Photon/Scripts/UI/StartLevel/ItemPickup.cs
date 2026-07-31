using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public string itemName = "Tools";
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PickupItem();
        }
    }
    void PickupItem()
    {
        Debug.Log($"Picked up:(itemName)");
    }
}
