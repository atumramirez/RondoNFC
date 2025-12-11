using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public GameObject anuncion;
    public GameObject houseButton;
    public GameObject _housePrefab;
    public GameObject _DexEntryPrefab;
    public GameObject _model;
}

