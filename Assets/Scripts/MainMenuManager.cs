using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Nama Scene Gameplay & Opening")]
    [SerializeField] private string namaSceneGameplay = "Gameplay";
    [SerializeField] private string namaSceneOpening = "OpeningScene";

    [Header("Referensi Tombol Utama")]
    [SerializeField] private Button tombolContinue;

    [Header("Referensi Panel Pop-up")]
    [SerializeField] private GameObject panelSettings;
    [SerializeField] private GameObject panelKonfirmasiNewGame;
    
    // --- TAMBAHAN BARU ---
    [SerializeField] private GameObject panelCredit; 

    [Header("Referensi Audio")]
    [SerializeField] private Slider sliderBGM; 
    [SerializeField] private Slider sliderSFX; 

    void Start()
    {
        Time.timeScale = 1f;

        // Tutup semua panel di awal game
        if (panelSettings != null) panelSettings.SetActive(false);
        if (panelKonfirmasiNewGame != null) panelKonfirmasiNewGame.SetActive(false);
        if (panelCredit != null) panelCredit.SetActive(false);

        // Tombol Continue sekarang akan selalu aktif (jika reset/baru mulai, dia akan memuat Hari 1)
        if (tombolContinue != null)
        {
            tombolContinue.gameObject.SetActive(true);
        }

        // Memuat posisi slider sesuai dengan data volume terakhir yang tersimpan di HP/PC
        // Angka 1f artinya default volume adalah 100%
        if (sliderBGM != null) sliderBGM.value = PlayerPrefs.GetFloat("VolumeBGM", 1f);
        if (sliderSFX != null) sliderSFX.value = PlayerPrefs.GetFloat("VolumeSFX", 1f);
    }

    // --- FUNGSI AUDIO ---
    // Fungsi ini dipanggil secara otomatis setiap kali pemain menggeser slider
    public void UbahVolumeBGM(float nilai)
    {
        PlayerPrefs.SetFloat("VolumeBGM", nilai);
        PlayerPrefs.Save();
    }

    public void UbahVolumeSFX(float nilai)
    {
        PlayerPrefs.SetFloat("VolumeSFX", nilai);
        PlayerPrefs.Save();
    }

    // --- FUNGSI CREDIT ---
    public void BukaCredit()
    {
        if (panelSettings != null) panelSettings.SetActive(false); // Tutup settings sementara agar tidak menumpuk
        if (panelCredit != null) panelCredit.SetActive(true);      // Buka panel credit
    }

    public void TutupCredit()
    {
        if (panelCredit != null) panelCredit.SetActive(false);     // Tutup panel credit
        if (panelSettings != null) panelSettings.SetActive(true);  // Buka kembali panel settings
    }

    // --- FUNGSI LAMA ---
    public void KlikContinue()
    {
        SceneManager.LoadScene(namaSceneGameplay);
    }

    public void KlikNewGame()
    {
        // Selalu tampilkan panel konfirmasi setiap kali tombol Game Baru diklik
        if (panelKonfirmasiNewGame != null)
        {
            panelKonfirmasiNewGame.SetActive(true);
        }
        else
        {
            EksekusiMulaiBaru();
        }
    }

    public void KonfirmasiMulaiBaru()
    {
        EksekusiMulaiBaru();
    }

    public void BatalMulaiBaru()
    {
        if (panelKonfirmasiNewGame != null) panelKonfirmasiNewGame.SetActive(false);
    }

    private void EksekusiMulaiBaru()
    {
        // Simpan pengaturan volume suara agar tidak ikut terhapus saat reset game
        float simpanBGM = PlayerPrefs.GetFloat("VolumeBGM", 1f);
        float simpanSFX = PlayerPrefs.GetFloat("VolumeSFX", 1f);

        PlayerPrefs.DeleteAll(); 

        // Kembalikan volume & pastikan mulai dari Hari 1
        PlayerPrefs.SetFloat("VolumeBGM", simpanBGM);
        PlayerPrefs.SetFloat("VolumeSFX", simpanSFX);
        PlayerPrefs.SetInt("SaveHari", 1);
        PlayerPrefs.SetInt("SudahLihatOpening", 0); // Reset status opening agar diputar ulang saat New Game
        PlayerPrefs.Save();

        SceneManager.LoadScene(namaSceneOpening); // Muat Opening Scene terlebih dahulu
    }

    public void BukaSettings()
    {
        if (panelSettings != null) panelSettings.SetActive(true);
    }

    public void TutupSettings()
    {
        if (panelSettings != null) panelSettings.SetActive(false);
    }

    public void KeluarGame()
    {
        Debug.Log("Pemain keluar dari game.");
        Application.Quit();
    }
}