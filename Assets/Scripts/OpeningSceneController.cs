using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class OpeningSceneController : MonoBehaviour
{
    [Header("Pengaturan Scene Tujuan")]
    [SerializeField] private string namaSceneGameplay = "Gameplay";

    [Header("Referensi UI Teks & Tombol")]
    [SerializeField] private TMP_Text teksNarasi;
    [SerializeField] private Button tombolSkip;
    [SerializeField] private GameObject petunjukKlikLanjut;

    [Header("Referensi Visual & Efek (Warp & Sunrise)")]
    [SerializeField] [Tooltip("Komponen Image latar belakang utama di Canvas")] 
    private Image panelBackground;
    [SerializeField] [Tooltip("Gambar latar Adegan 1 & 2 (Meja / Buku di Dunia Nyata)")] 
    private Sprite spriteBackgroundAdegan1;
    [SerializeField] [Tooltip("Gambar latar Adegan 3 (Terbangun di Toko Penyihir / Dunia Novel)")] 
    private Sprite spriteBackgroundAdegan3;
    [SerializeField] [Tooltip("Gambar latar Adegan 4 (Toko Saat Pagi Hari - Opsional jika beda gambar dengan Adegan 3)")] 
    private Sprite spriteBackgroundAdegan4;
    [SerializeField] [Tooltip("Panel gelap untuk menutupi background agar terlihat redup (Alpha 0.85)")] 
    private Image panelOverlayGelap;
    [SerializeField] [Tooltip("Panel putih untuk kilatan cahaya saat efek terhisap ke novel")] 
    private Image panelKilatanPutih;
    [SerializeField] [Tooltip("Objek portal/buku yang akan berputar dan membesar saat efek terhisap")] 
    private RectTransform portalBukuTransform;

    [Header("Referensi Ikon Karma (Adegan 3)")]
    [SerializeField] private GameObject ikonKarmaBaik;
    [SerializeField] private GameObject ikonKarmaJahat;

    [Header("Referensi Audio (Opsional)")]
    [SerializeField] private AudioSource audioSourceBGM;
    [SerializeField] private AudioClip klipBGMOpening;
    [SerializeField] private AudioSource audioSourceSFX;
    [SerializeField] private AudioClip klipSFXTerhisap;
    [SerializeField] private AudioClip klipSFXSihir;

    [Header("Teks Narasi Opening (Bisa Diedit di Inspector!)")]
    [TextArea(3, 5)] [SerializeField] 
    private string teksAdegan1 = "Kamu menemukan sebuah novel tua berdebu berjudul <color=#FFD700>'The Witch Between Pages'</color>...\n\nSaat jemarimu menyentuh sampulnya, lembaran halaman di dalamnya mulai terbuka dan bersinar terang...";
    
    [TextArea(3, 5)] [SerializeField] 
    private string teksAdegan2 = "Cahaya itu begitu kuat...\n\nTubuhmu terasa ringan, terhisap menembus batas antara dunia nyata dan lembaran cerita...";
    
    [TextArea(3, 5)] [SerializeField] 
    private string teksAdegan3A = "Kamu terbangun di dalam dunia novel sebagai seorang <color=#D882FC>Penyihir</color>...\n\nDi dunia ini, setiap ramuan yang kamu racik memiliki konsekuensi.";
    
    [TextArea(3, 5)] [SerializeField] 
    private string teksAdegan3B = "Penuhi pesanan pelanggan dengan tepat untuk menjadi <color=#55FF55>Penyihir Baik</color> yang dicintai...\n\nAtau berikan ramuan yang salah untuk menempuh jalan <color=#FF5555>Penyihir Jahat</color> yang ditakuti.";
    
    [TextArea(3, 5)] [SerializeField] 
    private string teksAdegan4 = "Matahari pagi mulai menyinari toko ramuanmu. Hari pertamamu dimulai...\n\nMari pelajari cara bertahan hidup di dunia cerita ini.";

    [Header("Pengaturan Waktu & Kecepatan")]
    [SerializeField] private float kecepatanKetik = 0.04f;
    [SerializeField] private float durasiEfekTerhisap = 2.5f;
    [SerializeField] private float durasiRedupKeTerang = 3.5f;

    // Internal State
    private Coroutine rutinNarasi;
    private bool sedangMengetik = false;
    private bool lewatiKetik = false;
    private bool lanjutKeBerikutnya = false;
    private bool prosesSelesai = false;

    private void Start()
    {
        Time.timeScale = 1f;

        // Inisialisasi UI awal
        if (teksNarasi != null) teksNarasi.text = "";
        if (petunjukKlikLanjut != null) petunjukKlikLanjut.SetActive(false);
        if (ikonKarmaBaik != null) ikonKarmaBaik.SetActive(false);
        if (ikonKarmaJahat != null) ikonKarmaJahat.SetActive(false);

        // Atur posisi dan transparansi awal efek
        if (panelBackground != null && spriteBackgroundAdegan1 != null)
        {
            panelBackground.sprite = spriteBackgroundAdegan1;
        }
        if (panelOverlayGelap != null)
        {
            SetAlpha(panelOverlayGelap, 0.85f); // Kondisi awal sangat redup/gelap
            panelOverlayGelap.gameObject.SetActive(true);
        }
        if (panelKilatanPutih != null)
        {
            SetAlpha(panelKilatanPutih, 0f);
            panelKilatanPutih.gameObject.SetActive(false);
        }
        if (portalBukuTransform != null)
        {
            portalBukuTransform.localScale = Vector3.one;
            portalBukuTransform.localEulerAngles = Vector3.zero;
            portalBukuTransform.gameObject.SetActive(true);
        }

        // Setup tombol skip
        if (tombolSkip != null)
        {
            tombolSkip.onClick.AddListener(KlikSkip);
        }

        // Mulai BGM jika ada
        if (audioSourceBGM != null && klipBGMOpening != null)
        {
            audioSourceBGM.clip = klipBGMOpening;
            audioSourceBGM.loop = true;
            audioSourceBGM.Play();
        }

        // Jalankan sequence narasi
        rutinNarasi = StartCoroutine(JalankanSequenceOpening());
    }

    private void Update()
    {
        if (prosesSelesai) return;

#if ENABLE_INPUT_SYSTEM
        if ((UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame) ||
            (UnityEngine.InputSystem.Touchscreen.current != null && UnityEngine.InputSystem.Touchscreen.current.primaryTouch.press.wasPressedThisFrame) ||
            (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.anyKey.wasPressedThisFrame))
        {
            KlikLayar();
        }
#else
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.anyKeyDown || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
        {
            KlikLayar();
        }
#endif
    }

    // Fungsi publik ini bisa dipanggil via script atau dihubungkan ke UI Button transparan di layar
    public void KlikLayar()
    {
        if (prosesSelesai) return;

        if (sedangMengetik)
        {
            lewatiKetik = true;
        }
        else
        {
            lanjutKeBerikutnya = true;
        }
    }

    private IEnumerator JalankanSequenceOpening()
    {
        yield return new WaitForSeconds(0.5f);

        // =========================================================================
        // ADEGAN 1: PENEMUAN NOVEL (DUNIA NYATA)
        // =========================================================================
        yield return StartCoroutine(TampilkanTeksKetik(teksAdegan1));
        yield return StartCoroutine(TungguKlikPemain());

        // =========================================================================
        // ADEGAN 2: EFEK TERHISAP KE DALAM BUKU (THE SUCK / WARP EFFECT)
        // =========================================================================
        yield return StartCoroutine(TampilkanTeksKetik(teksAdegan2));
        yield return StartCoroutine(TungguKlikPemain());

        // Mainkan suara sihir terhisap
        MainkanSFX(klipSFXTerhisap);

        // Sembunyikan teks narasi sementara saat animasi hisapan dimulai agar fokus ke efek visual
        if (teksNarasi != null) teksNarasi.text = "";
        if (petunjukKlikLanjut != null) petunjukKlikLanjut.SetActive(false);

        // Animasi: Background diam, hanya Buku yang perlahan maju/membesar menutupi layar hingga gelap
        float waktuWarp = 0f;
        Vector3 skalaAwalBuku = portalBukuTransform != null ? portalBukuTransform.localScale : Vector3.one;
        Vector3 skalaTargetBuku = Vector3.one * 15f; // Buku membesar menutupi layar

        lanjutKeBerikutnya = false; // PENTING: Reset agar animasi tidak langsung terskip oleh klik sebelumnya!

        while (waktuWarp < durasiEfekTerhisap && !lanjutKeBerikutnya)
        {
            waktuWarp += Time.deltaTime;
            float progres = Mathf.Clamp01(waktuWarp / durasiEfekTerhisap);
            float kurva = Mathf.SmoothStep(0f, 1f, progres);

            // 1. Background TETAP DIAM di tempat (tidak mengecil atau berputar)

            // 2. Objek buku perlahan maju/membesar (tanpa rotasi) menutupi layar
            if (portalBukuTransform != null)
            {
                portalBukuTransform.localScale = Vector3.Lerp(skalaAwalBuku, skalaTargetBuku, kurva * kurva);
            }

            // 3. Fade to Black: Setelah layar mulai penuh dari buku, layar hitam transparan perlahan menebal (Alpha 0 ke 1)
            if (progres >= 0.6f && panelKilatanPutih != null)
            {
                panelKilatanPutih.gameObject.SetActive(true);
                panelKilatanPutih.color = new Color(0f, 0f, 0f, panelKilatanPutih.color.a); // Pastikan warnanya HITAM (Fade to Black)
                float progresHitam = (progres - 0.6f) / 0.4f;
                SetAlpha(panelKilatanPutih, progresHitam);
            }

            yield return null;
        }

        // Pastikan layar hitam transparan penuh (Alpha 255) saat puncak perpindahan adegan
        if (panelKilatanPutih != null)
        {
            panelKilatanPutih.gameObject.SetActive(true);
            panelKilatanPutih.color = new Color(0f, 0f, 0f, 1f); // Hitam pekat (Alpha 255)
            SetAlpha(panelKilatanPutih, 1f);
        }
        if (portalBukuTransform != null)
        {
            portalBukuTransform.gameObject.SetActive(false);
            portalBukuTransform.localScale = Vector3.one; // Reset ukuran buku ke awal
        }

        // Ganti ke gambar Toko Penyihir di balik layar hitam!
        if (panelBackground != null)
        {
            if (spriteBackgroundAdegan3 != null)
                panelBackground.sprite = spriteBackgroundAdegan3;
            else if (spriteBackgroundAdegan4 != null)
                panelBackground.sprite = spriteBackgroundAdegan4;
        }

        // Pastikan overlay gelap aktif (alpha 0.85) agar ruangan toko terlihat REDUP/GELAP di awal masuk novel
        if (panelOverlayGelap != null)
        {
            panelOverlayGelap.gameObject.SetActive(true);
            SetAlpha(panelOverlayGelap, 0.85f);
        }

        yield return new WaitForSeconds(0.5f);

        // Perlahan hilangkan layar hitam -> memperlihatkan ruangan toko ramuan yang REDUP/GELAP
        if (panelKilatanPutih != null)
        {
            float waktuFadeHitam = 0f;
            while (waktuFadeHitam < 1.0f)
            {
                waktuFadeHitam += Time.deltaTime;
                SetAlpha(panelKilatanPutih, 1f - Mathf.Clamp01(waktuFadeHitam / 1.0f));
                yield return null;
            }
            panelKilatanPutih.gameObject.SetActive(false);
        }

        // =========================================================================
        // ADEGAN 3: TAKDIR PENYIHIR & SISTEM KARMA
        // =========================================================================
        yield return StartCoroutine(TampilkanTeksKetik(teksAdegan3A));
        yield return StartCoroutine(TungguKlikPemain());

        // Munculkan ikon Karma Baik dan Jahat
        MainkanSFX(klipSFXSihir);
        if (ikonKarmaBaik != null) StartCoroutine(FadeInObject(ikonKarmaBaik, 1f));
        if (ikonKarmaJahat != null) StartCoroutine(FadeInObject(ikonKarmaJahat, 1f));

        yield return StartCoroutine(TampilkanTeksKetik(teksAdegan3B));
        yield return StartCoroutine(TungguKlikPemain());

        // Hilangkan ikon karma
        if (ikonKarmaBaik != null) StartCoroutine(FadeOutObject(ikonKarmaBaik, 0.8f));
        if (ikonKarmaJahat != null) StartCoroutine(FadeOutObject(ikonKarmaJahat, 0.8f));
        yield return new WaitForSeconds(0.8f);

        // =========================================================================
        // ADEGAN 4: FAJAR HARI PERTAMA (TRANSISI REDUP KE TERANG)
        // =========================================================================
        // Jika ada gambar khusus untuk pagi hari, ganti saat sunrise dimulai
        if (panelBackground != null && spriteBackgroundAdegan4 != null)
        {
            panelBackground.sprite = spriteBackgroundAdegan4;
        }

        StartCoroutine(TampilkanTeksKetik(teksAdegan4));

        // Animasi Sunrise: Panel overlay gelap (alpha 0.85) perlahan pudar menjadi 0 (terang benderang / fade in mulus tanpa zoom)
        if (panelOverlayGelap != null)
        {
            float waktuSunrise = 0f;
            float alphaAwal = 0.85f;
            lanjutKeBerikutnya = false;

            while (waktuSunrise < durasiRedupKeTerang && !lanjutKeBerikutnya)
            {
                waktuSunrise += Time.deltaTime;
                float progres = Mathf.Clamp01(waktuSunrise / durasiRedupKeTerang);
                float ease = Mathf.SmoothStep(0f, 1f, progres);

                SetAlpha(panelOverlayGelap, Mathf.Lerp(alphaAwal, 0f, ease));

                yield return null;
            }
            SetAlpha(panelOverlayGelap, 0f);
            panelOverlayGelap.gameObject.SetActive(false);
        }
        else
        {
            float w = 0f;
            lanjutKeBerikutnya = false;
            while (w < durasiRedupKeTerang && !lanjutKeBerikutnya)
            {
                w += Time.deltaTime;
                yield return null;
            }
        }

        yield return StartCoroutine(TungguKlikPemain());

        // Selesai -> Lanjut ke Gameplay Hari 1
        LanjutKeGameplay();
    }

    private IEnumerator TampilkanTeksKetik(string kalimat)
    {
        sedangMengetik = true;
        lewatiKetik = false;
        if (petunjukKlikLanjut != null) petunjukKlikLanjut.SetActive(false);

        teksNarasi.text = "";
        
        // Menangani tag rich text (misal <color=...> </color>) agar tidak terpotong saat ketik
        int i = 0;
        while (i < kalimat.Length)
        {
            if (lewatiKetik)
            {
                teksNarasi.text = kalimat;
                break;
            }

            if (kalimat[i] == '<')
            {
                int tutupTag = kalimat.IndexOf('>', i);
                if (tutupTag != -1)
                {
                    // Langsung masukkan seluruh tag rich text sekaligus
                    teksNarasi.text += kalimat.Substring(i, tutupTag - i + 1);
                    i = tutupTag + 1;
                    continue;
                }
            }

            teksNarasi.text += kalimat[i];
            i++;
            yield return new WaitForSeconds(kecepatanKetik);
        }

        sedangMengetik = false;
        if (petunjukKlikLanjut != null) petunjukKlikLanjut.SetActive(true);
    }

    private IEnumerator TungguKlikPemain()
    {
        // Jeda sangat singkat (0.1 detik) agar klik yang dipakai untuk skip mengetik tidak langsung lompat ke adegan berikutnya
        yield return new WaitForSeconds(0.1f);
        
        lanjutKeBerikutnya = false;
        if (petunjukKlikLanjut != null) petunjukKlikLanjut.SetActive(true);

        // Tunggu terus sampai pemain benar-benar mengklik layar (tidak akan pindah sendiri)
        while (!lanjutKeBerikutnya)
        {
            yield return null;
        }

        if (petunjukKlikLanjut != null) petunjukKlikLanjut.SetActive(false);
    }

    public void KlikSkip()
    {
        if (prosesSelesai) return;
        Debug.Log("[OpeningScene] Pemain menekan Skip. Melompat langsung ke Gameplay.");
        LanjutKeGameplay();
    }

    private void LanjutKeGameplay()
    {
        if (prosesSelesai) return;
        prosesSelesai = true;

        if (rutinNarasi != null) StopCoroutine(rutinNarasi);

        // Tandai bahwa pemain sudah pernah melihat opening dan pastikan mulai dari Hari 1
        PlayerPrefs.SetInt("SudahLihatOpening", 1);
        PlayerPrefs.SetInt("SaveHari", 1);
        PlayerPrefs.Save();

        // Pindah ke scene Gameplay (Hari 1 / Tutorial)
        SceneManager.LoadScene(namaSceneGameplay);
    }

    private void MainkanSFX(AudioClip klip)
    {
        if (audioSourceSFX != null && klip != null)
        {
            audioSourceSFX.PlayOneShot(klip);
        }
    }

    private void SetAlpha(Image img, float nilaiAlpha)
    {
        if (img != null)
        {
            Color warna = img.color;
            warna.a = Mathf.Clamp01(nilaiAlpha);
            img.color = warna;
        }
    }

    private IEnumerator FadeInObject(GameObject obj, float durasi)
    {
        if (obj == null) yield break;
        obj.SetActive(true);
        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        if (cg == null) cg = obj.AddComponent<CanvasGroup>();
        cg.alpha = 0f;

        float w = 0f;
        while (w < durasi)
        {
            w += Time.deltaTime;
            cg.alpha = Mathf.Clamp01(w / durasi);
            yield return null;
        }
        cg.alpha = 1f;
    }

    private IEnumerator FadeOutObject(GameObject obj, float durasi)
    {
        if (obj == null) yield break;
        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        if (cg == null) cg = obj.AddComponent<CanvasGroup>();
        cg.alpha = 1f;

        float w = 0f;
        while (w < durasi)
        {
            w += Time.deltaTime;
            cg.alpha = 1f - Mathf.Clamp01(w / durasi);
            yield return null;
        }
        cg.alpha = 0f;
        obj.SetActive(false);
    }
}
