using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class instruksi : MonoBehaviour
{
    public void KembaliHome()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
