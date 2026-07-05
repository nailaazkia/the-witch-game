using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CreditAnimation : MonoBehaviour
{
    [Header("Pengaturan Layar Hitam")]
    [SerializeField] [Tooltip("Otomatis mengubah warna background panel ini menjadi hitam pekat")] 
    private bool buatLayarHitam = true;
    [SerializeField] private Image backgroundPanel;

    [Header("Referensi Teks")]
    [SerializeField] [Tooltip("Komponen teks (TMP) untuk menampilkan credit. Jika kosong, akan dicari otomatis.")] 
    private TMP_Text teksCreditTMP;
    [SerializeField] [Tooltip("Komponen teks biasa (Legacy). Jika menggunakan TMP, biarkan kosong.")] 
    private Text teksCreditLegacy;

    [Header("Daftar Paragraf Credit")]
    [TextArea(3, 8)]
    [SerializeField] private string[] daftarParagraf = new string[]
    {
        "~ TIM PENGEMBANG ~",
        "Pemrograman Utama\n\nNaila Nur Azkia\nAhmad Helmi Afandi",
        "Desain Karakter & Visual\n\nNaisilla Husnatul Azmi",
        "Desain Latar Tempat & Aset Game\n\nNaila Nur Azkia",
        "Musik Latar (BGM) & Audio\n\nAhmad Helmi Afandi",
        "Perancang Permainan (Game Design)\n\nNaila Nur Azkia",
        "~ SPESIAL TERIMA KASIH ~\n\nKeluarga dan teman-teman yang sudah support dari awal",
        "Tools\n\nUnity",
        "Terima Kasih Telah Bermain!"
    };

    [Header("Pengaturan Waktu Animasi")]
    [SerializeField] private float durasiFadeIn = 1.0f;
    [SerializeField] private float durasiTampil = 2.5f;
    [SerializeField] private float durasiFadeOut = 0.8f;
    [SerializeField] private float jedaAntarParagraf = 0.4f;
    [SerializeField] [Tooltip("Jarak geser ke atas saat teks muncul")] 
    private float jarakGeserY = 30f;

    private CanvasGroup canvasGroupTeks;
    private RectTransform rectTeks;
    private Vector2 posisiAsliTeks;
    private Coroutine rutinSequence;
    private bool lewatiParagraf = false;
    private bool sedangAnimasi = false;

    private void Awake()
    {
        // Cari referensi teks jika belum diisi di Inspector
        if (teksCreditTMP == null) teksCreditTMP = GetComponentInChildren<TMP_Text>();
        if (teksCreditLegacy == null && teksCreditTMP == null) teksCreditLegacy = GetComponentInChildren<Text>();

        // Ambil atau tambahkan CanvasGroup pada objek teks untuk efek fade in/out
        GameObject objTeks = null;
        if (teksCreditTMP != null) objTeks = teksCreditTMP.gameObject;
        else if (teksCreditLegacy != null) objTeks = teksCreditLegacy.gameObject;

        if (objTeks != null)
        {
            rectTeks = objTeks.GetComponent<RectTransform>();
            posisiAsliTeks = rectTeks.anchoredPosition;

            canvasGroupTeks = objTeks.GetComponent<CanvasGroup>();
            if (canvasGroupTeks == null) canvasGroupTeks = objTeks.AddComponent<CanvasGroup>();
        }

        // Atur background panel jadi hitam jika diaktifkan
        if (buatLayarHitam)
        {
            if (backgroundPanel == null) backgroundPanel = GetComponent<Image>();
            if (backgroundPanel != null)
            {
                backgroundPanel.color = Color.black;
            }
        }
    }

    private void OnEnable()
    {
        lewatiParagraf = false;
        if (rutinSequence != null) StopCoroutine(rutinSequence);
        rutinSequence = StartCoroutine(JalankanSequenceCredit());
    }

    private void Update()
    {
        if (!sedangAnimasi) return;

#if ENABLE_INPUT_SYSTEM
        if ((UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame) ||
            (UnityEngine.InputSystem.Touchscreen.current != null && UnityEngine.InputSystem.Touchscreen.current.primaryTouch.press.wasPressedThisFrame))
        {
            KlikCredit();
        }
#else
        if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
        {
            KlikCredit();
        }
#endif
    }

    public void KlikCredit()
    {
        if (sedangAnimasi)
        {
            lewatiParagraf = true;
        }
    }

    private void SetTeks(string konten)
    {
        if (teksCreditTMP != null) teksCreditTMP.text = konten;
        else if (teksCreditLegacy != null) teksCreditLegacy.text = konten;
    }

    private IEnumerator JalankanSequenceCredit()
    {
        sedangAnimasi = true;

        if (canvasGroupTeks != null) canvasGroupTeks.alpha = 0f;

        // Beri sedikit jeda saat layar hitam baru terbuka
        yield return new WaitForSecondsRealtime(0.5f);

        for (int i = 0; i < daftarParagraf.Length; i++)
        {
            lewatiParagraf = false;
            SetTeks(daftarParagraf[i]);

            // --- 1. FADE IN & SLIDE UP ---
            float waktu = 0f;
            while (waktu < durasiFadeIn)
            {
                if (lewatiParagraf) break;
                waktu += Time.unscaledDeltaTime;
                float progres = Mathf.Clamp01(waktu / durasiFadeIn);
                float ease = Mathf.SmoothStep(0f, 1f, progres);

                if (canvasGroupTeks != null) canvasGroupTeks.alpha = ease;
                if (rectTeks != null) rectTeks.anchoredPosition = posisiAsliTeks - new Vector2(0, (1f - ease) * jarakGeserY);

                yield return null;
            }

            if (canvasGroupTeks != null) canvasGroupTeks.alpha = 1f;
            if (rectTeks != null) rectTeks.anchoredPosition = posisiAsliTeks;

            // --- 2. TAMPIL DI LAYAR (HOLD) ---
            // Waktu tampil disesuaikan dengan panjang teks (semakin panjang semakin lama)
            float waktuHold = durasiTampil + (daftarParagraf[i].Length * 0.03f);
            waktu = 0f;
            while (waktu < waktuHold)
            {
                if (lewatiParagraf) break;
                waktu += Time.unscaledDeltaTime;
                yield return null;
            }

            // Jika ini adalah paragraf terakhir (Terima Kasih), jangan fade out, biarkan di layar
            if (i == daftarParagraf.Length - 1)
            {
                break;
            }

            // --- 3. FADE OUT ---
            waktu = 0f;
            while (waktu < durasiFadeOut)
            {
                if (lewatiParagraf) break;
                waktu += Time.unscaledDeltaTime;
                float progres = Mathf.Clamp01(waktu / durasiFadeOut);
                float ease = Mathf.SmoothStep(0f, 1f, progres);

                if (canvasGroupTeks != null) canvasGroupTeks.alpha = 1f - ease;
                if (rectTeks != null) rectTeks.anchoredPosition = posisiAsliTeks + new Vector2(0, ease * jarakGeserY);

                yield return null;
            }

            if (canvasGroupTeks != null) canvasGroupTeks.alpha = 0f;

            // --- 4. JEDA ANTAR PARAGRAF ---
            waktu = 0f;
            while (waktu < jedaAntarParagraf)
            {
                if (lewatiParagraf) break;
                waktu += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        sedangAnimasi = false;
    }
}
