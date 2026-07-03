using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TempatPotion : MonoBehaviour
{
    [Header("Pengaturan Botol di Meja")]
    public Image[] slotBotol; // Masukkan 3 UI Image botol berjajar ke sini
    public Sprite spriteBotolKosong; 
    
    [Header("Animasi Botol (GPGP Style)")]
    public float jarakMulaiY = 300f; // Jarak dari mana botol meluncur turun
    public float kecepatanAnimasi = 6f; // Seberapa cepat jatuhnya

    [HideInInspector]
    public List<ResepPotion> daftarResepSelesai = new List<ResepPotion>();
    
    private int targetPesanan = 1;
    private Vector2[] posisiAsliBotol;
    private bool isSudahAmbilPosisi = false;
    private bool needShowFirstBottle = false;
    private bool isInitialized = false;

    private void Start()
    {
        SimpanPosisiAsli();
        if (!isInitialized)
        {
            KosongkanSemuaBotol();
        }
    }

    private void OnEnable()
    {
        if (needShowFirstBottle)
        {
            needShowFirstBottle = false;
            if (slotBotol.Length > 0 && targetPesanan > 0)
            {
                StartCoroutine(AnimasiMunculBotol(0));
            }
        }
    }

    // Untuk mengecek apakah meja masih menerima pesanan
    public bool apakahKosong 
    {
        get { return daftarResepSelesai.Count < targetPesanan && daftarResepSelesai.Count < slotBotol.Length; }
    }

    // Memeriksa apakah raycast mengenai botol kosong yang sedang aktif saat ini
    public bool ApakahMengenaiBotolAktif(GameObject hitObject)
    {
        int indeksSekarang = daftarResepSelesai.Count;
        if (indeksSekarang < slotBotol.Length && slotBotol[indeksSekarang] != null)
        {
            return hitObject == slotBotol[indeksSekarang].gameObject || hitObject.transform.IsChildOf(slotBotol[indeksSekarang].transform);
        }
        return false;
    }

    private void SimpanPosisiAsli()
    {
        if (isSudahAmbilPosisi) return;
        posisiAsliBotol = new Vector2[slotBotol.Length];
        for (int i = 0; i < slotBotol.Length; i++)
        {
            if (slotBotol[i] != null)
            {
                posisiAsliBotol[i] = slotBotol[i].rectTransform.anchoredPosition;
            }
        }
        isSudahAmbilPosisi = true;
    }

    // Dipanggil oleh GameManager saat pelanggan selesai bicara
    public void SetupBotolAwal(int jumlahPesanan)
    {
        isInitialized = true;
        SimpanPosisiAsli();
        targetPesanan = jumlahPesanan;
        daftarResepSelesai.Clear();

        // Sembunyikan SEMUA botol terlebih dahulu dengan menonaktifkan GameObject-nya
        foreach (Image img in slotBotol)
        {
            if (img != null) img.gameObject.SetActive(false);
        }

        // Munculkan botol kosong PERTAMA dengan animasi meluncur turun
        if (gameObject.activeInHierarchy)
        {
            if (slotBotol.Length > 0 && targetPesanan > 0)
            {
                StartCoroutine(AnimasiMunculBotol(0));
            }
        }
        else
        {
            needShowFirstBottle = true;
        }
    }

    // Animasi botol turun dari atas
    IEnumerator AnimasiMunculBotol(int index)
    {
        if (index >= slotBotol.Length || slotBotol[index] == null) yield break;

        Image botol = slotBotol[index];
        botol.sprite = spriteBotolKosong;
        botol.gameObject.SetActive(true);
        botol.enabled = true;

        RectTransform rt = botol.rectTransform;
        Vector2 posisiTarget = posisiAsliBotol[index];
        Vector2 posisiAwal = new Vector2(posisiTarget.x, posisiTarget.y + jarakMulaiY);
        
        rt.anchoredPosition = posisiAwal;

        float waktu = 0f;
        while (waktu < 1f)
        {
            waktu += Time.deltaTime * kecepatanAnimasi;
            float kurva = Mathf.SmoothStep(0f, 1f, waktu); 
            rt.anchoredPosition = Vector2.Lerp(posisiAwal, posisiTarget, kurva);
            yield return null;
        }
        rt.anchoredPosition = posisiTarget;
    }

    // Saat cairan dituang dari kuali
    public void IsiTempatPotion(ResepPotion dataResepBaru)
    {
        // ⭐ PERBAIKAN: Ambil indeks SEBELUM data dimasukkan ke list
        int indeksSekarang = daftarResepSelesai.Count;

        if (indeksSekarang < targetPesanan && indeksSekarang < slotBotol.Length)
        {
            // Masukkan data ramuan ke list
            daftarResepSelesai.Add(dataResepBaru);
            
            // Botol kosong saat ini langsung berubah jadi hasil masakan
            slotBotol[indeksSekarang].sprite = dataResepBaru.gambarHasilPotionDapur;

            // Hitung indeks untuk botol berikutnya
            int indeksSelanjutnya = indeksSekarang + 1;
            
            // Cek apakah masih ada sisa pesanan yang harus dibuat
            if (indeksSelanjutnya < targetPesanan && indeksSelanjutnya < slotBotol.Length)
            {
                // Pemicu botol kosong BERIKUTNYA meluncur turun dari atas!
                StartCoroutine(AnimasiMunculBotol(indeksSelanjutnya));
            }
            else
            {
                // Semua botol pesanan sudah selesai dibuat semuanya
                FindObjectOfType<GameManager>().PotionSelesaiDibuat();
            }
        }
    }

    public void KosongkanSemuaBotol()
    {
        daftarResepSelesai.Clear();
        foreach (Image img in slotBotol)
        {
            if (img != null) img.gameObject.SetActive(false);
        }
    }
}