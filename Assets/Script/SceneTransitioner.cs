using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitioner : MonoBehaviour
{
    [Header("Komponen Referensi")]
    public Animator faderAnimator; // Tarik objek Fader ke sini nanti
    public float transitionTime = 1f; // Waktu tunggu sesuai durasi animasi

    // Fungsi utama yang akan dipanggil oleh tombol UI Anda
    public void PindahHalamanMulus(string namaSceneTujuan)
    {
        StartCoroutine(ProsesPerpindahan(namaSceneTujuan));
    }

    private IEnumerator ProsesPerpindahan(string namaSceneTujuan)
    {
        // 1. Jalankan animasi memudar ke hitam
        faderAnimator.SetTrigger("StartFadeOut");

        // 2. Tunggu sampai animasi transisinya selesai berjalan
        yield return new WaitForSeconds(transitionTime);

        // 3. Muat scene baru secara resmi
        SceneManager.LoadScene(namaSceneTujuan);
    }
}