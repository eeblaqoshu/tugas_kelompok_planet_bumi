using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class detailobjek : MonoBehaviour
{
    private bool sedangLoading = false;

    public void kembaliPilihObjek()
    {
        if (sedangLoading) return;
        StartCoroutine(PindahScene("Mulai"));
    }

    public void instruksiPage()
    {
        if (sedangLoading) return;
        StartCoroutine(PindahScene("Instruksi"));
    }

    IEnumerator PindahScene(string namaScene)
    {
        sedangLoading = true;

        AsyncOperation op = SceneManager.LoadSceneAsync(namaScene);
        op.allowSceneActivation = false;

        while (op.progress < 0.9f)
            yield return null;

        yield return new WaitForSeconds(0.2f);
        op.allowSceneActivation = true;
    }
}