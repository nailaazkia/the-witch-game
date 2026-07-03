using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Nama Scene Gameplay")]
    [SerializeField] private string namaSceneGameplay = "Gameplay";

    [Header("Referensi Tombol Utama")]
    [SerializeField] private Button tombolContinue;

    [Header("Referensi Panel Pop-up")]
    [SerializeField] private GameObject panelSettings;
    [SerializeField] private GameObject panelKonfirmasiNewGame;

    void Start()
    {
        // Pastikan waktu game berjalan normal (tidak freeze gara-gara pause)
        Time.timeScale = 1f;

        // Tutup semua panel di awal game
        if (panelSettings != null) panelSettings.SetActive(false);
        if (panelKonfirmasiNewGame != null) panelKonfirmasiNewGame.SetActive(false);

        // Cek apakah pemain sudah punya save data hari (hari > 1)
        // Disinkronkan dengan pemanggilan SaveHari di GameManager.cs
        int hariTersimpan = PlayerPrefs.GetInt("SaveHari", 1);

        if (tombolContinue != null)
        {
            if (hariTersimpan > 1)
            {
                // Jika sudah pernah main sampai hari 2 atau lebih, tombol Continue aktif
                tombolContinue.gameObject.SetActive(true);
            }
            else
            {
                // Jika masih hari 1 (pemain baru), sembunyikan tombol Continue
                tombolContinue.gameObject.SetActive(false);
            }
        }
    }

    // --- FUNGSI TOMBOL CONTINUE ---
    public void KlikContinue()
    {
        // Langsung muat scene gameplay, GameManager akan otomatis membaca data hari terakhir
        SceneManager.LoadScene(namaSceneGameplay);
    }

    // --- FUNGSI TOMBOL NEW GAME ---
    public void KlikNewGame()
    {
        int hariTersimpan = PlayerPrefs.GetInt("SaveHari", 1);

        if (hariTersimpan > 1)
        {
            // Jika ada data lama, munculkan pop-up konfirmasi dulu agar tidak tidak sengaja terhapus
            if (panelKonfirmasiNewGame != null) panelKonfirmasiNewGame.SetActive(true);
        }
        else
        {
            // Jika benar-benar baru pertama kali main, langsung mulai tanpa konfirmasi
            EksekusiMulaiBaru();
        }
    }

    // Fungsi yang dipanggil jika pemain menekan "YA" di panel konfirmasi
    public void KonfirmasiMulaiBaru()
    {
        EksekusiMulaiBaru();
    }

    // Fungsi yang dipanggil jika pemain menekan "BATAL" di panel konfirmasi
    public void BatalMulaiBaru()
    {
        if (panelKonfirmasiNewGame != null) panelKonfirmasiNewGame.SetActive(false);
    }

    private void EksekusiMulaiBaru()
    {
        // Reset semua data permainan sesuai dengan logika ResetDataPermainan() di GameManager.cs
        PlayerPrefs.DeleteAll(); 
        PlayerPrefs.Save();

        // Muat ulang scene bermain dari awal (Hari 1)
        SceneManager.LoadScene(namaSceneGameplay);
    }

    // --- FUNGSI TOMBOL SETTINGS ---
    public void BukaSettings()
    {
        if (panelSettings != null) panelSettings.SetActive(true);
    }

    public void TutupSettings()
    {
        if (panelSettings != null) panelSettings.SetActive(false);
    }

    // --- FUNGSI TOMBOL QUIT ---
    public void KeluarGame()
    {
        Debug.Log("Pemain keluar dari game.");
        Application.Quit();
    }
}