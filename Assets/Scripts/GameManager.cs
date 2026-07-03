using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement; 

[System.Serializable]
public struct PesananPelanggan
{
    [Header("Identitas & Visual")]
    public string namaPelanggan; 
    public Sprite gambarPelanggan; 

    [Header("Dialog & Permintaan")]
    [TextArea(3, 5)]
    public string dialogKeluhan; 
    public ResepPotion[] resepYangDiinginkan; 
}

[System.Serializable]
public struct LevelHari
{
    public string namaHari; 
    public PesananPelanggan[] daftarPelanggan; 
}

public class GameManager : MonoBehaviour
{
    [Header("Database Level Game")]
    public LevelHari[] semuaLevelHari; 
    private PesananPelanggan[] pesananHariIni; 

    [Header("Referensi Jendela & Papan")]
    public GameObject jendelaKiri; 
    public GameObject jendelaKanan;
    public GameObject papanStatus; 
    public Sprite spritePapanBuka; 
    public Sprite spritePapanTutup; 

    [Header("Referensi Ruangan")]
    public GameObject areaKasir;
    public GameObject areaDapur;
    public float kecepatanGeser = 3f; 
    private bool sedangTransisi = false; 

    [Header("Referensi UI HUD / Gameplay")]
    public GameObject grupTombol; 
    public TextMeshProUGUI textJam; 
    public TextMeshProUGUI textEmosi; 
    public TextMeshProUGUI textHari; 
    public TextMeshProUGUI textUang; 

    [Header("Referensi UI Pengaturan (Pause)")]
    public GameObject panelDropdown; 
    public RectTransform rectDropdown; 
    public GameObject layarAbuPause; 
    public float kecepatanAnimasiDropdown = 8f; 
    public float jarakSembunyiY = 600f; 
    
    private bool isDropdownBuka = false;
    private float posisiYNormalDropdown;
    private float posisiYSembunyiDropdown;
    private Coroutine coroutineDropdown;

    [Header("Sistem Dialog Keluhan")]
    public GameObject kotakDialog;        
    public TextMeshProUGUI textKeluhan;   
    public GameObject tombolBuatPotion;   

    private string[] dialogTerpisah; 
    private int indeksKalimatAktif = 0; 
    private ResepPotion[] daftarTargetPesanan; 

    [Header("Pengaturan Efek Mengetik")]
    public float kecepatanKetik = 0.05f; 
    private Coroutine coroutineKetikAktif;
    private bool sedangMengetik = false;
    private string kalimatSaatIni = "";

    [Header("Sistem Visual Pelanggan")]
    public GameObject objekGambarPelanggan; 
    public Image komponenGambarPelanggan; 
    public float tinggiMunculY = 0f;        
    public float tinggiSembunyiY = -500f;   
    public float kecepatanMunculPelanggan = 4f; 
    private RectTransform rectPelanggan;

    [Header("Pengaturan Animasi Jendela & Papan")]
    public float kecepatanBuka = 2f; 
    public float sudutTerbuka = 100f; 
    public float kecepatanFlipPapan = 1.5f; 

    [Header("Sistem Hari & Waktu")]
    public int hariSaatIni = 1;          
    public int totalHariGame = 30;      
    public float durasiHariNyata = 180f; 
    private float waktuBerjalan = 0f;
    private bool isTimerBerjalan = false;

    [Header("Sistem Pelanggan")]
    public bool isPelangganAda = false; 
    public float kesabaranMax = 100f;   
    public float kecepatanMarah = 3f;   
    private float kesabaranSaatIni;
    private int maxPelangganHariIni; 
    private int pelangganDatangHariIni = 0; 
    private bool isKesabaranBerjalan = false; 

    [Header("Sistem Keuangan")] 
    public int totalUang = 0;
    private int uangHariIni = 0; 
    public int hargaPotionDasar = 50;

    [Header("Sistem Progres Karma HUD (Witch)")]
    public GameObject panelKarmaBoard;      
    public RectTransform rectKarmaBoard;    
    public float posisiYKarmaSembunyi = 500f; 
    public float posisiYKarmaMuncul = 0f;   
    public float kecepatanAnimasiKarma = 5f; 
    public float durasiTampilKarma = 2f;    
    public float kecepatanIsiSlider = 0.5f; 

    public Slider sliderPenyihirBaik;   
    public Slider sliderPenyihirJahat;  
    public int poinBaik = 0;
    public int poinJahat = 0;
    public int batasMaxKarma = 100;

