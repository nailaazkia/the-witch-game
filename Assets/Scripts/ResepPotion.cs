using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ResepBaru", menuName = "Sistem Potion/Resep Baru")]
public class ResepPotion : ScriptableObject
{
    [Header("Info Potion")]
    public string namaPotion;
    
    [Header("Kebutuhan Resep")]
    public List<string> bahanDibutuhkan; 

    [Header("Hasil Visual")]
    public Sprite gambarHasilPotionDapur; // 1. Tampak atas (di meja dapur)
    public Sprite gambarHasilPotionKasir; // 2. Tampak samping (saat terbang ke pelanggan)
    
    [Header("Warna Air Saat Dimasak")]
    public Color warnaCairanKuali = Color.white; 
}