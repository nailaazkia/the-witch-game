using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragBahan : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Pengaturan Bahan")]
    public string namaBahan; 
    public Sprite gambarSaatDitarik; 
    
    [Header("Referensi Sistem")]
    public Image ikonDragGlobal; 

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (ikonDragGlobal != null && gambarSaatDitarik != null)
        {
            ikonDragGlobal.gameObject.SetActive(true);
            ikonDragGlobal.sprite = gambarSaatDitarik;
            ikonDragGlobal.color = Color.white; // Reset warna ke putih agar warna sprite asli bahan terlihat jelas
            
            // Panggil fungsi pemindah
            PindahkanIkonKeMouse(eventData);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (ikonDragGlobal != null && ikonDragGlobal.gameObject.activeSelf)
        {
            // Panggil fungsi pemindah
            PindahkanIkonKeMouse(eventData);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (ikonDragGlobal != null)
        {
            ikonDragGlobal.gameObject.SetActive(false);
        }
    }

    // --- FUNGSI ANTI-NYASAR ---
    private void PindahkanIkonKeMouse(PointerEventData eventData)
    {
        RectTransform rectTransformIkon = ikonDragGlobal.GetComponent<RectTransform>();
        RectTransform rectTransformCanvas = ikonDragGlobal.canvas.transform as RectTransform;

        // Terjemahkan posisi layar (mouse) ke posisi dalam Canvas dengan akurat
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransformCanvas, eventData.position, eventData.pressEventCamera, out Vector2 posisiLokal))
        {
            rectTransformIkon.localPosition = posisiLokal;
        }
    }
}