    [Header("Sistem Pop-up Hari Selesai")]
    public GameObject objPopUpHariSelesai;      
    public TextMeshProUGUI teksJudulHariSelesai; 
    public TextMeshProUGUI teksRekapUang;        
    public TextMeshProUGUI teksTombolLanjut;     
    public GameObject tombolLanjutLevel;   
    public GameObject tombolMenuAwal;      
    public Slider sliderPopUpBaik;               
    public Slider sliderPopUpJahat;     
    public GameObject ikonPopUpBaik;          
    public GameObject ikonPopUpJahat;          
    public float kecepatanAnimasiPopUp = 2.5f; 
    public float kecepatanIsiSliderPopUp = 1f;

    [Header("Status Audio")]
    private bool isBGMHidup = true;
    private bool isSFXHidup = true;
    public GameObject garisCoretBGM;
    public GameObject garisCoretSFX;

    [Header("Status Game")]
    public bool isGameActive = false;
    public float fadeSpeedPapan = 2f;
    public float fadeSpeedJendela = 1.5f;

    [Header("Sistem Penyerahan Potion")]
    public GameObject tombolBawaKeDepan; 
    public GameObject tombolKasihPotion; 
    public TempatPotion tempatPotion1; 

    [Header("Animasi Transaksi (Kasir)")]
    public GameObject objekAnimasiPotion; 
    public Image gambarAnimasiPotion;     
    public GameObject objekAnimasiKoin;   
    
    public RectTransform titikMulaiPotion; 
    public RectTransform titikPelanggan;   
    public RectTransform titikUangUI;      
    public float durasiTerbang = 0.6f;     

    void Start()
    {
        Time.timeScale = 1; 

        hariSaatIni = PlayerPrefs.GetInt("SaveHari", 1);
        totalUang = PlayerPrefs.GetInt("SaveUang", 0);
        poinBaik = PlayerPrefs.GetInt("SaveKarmaBaik", 0);
        poinJahat = PlayerPrefs.GetInt("SaveKarmaJahat", 0);

        int indexLevel = Mathf.Clamp(hariSaatIni - 1, 0, semuaLevelHari.Length - 1);
        if (semuaLevelHari.Length > 0)
        {
            pesananHariIni = semuaLevelHari[indexLevel].daftarPelanggan;
        }

        UpdateUIHari();
        UpdateUIUang();
        UpdateUIKarma(); 
        
        uangHariIni = 0; 

        if (objPopUpHariSelesai != null) objPopUpHariSelesai.SetActive(false);
        if (grupTombol != null) grupTombol.SetActive(true);

        if (rectKarmaBoard != null) rectKarmaBoard.anchoredPosition = new Vector2(rectKarmaBoard.anchoredPosition.x, posisiYKarmaSembunyi);
        if (panelKarmaBoard != null) panelKarmaBoard.SetActive(false);

        if (rectDropdown != null)
        {
            posisiYNormalDropdown = rectDropdown.anchoredPosition.y;
            posisiYSembunyiDropdown = posisiYNormalDropdown + jarakSembunyiY;
            rectDropdown.anchoredPosition = new Vector2(rectDropdown.anchoredPosition.x, posisiYSembunyiDropdown);
        }

        if (panelDropdown != null) panelDropdown.SetActive(false); 
        if (layarAbuPause != null) layarAbuPause.SetActive(false); 
        
        if (kotakDialog != null) kotakDialog.SetActive(false);
        if (tombolBuatPotion != null) tombolBuatPotion.SetActive(false);
        
        if (tombolBawaKeDepan != null) tombolBawaKeDepan.SetActive(false); 
        if (tombolKasihPotion != null) tombolKasihPotion.SetActive(false); 

        if (objekAnimasiPotion != null) objekAnimasiPotion.SetActive(false);
        if (objekAnimasiKoin != null) objekAnimasiKoin.SetActive(false);

        if (objekGambarPelanggan != null)
        {
            rectPelanggan = objekGambarPelanggan.GetComponent<RectTransform>();
            objekGambarPelanggan.SetActive(false);
            if (komponenGambarPelanggan == null)
                komponenGambarPelanggan = objekGambarPelanggan.GetComponent<Image>();
        }

        if (papanStatus != null)
        {
            papanStatus.SetActive(true); 
            papanStatus.GetComponent<Image>().sprite = spritePapanBuka;
            papanStatus.GetComponent<RectTransform>().localEulerAngles = Vector3.zero;
            papanStatus.GetComponent<RectTransform>().localScale = Vector3.one;
            SetAlphaAwal(papanStatus);
        }
        
        if (jendelaKiri != null) SetAlphaAwal(jendelaKiri);
        if (jendelaKanan != null) SetAlphaAwal(jendelaKanan);

        if (garisCoretBGM != null) garisCoretBGM.SetActive(!isBGMHidup);
        if (garisCoretSFX != null) garisCoretSFX.SetActive(!isSFXHidup);
    }

