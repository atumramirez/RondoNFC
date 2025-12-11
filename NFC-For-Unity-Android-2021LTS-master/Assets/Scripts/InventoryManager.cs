using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [Header("Parent for Instantiated Item Prefabs")]
    
    public Transform parentA;
    public Transform parentB;
    public Transform parentD;
    public Transform parentF;

    private readonly List<ItemData> ownedItems = new();

    public static InventoryManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void AddItem(ItemData newItem)
    {
        if (ownedItems.Contains(newItem))
        {
            Debug.Log($"{newItem.itemName} already in inventory.");
            return;
        }

        ownedItems.Add(newItem);

        Debug.Log($"Added {newItem.itemName} to inventory.");
        InstantiateItemPrefab(newItem);
    }

    private void InstantiateItemPrefab(ItemData item)
    {
        //Anuncio:
        GameObject instanceAnuncio = Instantiate(item.anuncion, parentF);
        instanceAnuncio.name = $"{item.itemName}_{item.anuncion.name}";

        //Add House Button
        GameObject instance = Instantiate(item.houseButton, parentA);
        instance.name = $"{item.itemName}_{item.houseButton.name}";

        //Add DexEntry Button
        GameObject instanceDexEntry = Instantiate(item._DexEntryPrefab, parentB);
        instanceDexEntry.name = $"{item.itemName}_{item._DexEntryPrefab.name}";

        GameObject instanceModel = Instantiate(item._model, parentD);
        instanceModel.name = $"{item.itemName}_{item._model.name}";

    }
}
