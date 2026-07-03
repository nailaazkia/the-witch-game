using UnityEngine;

public class AnimasiAir : MonoBehaviour
{
    [Header("Pengaturan Gelombang")]
    public float kecepatan = 2f;      // Seberapa cepat airnya beriak
    public float intensitasGerak = 5f; // Seberapa tinggi air naik-turun (dalam pixel)
    public float intensitasSkala = 0.05f; // Seberapa memuai/menyusut ukurannya

    private Vector3 posisiAwal;
    private Vector3 skalaAwal;

    void Start()
    {
        // Simpan posisi dan ukuran asli saat game dimulai
        posisiAwal = transform.localPosition;
        skalaAwal = transform.localScale;
    }

    void Update()
    {
        // Bikin efek naik-turun halus menggunakan fungsi Matematika Sinus
        float gerakY = Mathf.Sin(Time.time * kecepatan) * intensitasGerak;
        transform.localPosition = posisiAwal + new Vector3(0, gerakY, 0);

        // Bikin efek memuai/menyusut biar kayak air beneran
        float gelombangSkala = Mathf.Sin(Time.time * kecepatan * 0.8f) * intensitasSkala;
        transform.localScale = skalaAwal + new Vector3(gelombangSkala, gelombangSkala, 0);
    }
}