    void SetAlphaAwal(GameObject obj)
    {
        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        if (cg == null) cg = obj.AddComponent<CanvasGroup>();
        cg.alpha = 1f;
        cg.interactable = true;
        cg.blocksRaycasts = true;
    }

    void Update()
    {
        if (isTimerBerjalan)
        {
            waktuBerjalan += Time.deltaTime; 

            float persentaseHari = waktuBerjalan / durasiHariNyata;
            float waktuGame = Mathf.Lerp(9f, 21f, persentaseHari);
            
            int jam = Mathf.FloorToInt(waktuGame);
            int menit = Mathf.FloorToInt((waktuGame - jam) * 60f);

            if (textJam != null) textJam.text = string.Format("{0:00}:{1:00}", jam, menit);

            if (waktuBerjalan >= durasiHariNyata)
            {
                isTimerBerjalan = false; 
                textJam.text = "21:00"; 
                TutupToko(); 
            }
        }

        if (isPelangganAda && isKesabaranBerjalan)
        {
            kesabaranSaatIni -= kecepatanMarah * Time.deltaTime;

            if (textEmosi != null)
            {
                textEmosi.text = Mathf.CeilToInt(kesabaranSaatIni).ToString() + "%";
                textEmosi.color = (kesabaranSaatIni <= 30f) ? Color.red : Color.green;
            }

            if (kesabaranSaatIni <= 0)
            {
                kesabaranSaatIni = 0;
                PelangganPergi(false, false); 
            }
        }
    }

    public void BukaToko()
    {
        if (isGameActive) return; 
        isGameActive = true;
        
        if (pesananHariIni != null) maxPelangganHariIni = pesananHariIni.Length; 
        else maxPelangganHariIni = 0;
        
        pelangganDatangHariIni = 0; 
        if (papanStatus != null) StartCoroutine(AnimasiFlipPapanAyun());
        StartCoroutine(AnimasiBukaJendela());
    }

    IEnumerator AnimasiFlipPapanAyun()
    {
        Image imgPapan = papanStatus.GetComponent<Image>();
        RectTransform rectPapan = papanStatus.GetComponent<RectTransform>();
        rectPapan.localEulerAngles = Vector3.zero;
        float progres = 0f;
        bool spriteSudahDitukar = false;

        while (progres < 1f)
        {
            progres += Time.unscaledDeltaTime * kecepatanFlipPapan;
            float kurva = Mathf.SmoothStep(0f, 1f, progres); 
            float rotasiY = Mathf.Lerp(0f, 180f, kurva);
            rectPapan.localEulerAngles = new Vector3(0f, rotasiY, 0f);

            if (progres >= 0.5f && !spriteSudahDitukar)
            {
                imgPapan.sprite = spritePapanTutup;
                spriteSudahDitukar = true;
            }
            yield return null;
        }
        rectPapan.localEulerAngles = new Vector3(0f, 180f, 0f);
        yield return StartCoroutine(FadeOutObject(papanStatus, fadeSpeedPapan, true));
    }

    IEnumerator AnimasiBukaJendela()
    {
        float progres = 0f;
        Quaternion rotasiAwalKiri = jendelaKiri.transform.localRotation;
        Quaternion rotasiAwalKanan = jendelaKanan.transform.localRotation;
        Quaternion targetKiri = Quaternion.Euler(0, -sudutTerbuka, 0); 
        Quaternion targetKanan = Quaternion.Euler(0, sudutTerbuka, 0);

        while (progres < 1f)
        {
            progres += Time.unscaledDeltaTime * kecepatanBuka;
            jendelaKiri.transform.localRotation = Quaternion.Slerp(rotasiAwalKiri, targetKiri, progres);
            jendelaKanan.transform.localRotation = Quaternion.Slerp(rotasiAwalKanan, targetKanan, progres);
            yield return null; 
        }

        StartCoroutine(FadeOutObject(jendelaKiri, fadeSpeedJendela, true));
        yield return StartCoroutine(FadeOutObject(jendelaKanan, fadeSpeedJendela, true));
        
        isTimerBerjalan = true;
        Invoke("PanggilPelanggan", 2f); 
    }

