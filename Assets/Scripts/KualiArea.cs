using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class KualiArea : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    [Header("Database Resep (Drag SO ke sini)")]
    public List<ResepPotion> semuaResepDalamGame;
    public ResepPotion resepGagal; 

    [Header("Referensi Visual Kuali")]
    public Image cairanKuali; 
    public CanvasGroup grupBahanSolid; 
    public RectTransform wadahUntukDianimasi; 
    public Image ikonDragGlobal; 

    [Header("Pengaturan Aduk")]
    public Color warnaAirAwal = new Color(0f, 0.5f, 1f, 1f); // Default warna biru air awal
    public float batasAdukMax = 4000f; 
    public float kecepatanSensitivitasAduk = 1f; 

    private List<string> daftarBahan = new List<string>();
    private float progressAduk = 0f;
    private bool bisaDiaduk = false;
    private bool potionSiapDipindah = false; 
    private Vector2 posisiMouseSebelumnya;

    private ResepPotion resepSaatIni; 

    void Start()
    {
        if (ikonDragGlobal != null) ikonDragGlobal.gameObject.SetActive(false);
        ResetKualiTotal();
    }

    public void TransferIsiDariMangkuk(List<string> bahanDariMangkuk, Transform transformMangkuk)
    {
        BersihkanSisaBahanKuali();
        daftarBahan.Clear();
        daftarBahan.AddRange(bahanDariMangkuk);

        resepSaatIni = CocokkanResep(bahanDariMangkuk);

        // Reset progress adukan dan status kesiapan pemindahan potion
        progressAduk = 0f;
        bisaDiaduk = true;
        potionSiapDipindah = false;

        if (cairanKuali != null)
        {
            cairanKuali.gameObject.SetActive(true);
            // Paksa warna cairan kembali ke warna air awal (biru)
            cairanKuali.color = warnaAirAwal;
        }
        
        if (grupBahanSolid != null)
        {
            grupBahanSolid.gameObject.SetActive(true);
            grupBahanSolid.alpha = 1f;
        }

        SalinVisualDariMangkuk(transformMangkuk);
    }

    private ResepPotion CocokkanResep(List<string> bahanDiKuali)
    {
        string isiMangkuk = "";
        foreach(var b in bahanDiKuali) isiMangkuk += b + ", ";

        foreach (ResepPotion resep in semuaResepDalamGame)
        {
            List<string> bahanDicek = new List<string>(bahanDiKuali);
            int jumlahBahanCocok = 0;

            foreach (string bahanResep in resep.bahanDibutuhkan)
            {
                string bahanDitemukan = bahanDicek.Find(b => 
                    b.ToLower().Replace(" ", "").Contains(bahanResep.ToLower().Replace(" ", ""))
                );
                
                if (!string.IsNullOrEmpty(bahanDitemukan))
                {
                    bahanDicek.Remove(bahanDitemukan); 
                    jumlahBahanCocok++;
                }
            }

            if (jumlahBahanCocok == resep.bahanDibutuhkan.Count)
            {
                return resep; 
            }
        }
        return resepGagal; 
    }

    private void SalinVisualDariMangkuk(Transform mangkuk)
    {
        foreach (Transform child in mangkuk)
        {
            if (!child.gameObject.activeSelf) continue;
            if (child.name.Contains("Air")) continue; 

            GameObject bahanSalinan = Instantiate(child.gameObject, wadahUntukDianimasi);
            bahanSalinan.SetActive(true);

            Image imgBahan = bahanSalinan.GetComponent<Image>();
            if (imgBahan != null) imgBahan.raycastTarget = false;

            RectTransform rt = bahanSalinan.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchoredPosition = new Vector2(Random.Range(-30f, 30f), Random.Range(-30f, 30f));
                rt.localRotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
            }
        }
    }

    private void BersihkanSisaBahanKuali()
    {
        foreach (Transform child in wadahUntukDianimasi)
        {
            Destroy(child.gameObject);
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (potionSiapDipindah && resepSaatIni != null)
        {
            if (ikonDragGlobal != null)
            {
                ikonDragGlobal.gameObject.SetActive(true);
                ikonDragGlobal.sprite = cairanKuali.sprite; 
                ikonDragGlobal.color = resepSaatIni.warnaCairanKuali; 
                ikonDragGlobal.GetComponent<RectTransform>().sizeDelta = new Vector2(70, 70); 
                PindahkanIkonKeMouse(eventData.position, eventData.pressEventCamera);
            }
        }
        else if (bisaDiaduk)
        {
            posisiMouseSebelumnya = eventData.position;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (potionSiapDipindah && ikonDragGlobal != null && ikonDragGlobal.gameObject.activeSelf)
        {
            PindahkanIkonKeMouse(eventData.position, eventData.pressEventCamera);
        }
        else if (bisaDiaduk)
        {
            float jarakGeser = Vector2.Distance(eventData.position, posisiMouseSebelumnya);
            progressAduk += jarakGeser * kecepatanSensitivitasAduk;
            posisiMouseSebelumnya = eventData.position;

            if (wadahUntukDianimasi != null)
            {
                wadahUntukDianimasi.Rotate(0, 0, jarakGeser * -0.5f);
            }

            UpdateVisualMemasak();

            if (progressAduk >= batasAdukMax)
            {
                PotionSelesai();
            }
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (potionSiapDipindah && ikonDragGlobal != null && ikonDragGlobal.gameObject.activeSelf)
        {
            ikonDragGlobal.gameObject.SetActive(false);

            List<RaycastResult> hasilRaycast = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, hasilRaycast);

            bool berhasilDituang = false;

            foreach (RaycastResult hasil in hasilRaycast)
            {
                // ⭐ PERBAIKAN: Cari script TempatPotion di Meja (Parent)
                TempatPotion botolTujuan = hasil.gameObject.GetComponentInParent<TempatPotion>();
                
                if (botolTujuan != null && botolTujuan.apakahKosong)
                {
                    // Pastikan penuangan ramuan tepat mengenai botol kosong yang sedang aktif
                    if (botolTujuan.ApakahMengenaiBotolAktif(hasil.gameObject))
                    {
                        botolTujuan.IsiTempatPotion(resepSaatIni); 
                        
                        ResetKualiTotal(); 
                        berhasilDituang = true;
                        Debug.Log("<color=cyan>[Kuali] Sukses memasukkan ramuan ke meja botol!</color>");
                        
                        break;
                    }
                }
            }

            if (!berhasilDituang)
            {
                Debug.LogWarning("[Kuali] Cairan dilepas, tapi tidak mengenai area Meja Botol yang kosong.");
            }
        }
    }

    private void PindahkanIkonKeMouse(Vector2 posisiMouse, Camera kamera)
    {
        RectTransform rtIkon = ikonDragGlobal.GetComponent<RectTransform>();
        RectTransform rtCanvas = ikonDragGlobal.canvas.transform as RectTransform;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rtCanvas, posisiMouse, kamera, out Vector2 posisiLokal))
        {
            rtIkon.localPosition = posisiLokal;
        }
    }

    private void UpdateVisualMemasak()
    {
        if (resepSaatIni == null || cairanKuali == null) return;

        float persentase = Mathf.Clamp01(progressAduk / batasAdukMax);
        cairanKuali.color = Color.Lerp(warnaAirAwal, resepSaatIni.warnaCairanKuali, persentase);
        
        if (grupBahanSolid != null)
        {
            grupBahanSolid.alpha = 1f - persentase;
        }
    }

    private void PotionSelesai()
    {
        bisaDiaduk = false;
        potionSiapDipindah = true; 
        progressAduk = batasAdukMax;
        
        if (grupBahanSolid != null) grupBahanSolid.gameObject.SetActive(false);
        BersihkanSisaBahanKuali();
    }

    private void ResetKualiTotal()
    {
        bisaDiaduk = false;
        potionSiapDipindah = false;
        progressAduk = 0f;
        daftarBahan.Clear();
        resepSaatIni = null;

        if (cairanKuali != null) cairanKuali.gameObject.SetActive(false);
        if (grupBahanSolid != null) grupBahanSolid.gameObject.SetActive(false);
        BersihkanSisaBahanKuali();
    }
}