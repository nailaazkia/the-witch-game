using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class CreditAnimation : MonoBehaviour
{
    [Header("Pengaturan Animasi")]
    [SerializeField] [Tooltip("Waktu animasi dalam detik")] 
    private float durasiAnimasi = 1.2f;
    
    [SerializeField] [Tooltip("Jarak mulai dari atas posisi asli (dalam pixel)")] 
    private float jarakMulaiY = 80f;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Vector2 posisiAsli;
    private Coroutine rutinAnimasi;
    private bool posisiSudahDisimpan = false;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        // Simpan posisi asli teks saat pertama kali dimuat
        if (rectTransform != null)
        {
            posisiAsli = rectTransform.anchoredPosition;
            posisiSudahDisimpan = true;
        }
    }

    private void OnEnable()
    {
        // Setiap kali panel/teks aktif (saat BukaCredit dipanggil), jalankan animasi
        if (posisiSudahDisimpan && rectTransform != null && canvasGroup != null)
        {
            if (rutinAnimasi != null) StopCoroutine(rutinAnimasi);
            rutinAnimasi = StartCoroutine(AnimasikanTeks());
        }
    }

    private void OnDisable()
    {
        // Kembalikan ke posisi dan alpha semula saat panel ditutup
        if (posisiSudahDisimpan && rectTransform != null)
        {
            rectTransform.anchoredPosition = posisiAsli;
        }
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
        }
    }

    private IEnumerator AnimasikanTeks()
    {
        // 1. Atur posisi di atas posisi asli dan buat transparan (alpha = 0)
        rectTransform.anchoredPosition = posisiAsli + new Vector2(0, jarakMulaiY);
        canvasGroup.alpha = 0f;

        float waktuRunning = 0f;

        // 2. Proses animasi perlahan turun dan fade in
        while (waktuRunning < durasiAnimasi)
        {
            waktuRunning += Time.unscaledDeltaTime;
            float progres = Mathf.Clamp01(waktuRunning / durasiAnimasi);
            
            // Efek pemulusan (SmoothStep) agar gerakan alami tidak kaku
            float ease = Mathf.SmoothStep(0f, 1f, progres);

            rectTransform.anchoredPosition = Vector2.Lerp(posisiAsli + new Vector2(0, jarakMulaiY), posisiAsli, ease);
            canvasGroup.alpha = ease;

            yield return null;
        }

        // 3. Pastikan di akhir animasi posisi dan alpha tepat
        rectTransform.anchoredPosition = posisiAsli;
        canvasGroup.alpha = 1f;
    }
}