    IEnumerator FadeOutObject(GameObject obj, float fadeSpeed, bool deactivateObject)
    {
        if (obj == null) yield break;
        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        if (cg == null) cg = obj.AddComponent<CanvasGroup>();
        cg.alpha = 1f; 
        cg.interactable = false; 
        cg.blocksRaycasts = false; 

        while (cg.alpha > 0f)
        {
            cg.alpha -= Time.unscaledDeltaTime * fadeSpeed;
            yield return null;
        }

        cg.alpha = 0f; 
        if (deactivateObject) obj.SetActive(false); 
    }

    public void PanggilPelanggan()
    {
        if (!isPelangganAda && isTimerBerjalan)
        {
            if (pelangganDatangHariIni < maxPelangganHariIni)
            {
                isPelangganAda = true;
                kesabaranSaatIni = kesabaranMax; 
                isKesabaranBerjalan = false; 

                if (komponenGambarPelanggan != null)
                {
                    komponenGambarPelanggan.sprite = pesananHariIni[pelangganDatangHariIni].gambarPelanggan;
                }

                if (textEmosi != null) 
                {
                    textEmosi.gameObject.SetActive(true); 
                    textEmosi.text = "100%";
                    textEmosi.color = Color.green;
                }

                if (objekGambarPelanggan != null)
                {
                    objekGambarPelanggan.SetActive(true);
                    StartCoroutine(AnimasiPelangganSlide(true));
                }

                if (kotakDialog != null) kotakDialog.SetActive(true);
                if (tombolBuatPotion != null) tombolBuatPotion.SetActive(false); 
                if (tombolBawaKeDepan != null) tombolBawaKeDepan.SetActive(false);
                if (tombolKasihPotion != null) tombolKasihPotion.SetActive(false); 

                MulaiDialogKeluhan();
                pelangganDatangHariIni++; 
            }
            else
            {
                waktuBerjalan = durasiHariNyata; 
            }
        }
    }

    public void PelangganPergi(bool isPuas, bool pesananBenar)
    {
        isPelangganAda = false;
        isKesabaranBerjalan = false; 

        if (textEmosi != null) textEmosi.gameObject.SetActive(false); 
        if (kotakDialog != null) kotakDialog.SetActive(false);
        if (tombolBuatPotion != null) tombolBuatPotion.SetActive(false);
        if (tombolBawaKeDepan != null) tombolBawaKeDepan.SetActive(false);
        if (tombolKasihPotion != null) tombolKasihPotion.SetActive(false);

        if (objekGambarPelanggan != null && objekGambarPelanggan.activeSelf)
        {
            StartCoroutine(AnimasiPelangganSlide(false));
        }

        if (isPuas)
        {
            if (pesananBenar && daftarTargetPesanan != null)
            {
                int bonusBanyakPesanan = (daftarTargetPesanan.Length - 1) * 20;
                int tip = Mathf.FloorToInt(kesabaranSaatIni / 10f) + bonusBanyakPesanan; 
                int pendapatan = (hargaPotionDasar * daftarTargetPesanan.Length) + tip;
                totalUang += pendapatan;
                uangHariIni += pendapatan; 
            }
            UpdateUIUang();
        }
        
        Invoke("PanggilPelanggan", 2f); 
    }

    void TutupToko()
    {
        isPelangganAda = false; 
        isKesabaranBerjalan = false;
        if (textEmosi != null) textEmosi.gameObject.SetActive(false);
        if (kotakDialog != null) kotakDialog.SetActive(false);
        if (tombolBuatPotion != null) tombolBuatPotion.SetActive(false);
        if (tombolBawaKeDepan != null) tombolBawaKeDepan.SetActive(false);
        if (tombolKasihPotion != null) tombolKasihPotion.SetActive(false);
        if (objekGambarPelanggan != null) objekGambarPelanggan.SetActive(false);
        if (grupTombol != null) grupTombol.SetActive(false);

        StartCoroutine(TampilkanPopUpHariSelesai());
    }

