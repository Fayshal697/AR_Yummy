using UnityEngine;
using UnityEngine.SceneManagement; // Wajib ada untuk urusan pindah scene

public class SceneLoader : MonoBehaviour
{
    // Fungsi untuk pindah ke scene lain berdasarkan nama
    public void PindahScene(string namaScene)
    {
        SceneManager.LoadScene(namaScene);
    }

    // Fungsi untuk keluar dari game
    public void KeluarGame()
    {
        Debug.Log("Game ditutup!"); // Muncul di console untuk memastikan tombol bekerja
        Application.Quit();
    }
}