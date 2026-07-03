using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class MangkukArea : MonoBehaviour, IDropHandler
{
    [Header("Visual Bahan di Mangkuk")]
    public GameObject gambarAir; // Air tetap pakai sistem nyala/mati
    public GameObject gambarDaun; // Ini sekarang jadi "Template" cetakan
    public GameObject gambarRumput; // Ini sekarang jadi "Template" cetakan

    [Header("Data Hasil Campuran")]
    public List<string> daftarBahanMasuk = new List<string>();
    
    // List baru untuk menyimpan objek hasil duplikat agar mudah dihapus nanti
    private List<GameObject> objekBahanBuatan = new List<GameObject>();

    public void OnDrop(PointerEventData eventData)
    {
        GameObject bendaYangDitarik = eventData.pointerDrag;

        if (bendaYangDitarik != null)
        {
            DragBahan infoBahan = bendaYangDitarik.GetComponent<DragBahan>();

            if (infoBahan != null)
            {
                TambahBahan(infoBahan.namaBahan);
            }
        }
    }

    void TambahBahan(string namaBahanBaru)
    {
        // --- 1. LOGIKA KHUSUS AIR (Cuma Boleh 1 Kali) ---
        if (namaBahanBaru == "Air")
        {
            if (daftarBahanMasuk.Contains("Air"))
            {
                Debug.Log("Air sudah ada! Tidak bisa menambah air lagi.");
                return; // Stop kode di sini, air batal masuk
            }
            
            gambarAir.SetActive(true);
            daftarBahanMasuk.Add(namaBahanBaru);
            Debug.Log("Mangkuk berisi: " + string.Join(", ", daftarBahanMasuk));
            return; // Selesai urusan air
        }

        // --- 2. LOGIKA BAHAN PADAT (Bisa Banyak & Posisi Acak) ---
        GameObject templateBahan = null;

        if (namaBahanBaru == "Daun") templateBahan = gambarDaun;
        else if (namaBahanBaru == "Rumput") templateBahan = gambarRumput;

        if (templateBahan != null)
        {
            // Bikin duplikat dari gambar bahan yang tersembunyi
            GameObject bahanBaru = Instantiate(templateBahan, templateBahan.transform.parent);
            bahanBaru.SetActive(true); // Nyalakan hasil duplikatnya

            // Berikan posisi acak supaya nggak numpuk pas di tengah
            RectTransform rt = bahanBaru.GetComponent<RectTransform>();
            float geserX = Random.Range(-40f, 40f); // Geser kiri-kanan acak
            float geserY = Random.Range(-20f, 20f); // Geser atas-bawah acak
            rt.anchoredPosition += new Vector2(geserX, geserY);

            // (Opsional) Putar gambarnya sedikit biar makin natural
            float putarZ = Random.Range(-20f, 20f);
            rt.localRotation = Quaternion.Euler(0, 0, putarZ);

            // Catat bahan ke dalam memori
            daftarBahanMasuk.Add(namaBahanBaru);
            objekBahanBuatan.Add(bahanBaru); // Simpan data visualnya untuk dihapus nanti
            
            Debug.Log("Mangkuk berisi: " + string.Join(", ", daftarBahanMasuk));
        }
    }

    // Fungsi untuk membersihkan mangkuk setelah racikan selesai/dibuang
    public void KosongkanMangkuk()
    {
        daftarBahanMasuk.Clear();
        gambarAir.SetActive(false); // Matikan air

        // Hancurkan semua daun/rumput duplikat
        foreach (GameObject objek in objekBahanBuatan)
        {
            Destroy(objek);
        }
        objekBahanBuatan.Clear(); // Kosongkan daftarnya
    }
}