    IEnumerator TampilkanPopUpHariSelesai()
    {
        yield return new WaitForSeconds(1.5f);

        if (objPopUpHariSelesai != null)
        {
            if (teksJudulHariSelesai != null) teksJudulHariSelesai.text = "HARI " + hariSaatIni + " SELESAI";
            if (teksRekapUang != null) teksRekapUang.text = "Pendapatan Hari Ini: <color=yellow>" + uangHariIni + " Koin</color>";
            if (teksTombolLanjut != null) teksTombolLanjut.text = "LANJUT KE HARI " + (hariSaatIni + 1);

            if (sliderPopUpBaik != null) sliderPopUpBaik.value = 0f;
            if (sliderPopUpJahat != null) sliderPopUpJahat.value = 0f;

            Transform papanRecap = objPopUpHariSelesai.transform.Find("PapanRecap"); 
            if (papanRecap != null) papanRecap.localScale = Vector3.zero;

            if (teksJudulHariSelesai != null) teksJudulHariSelesai.transform.localScale = Vector3.zero;
            if (teksRekapUang != null) teksRekapUang.transform.localScale = Vector3.zero;
            
            if (ikonPopUpBaik != null) ikonPopUpBaik.transform.localScale = Vector3.zero;
            if (sliderPopUpBaik != null) sliderPopUpBaik.transform.localScale = Vector3.zero;
            if (ikonPopUpJahat != null) ikonPopUpJahat.transform.localScale = Vector3.zero;
            if (sliderPopUpJahat != null) sliderPopUpJahat.transform.localScale = Vector3.zero;
            
            if (tombolLanjutLevel != null) tombolLanjutLevel.transform.localScale = Vector3.zero;
            if (tombolMenuAwal != null) tombolMenuAwal.transform.localScale = Vector3.zero;

            objPopUpHariSelesai.SetActive(true);

            if (papanRecap != null) yield return StartCoroutine(AnimasiScalePopUp(papanRecap));
            yield return new WaitForSeconds(0.2f); 
            
            if (teksJudulHariSelesai != null) yield return StartCoroutine(AnimasiScalePopUp(teksJudulHariSelesai.transform));
            yield return new WaitForSeconds(0.15f);
            
            if (teksRekapUang != null) yield return StartCoroutine(AnimasiScalePopUp(teksRekapUang.transform));
            yield return new WaitForSeconds(0.15f);
            
            if (ikonPopUpBaik != null) StartCoroutine(AnimasiScalePopUp(ikonPopUpBaik.transform));
            if (sliderPopUpBaik != null) StartCoroutine(AnimasiScalePopUp(sliderPopUpBaik.transform));
            
            if (ikonPopUpJahat != null) StartCoroutine(AnimasiScalePopUp(ikonPopUpJahat.transform));
            if (sliderPopUpJahat != null) yield return StartCoroutine(AnimasiScalePopUp(sliderPopUpJahat.transform));
            
            yield return StartCoroutine(AnimasiIsiSliderPopUp());
            yield return new WaitForSeconds(0.2f);
            
            if (tombolLanjutLevel != null) StartCoroutine(AnimasiScalePopUp(tombolLanjutLevel.transform));
            if (tombolMenuAwal != null) yield return StartCoroutine(AnimasiScalePopUp(tombolMenuAwal.transform));
        }
    }

    IEnumerator AnimasiScalePopUp(Transform objekTransform)
    {
        float waktu = 0f;
        while (waktu < 1f)
        {
            waktu += Time.unscaledDeltaTime * kecepatanAnimasiPopUp;
            float t = Mathf.Clamp01(waktu);
            float c1 = 1.70158f;
            float c3 = c1 + 1f;
            float kurva = 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
            objekTransform.localScale = Vector3.LerpUnclamped(Vector3.zero, Vector3.one, kurva);
            yield return null;
        }
        objekTransform.localScale = Vector3.one;
    }

    IEnumerator AnimasiIsiSliderPopUp()
    {
        float targetBaik = (float)poinBaik / batasMaxKarma;
        float targetJahat = (float)poinJahat / batasMaxKarma;
        
        bool isBaikSelesai = sliderPopUpBaik == null;
        bool isJahatSelesai = sliderPopUpJahat == null;

        while (!isBaikSelesai || !isJahatSelesai)
        {
            if (sliderPopUpBaik != null)
            {
                sliderPopUpBaik.value = Mathf.MoveTowards(sliderPopUpBaik.value, targetBaik, Time.unscaledDeltaTime * kecepatanIsiSliderPopUp);
                if (sliderPopUpBaik.value == targetBaik) isBaikSelesai = true;
            }
            if (sliderPopUpJahat != null)
            {
                sliderPopUpJahat.value = Mathf.MoveTowards(sliderPopUpJahat.value, targetJahat, Time.unscaledDeltaTime * kecepatanIsiSliderPopUp);
                if (sliderPopUpJahat.value == targetJahat) isJahatSelesai = true;
            }
            yield return null;
        }
    }

    void UpdateUIHari() { if (textHari != null) textHari.text = "Hari: " + hariSaatIni; }
    void UpdateUIUang() { if (textUang != null) textUang.text = "Koin: " + totalUang; }
    
    void UpdateUIKarma()
    {
        if (sliderPenyihirBaik != null) sliderPenyihirBaik.value = (float)poinBaik / batasMaxKarma;
        if (sliderPenyihirJahat != null) sliderPenyihirJahat.value = (float)poinJahat / batasMaxKarma;
    }

