using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject menu; 
    public GameObject _DexMenu;
    public GameObject _HomeMenu;
    public GameObject _MixMenu;
    public GameObject _ScanMenus;
    public GameObject _Menu;

    public static MenuManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void OpenScanMenu()
    {
        _ScanMenus.SetActive(true);
        _DexMenu.SetActive(false);
        _MixMenu.SetActive(false);
        _Menu.SetActive(false);
    }

    public void GoBack()
    {
        _ScanMenus.SetActive(false);
        _HomeMenu.SetActive(true);
    }

    public void OpenDexMenu()
    {
        _DexMenu.SetActive(true);
        _HomeMenu.SetActive(false);
        _MixMenu.SetActive(false);
        _ScanMenus.SetActive(false);
        _Menu.SetActive(false);
    }

    public void OpenHomeMenu()
    {
        _DexMenu.SetActive(false);
        _HomeMenu.SetActive(true);
        _MixMenu.SetActive(false);
        _ScanMenus.SetActive(false);
        _Menu.SetActive(false);
    }

    public void OpenMixMenu()
    {
        _DexMenu.SetActive(false);
        _HomeMenu.SetActive(false);
        _MixMenu.SetActive(true);
        _ScanMenus.SetActive(false);
        _Menu.SetActive(false);
    }

    public void OpenHouse()
    {
        _DexMenu.SetActive(false);
        _HomeMenu.SetActive(false);
        _MixMenu.SetActive(false);
        _ScanMenus.SetActive(false);
        _Menu.SetActive(false);
    }

    public void FeedMenu()
    {
        menu.SetActive(false);
        _DexMenu.SetActive(false);
        _HomeMenu.SetActive(false);
        _MixMenu.SetActive(false);
        _ScanMenus.SetActive(false);
        _Menu.SetActive(false);
    }

    public void GoBackFeed()
    {
        menu.SetActive(true);
        _DexMenu.SetActive(false);
        _HomeMenu.SetActive(false);
        _MixMenu.SetActive(false);
        _ScanMenus.SetActive(false);
        _Menu.SetActive(false);
    }

    public void GoBackHome()
    {
        _DexMenu.SetActive(false);
        _HomeMenu.SetActive(true);
        _MixMenu.SetActive(false);
        _ScanMenus.SetActive(false);
        _Menu.SetActive(false);
    }

    public void TouchHouse()
    {
        _DexMenu.SetActive(false);
        _HomeMenu.SetActive(false);
        _MixMenu.SetActive(false);
        _ScanMenus.SetActive(false);
        _Menu.SetActive(false);
    }

    public void AddMenu()
    {
        _Menu.SetActive(true);
    }
}
