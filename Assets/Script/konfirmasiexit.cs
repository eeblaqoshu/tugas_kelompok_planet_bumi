using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class konfirmasiexit : MonoBehaviour
{
    public void Tidak()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void Ya()
    {
        Application.Quit();
        Debug.Log("Keluar dari aplikasi");
    }
}