    void MulaiDialogKeluhan()
    {
        int indeksPesanan = Mathf.Clamp(pelangganDatangHariIni, 0, pesananHariIni.Length - 1);
        if (pesananHariIni.Length > 0)
        {
            dialogTerpisah = pesananHariIni[indeksPesanan].dialogKeluhan.Split('|');
            daftarTargetPesanan = pesananHariIni[indeksPesanan].resepYangDiinginkan;
            
            indeksKalimatAktif = 0; 
            TampilkanKalimatBerikutnya();
        }
    }

    public void TampilkanKalimatBerikutnya()
    {
        if (Time.timeScale == 0f) return; 
        if (dialogTerpisah == null || dialogTerpisah.Length == 0) return;

        if (sedangMengetik)
        {
            StopCoroutine(coroutineKetikAktif);
            sedangMengetik = false;
            if (textKeluhan != null) textKeluhan.text = kalimatSaatIni;
            return;
        }

        if (indeksKalimatAktif < dialogTerpisah.Length)
        {
            kalimatSaatIni = dialogTerpisah[indeksKalimatAktif].Trim();
            coroutineKetikAktif = StartCoroutine(EfekKetikTeks(kalimatSaatIni));
            indeksKalimatAktif++; 
        }
        else
        {
            if (kotakDialog != null) kotakDialog.SetActive(false);
            if (tombolBuatPotion != null) tombolBuatPotion.SetActive(true);
            
            if (tempatPotion1 != null && daftarTargetPesanan != null) 
            {
                tempatPotion1.SetupBotolAwal(daftarTargetPesanan.Length);
            }
        }
    }

    IEnumerator EfekKetikTeks(string kalimat)
    {
        sedangMengetik = true;
        if (textKeluhan != null) textKeluhan.text = ""; 

        foreach (char huruf in kalimat.ToCharArray())
        {
            if (textKeluhan != null) textKeluhan.text += huruf; 
            yield return new WaitForSeconds(kecepatanKetik); 
        }
        sedangMengetik = false;
    }

    IEnumerator AnimasiPelangganSlide(bool masuk)
    {
        float progres = 0f;
        float posisiYAwal = masuk ? tinggiSembunyiY : tinggiMunculY;
        float posisiYTarget = masuk ? tinggiMunculY : tinggiSembunyiY;
        Vector2 posisiAnchored = rectPelanggan.anchoredPosition;

        while (progres < 1f)
        {
            progres += Time.deltaTime * kecepatanMunculPelanggan;
            float kurva = Mathf.SmoothStep(0f, 1f, progres); 
            rectPelanggan.anchoredPosition = new Vector2(posisiAnchored.x, Mathf.Lerp(posisiYAwal, posisiYTarget, kurva));
            yield return null;
        }
        if (!masuk) objekGambarPelanggan.SetActive(false);
    }

    public void TekanTombolPengaturan()
    {
        isDropdownBuka = !isDropdownBuka; 
        if (isDropdownBuka)
        {
            Time.timeScale = 0; 
            if (layarAbuPause != null) layarAbuPause.SetActive(true);
            if (panelDropdown != null) 
            {
                panelDropdown.SetActive(true);
                if (coroutineDropdown != null) StopCoroutine(coroutineDropdown);
                coroutineDropdown = StartCoroutine(AnimasiJatuhDropdown(true));
            }
        }
        else
        {
            Time.timeScale = 1; 
            if (layarAbuPause != null) layarAbuPause.SetActive(false);
            if (panelDropdown != null)
            {
                if (coroutineDropdown != null) StopCoroutine(coroutineDropdown);
                coroutineDropdown = StartCoroutine(AnimasiJatuhDropdown(false));
            }
        }
    }

    IEnumerator AnimasiJatuhDropdown(bool buka)
    {
        if (rectDropdown == null) yield break;
        float targetY = buka ? posisiYNormalDropdown : posisiYSembunyiDropdown;
        Vector2 posSekarang = rectDropdown.anchoredPosition;
        float progres = 0f;
        while (progres < 1f)
        {
            progres += Time.unscaledDeltaTime * kecepatanAnimasiDropdown; 
            float kurva = Mathf.SmoothStep(0f, 1f, progres); 
            rectDropdown.anchoredPosition = new Vector2(posSekarang.x, Mathf.Lerp(posSekarang.y, targetY, kurva));
            yield return null;
        }
        rectDropdown.anchoredPosition = new Vector2(posSekarang.x, targetY);
        if (!buka) panelDropdown.SetActive(false);
    }

