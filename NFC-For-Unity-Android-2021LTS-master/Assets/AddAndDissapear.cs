using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddAndDissapear : MonoBehaviour
{
    public void Vamos(ItemData louco)
    {
        MenuManager.instance.OpenHomeMenu();
        InventoryManager.instance.AddItem(louco);
        Destroy(gameObject);
    }
}
