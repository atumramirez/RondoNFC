using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MamaHuevo : MonoBehaviour
{
    public static MamaHuevo instance;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        DontDestroyOnLoad(this.gameObject);
    }

    public void HappyHouse()
    {
        SceneManager.LoadScene("HappyHouse");
    }

    public void LeaveHappyHouse()
    {

        SceneManager.LoadScene("HomeMenu");
    }

    public void SadHouse()
    {
        SceneManager.LoadScene("BlueHouse");
    }

    public void NostalgiaHouse()
    {
        SceneManager.LoadScene("NostalgiaHouse");
    }
    public void GreenHouse()
    {
        SceneManager.LoadScene("GreenHouse");
    }

    public void PurpleHouse()
    {
        SceneManager.LoadScene("PurpleHouse");
    }

    public void OrangeHouse()
    {
        SceneManager.LoadScene("OrangeHouse");
    }

    public void OtherGuyHouse()
    {
        SceneManager.LoadScene("OtherGuyHouse");
    }

    public void RedHouse()
    {
        SceneManager.LoadScene("RedHouse");
    }

    public void DespairHouse()
    {
        SceneManager.LoadScene("DespairHouse");
    }

    public void FreezeHouse()
    {
        SceneManager.LoadScene("Freezeness");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("HomeMenu");
    }


}