    public void RestartHariIni()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LanjutHariBerikutnya()
    {
        hariSaatIni++;
        PlayerPrefs.SetInt("SaveHari", hariSaatIni);
        PlayerPrefs.SetInt("SaveUang", totalUang);
        PlayerPrefs.SetInt("SaveKarmaBaik", poinBaik);
        PlayerPrefs.SetInt("SaveKarmaJahat", poinJahat);
        PlayerPrefs.Save(); 
        RestartHariIni(); 
    }

    public void ResetDataPermainan()
    {
        PlayerPrefs.DeleteAll();
        hariSaatIni = 1;
        totalUang = 0;
        poinBaik = 0;
        poinJahat = 0;
    }

    public void KembaliKeMenuAwal()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu"); 
    }

    public void ToggleBGM() 
    { 
        isBGMHidup = !isBGMHidup; 
        if (garisCoretBGM != null) garisCoretBGM.SetActive(!isBGMHidup);
    }
    
    public void ToggleSFX() 
    { 
        isSFXHidup = !isSFXHidup; 
        if (garisCoretSFX != null) garisCoretSFX.SetActive(!isSFXHidup);
    }

    public void PindahKeDapur()
    {
        if (isPelangganAda) isKesabaranBerjalan = true;
        if (tombolBuatPotion != null) tombolBuatPotion.SetActive(false);
        if (!sedangTransisi) StartCoroutine(AnimasiGeserRuangan(true));
    }

    public void KembaliKeKasir()
    {
        if (!sedangTransisi) StartCoroutine(AnimasiGeserRuangan(false));
    }

    IEnumerator AnimasiGeserRuangan(bool keDapur)
    {
        sedangTransisi = true;
        RectTransform rectKasir = areaKasir.GetComponent<RectTransform>();
        RectTransform rectDapur = areaDapur.GetComponent<RectTransform>();

        areaKasir.SetActive(true);
        areaDapur.SetActive(true);

        float lebarLayar = rectKasir.rect.width; 
        float targetXKasir = keDapur ? -lebarLayar : 0;
        float targetXDapur = keDapur ? 0 : lebarLayar;

        Vector2 awalKasir = rectKasir.anchoredPosition;
        Vector2 awalDapur = rectDapur.anchoredPosition;

        if (keDapur && awalDapur.x == 0)
        {
            awalDapur = new Vector2(lebarLayar, awalDapur.y);
            rectDapur.anchoredPosition = awalDapur;
        }

        float progres = 0f;
        while (progres < 1f)
        {
            progres += Time.deltaTime * kecepatanGeser;
            float kurva = Mathf.SmoothStep(0f, 1f, progres);
            rectKasir.anchoredPosition = new Vector2(Mathf.Lerp(awalKasir.x, targetXKasir, kurva), awalKasir.y);
            rectDapur.anchoredPosition = new Vector2(Mathf.Lerp(awalDapur.x, targetXDapur, kurva), awalDapur.y);
            yield return null; 
        }

        if (keDapur) areaKasir.SetActive(false);
        else areaDapur.SetActive(false);
        sedangTransisi = false;
    }

    public void PotionSelesaiDibuat()
    {
        if (tombolBawaKeDepan != null) tombolBawaKeDepan.SetActive(true);
    }

    public void BawaPotionKeKasir()
    {
        if (tombolBawaKeDepan != null) tombolBawaKeDepan.SetActive(false); 
        KembaliKeKasir(); 
        if (tombolKasihPotion != null) tombolKasihPotion.SetActive(true);
    }

    public void BerikanPotionKePelanggan()
    {
        if (!isPelangganAda) return;

        if (tempatPotion1 != null && tempatPotion1.daftarResepSelesai.Count > 0)
        {
            if (tombolKasihPotion != null) tombolKasihPotion.SetActive(false);
            
            // ⭐ Mulai lempar semua potion yang dibawa ke pelanggan
            StartCoroutine(ProsesAnimasiTransaksiBanyak());
        }
        else
        {
            Debug.LogWarning("[GameManager] Gagal! Meja dapur kosong.");
        }
    }

    IEnumerator AnimasiTurunNaikKarma(bool turun)
    {
        if (rectKarmaBoard == null) yield break;

        if (turun && panelKarmaBoard != null) panelKarmaBoard.SetActive(true);
        float targetY = turun ? posisiYKarmaMuncul : posisiYKarmaSembunyi;
        Vector2 posSekarang = rectKarmaBoard.anchoredPosition;
        float progres = 0f;
        
        while (progres < 1f)
        {
            progres += Time.deltaTime * kecepatanAnimasiKarma; 
            float kurva = Mathf.SmoothStep(0f, 1f, progres); 
            rectKarmaBoard.anchoredPosition = new Vector2(posSekarang.x, Mathf.Lerp(posSekarang.y, targetY, kurva));
            yield return null;
        }
        rectKarmaBoard.anchoredPosition = new Vector2(posSekarang.x, targetY);
        if (!turun && panelKarmaBoard != null) panelKarmaBoard.SetActive(false);
    }

    IEnumerator AnimasiSliderKarma()
    {
        float targetBaik = (float)poinBaik / batasMaxKarma;
        float targetJahat = (float)poinJahat / batasMaxKarma;
        while (sliderPenyihirBaik.value != targetBaik || sliderPenyihirJahat.value != targetJahat)
        {
            sliderPenyihirBaik.value = Mathf.MoveTowards(sliderPenyihirBaik.value, targetBaik, Time.deltaTime * kecepatanIsiSlider);
            sliderPenyihirJahat.value = Mathf.MoveTowards(sliderPenyihirJahat.value, targetJahat, Time.deltaTime * kecepatanIsiSlider);
            yield return null;
        }
    }

    IEnumerator ProsesAnimasiTransaksiBanyak()
    {
        // Kunci list botol yang ada di meja
        List<ResepPotion> ramuanPemain = new List<ResepPotion>(tempatPotion1.daftarResepSelesai);
        bool apakahAdaYangSalah = false;

        // 1. Animasi terbang SATU-PERSATU untuk semua botol
        for (int i = 0; i < ramuanPemain.Count; i++)
        {
            ResepPotion ramuanDiberikan = ramuanPemain[i];

            if (objekAnimasiPotion != null && gambarAnimasiPotion != null && titikMulaiPotion != null && titikPelanggan != null)
            {
                gambarAnimasiPotion.sprite = ramuanDiberikan.gambarHasilPotionKasir; 
                objekAnimasiPotion.SetActive(true);
                
                RectTransform rectPotion = objekAnimasiPotion.GetComponent<RectTransform>();
                float waktu = 0f;
                while (waktu < durasiTerbang)
                {
                    waktu += Time.deltaTime;
                    float progres = waktu / durasiTerbang;
                    float kurva = progres * progres * (3f - 2f * progres); 
                    rectPotion.position = Vector3.Lerp(titikMulaiPotion.position, titikPelanggan.position, kurva);
                    yield return null;
                }
                objekAnimasiPotion.SetActive(false); 
            }

            // Cek benar/salah
            bool benar = false;
            if (daftarTargetPesanan != null && i < daftarTargetPesanan.Length && ramuanDiberikan == daftarTargetPesanan[i]) 
            {
                benar = true;
            }

            if (benar) poinBaik = Mathf.Clamp(poinBaik + 15, 0, batasMaxKarma);
            else 
            {
                poinJahat = Mathf.Clamp(poinJahat + 15, 0, batasMaxKarma);
                apakahAdaYangSalah = true; 
            }

            yield return new WaitForSeconds(0.2f); // Jeda sebelum ngelempar botol kedua
        }

        // 2. Munculkan Karma Board
        yield return StartCoroutine(AnimasiTurunNaikKarma(true));
        yield return StartCoroutine(AnimasiSliderKarma());
        yield return new WaitForSeconds(durasiTampilKarma);
        yield return StartCoroutine(AnimasiTurunNaikKarma(false));

        // 3. Bersihkan meja dapur (karena sudah dibawa ke pelanggan semua)
        tempatPotion1.KosongkanSemuaBotol();

        // 4. Koin & Pelanggan Pergi
        if (!apakahAdaYangSalah && daftarTargetPesanan != null && ramuanPemain.Count == daftarTargetPesanan.Length)
        {
            if (objekAnimasiKoin != null && titikPelanggan != null && titikUangUI != null)
            {
                objekAnimasiKoin.SetActive(true);
                RectTransform rectKoin = objekAnimasiKoin.GetComponent<RectTransform>();
                float waktu = 0f;
                while (waktu < durasiTerbang)
                {
                    waktu += Time.deltaTime;
                    float progres = waktu / durasiTerbang;
                    float kurva = progres * progres * (3f - 2f * progres); 
                    rectKoin.position = Vector3.Lerp(titikPelanggan.position, titikUangUI.position, kurva);
                    yield return null;
                }
                objekAnimasiKoin.SetActive(false); 
            }
            PelangganPergi(true, true); 
        }
        else
        {
            // Berarti salah ngasih potion, atau ngasihnya kurang dari yang diminta
            PelangganPergi(true, false); 
        }
    }
}