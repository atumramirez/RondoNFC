using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coloures : MonoBehaviour
{
    public static Coloures colourInstance;
    public enum BaseColorType
    {
        Red,
        Blue,
        Yellow,
        Green,
        Orange,
        Purple
    }

    public ItemData nostalgia;
    public ItemData despair;
    public ItemData freeze;

    public static Coloures instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void MixColour(BaseColorType ourColour, BaseColorType otherColour)
    {
        switch (ourColour)
        {
            case BaseColorType.Yellow:
                YellowMix(otherColour);
                break;
            case BaseColorType.Blue:
                SadMix(otherColour);
                break;
            case BaseColorType.Purple:
                PurpleMix(otherColour);
                break;
            case BaseColorType.Red:
                RedMix(otherColour);
                break;
        }
    }

    public void YellowMix(BaseColorType otherColour)
    {
        switch (otherColour)
        {
            case BaseColorType.Blue:
                InventoryManager.instance.AddItem(nostalgia);
                Debug.Log("Nasceu uma puta");
                break;
        }
    }

    public void SadMix(BaseColorType otherColour)
    {
        switch (otherColour)
        {
            case BaseColorType.Yellow:
                InventoryManager.instance.AddItem(nostalgia);
                Debug.Log("Nasceu uma puta");
                break;
            case BaseColorType.Purple:
                InventoryManager.instance.AddItem(despair);
                Debug.Log("Nasceu uma puta");
                break;
        }
    }

    public void PurpleMix(BaseColorType otherColour)
    {
        switch (otherColour)
        {
            case BaseColorType.Red:
                InventoryManager.instance.AddItem(freeze);
                Debug.Log("Nasceu uma puta");
                break;
            case BaseColorType.Blue:
                InventoryManager.instance.AddItem(despair);
                Debug.Log("Nasceu uma puta");
                break;
        }
    }

    public void RedMix(BaseColorType otherColour)
    {
        switch (otherColour)
        {
            case BaseColorType.Purple:
                InventoryManager.instance.AddItem(freeze);
                Debug.Log("Nasceu uma puta");
                break;
        }
    }
}
