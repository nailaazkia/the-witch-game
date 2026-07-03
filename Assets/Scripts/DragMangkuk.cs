using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic; 

[RequireComponent(typeof(CanvasGroup))]
[RequireComponent(typeof(MangkukArea))] 
public class DragMangkuk : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Pengaturan Edge Scroll")]
    public ScrollRect scrollDapur;      
    public float areaBatasGeser = 150f; 
    public float kecepatanGeser = 1.5f; 

    // Referensi ke Kuali
    private KualiArea kualiScript; 

    // Referensi internal
    private CanvasGroup canvasGroup;
    private MangkukArea areaScript; 
    private Canvas canvasUtama;
    private RectTransform rectTransform;

    // Sistem Kembalikan ke Meja
    private Transform parentAwal;
    private Vector2 posisiAwal;
    private bool sedangDitarik = false;
    private Vector2 posisiMouseSaatIni;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        areaScript = GetComponent<MangkukArea>(); 

        canvasUtama = GetComponentInParent<Canvas>();

        posisiAwal = rectTransform.anchoredPosition;
        parentAwal = transform.parent; 

        GameObject kualiObj = GameObject.Find("Kuali");
        if (kualiObj != null)
        {
            kualiScript = kualiObj.GetComponent<KualiArea>();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        sedangDitarik = true;
        posisiMouseSaatIni = eventData.position;

        transform.SetParent(canvasUtama.transform, true);
        transform.SetAsLastSibling();

        canvasGroup.blocksRaycasts = false;

        PindahkanMangkukKeMouse(eventData.position, eventData.pressEventCamera);
    }

    public void OnDrag(PointerEventData eventData)
    {
        posisiMouseSaatIni = eventData.position;
        PindahkanMangkukKeMouse(eventData.position, eventData.pressEventCamera);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        sedangDitarik = false;

        GameObject objectDilepas = eventData.pointerCurrentRaycast.gameObject;

        if (objectDilepas != null)
        {
            // --- 1. Cek jika dilepaskan di atas kuali ---
            if (objectDilepas.CompareTag("Kuali"))
            {
                if (kualiScript != null)
                {
                    kualiScript.TransferIsiDariMangkuk(areaScript.daftarBahanMasuk, transform);
                    areaScript.KosongkanMangkuk();
                }
            }
            // --- 2. Cek jika dilepaskan di atas Kain Merah (Tempat Mangkuk) ---
            else if (objectDilepas.CompareTag("TempatMangkuk"))
            {
                parentAwal = objectDilepas.transform;
                posisiAwal = Vector2.zero; 
            }
        }

        // --- 3. Kembalikan ke meja (Bisa ke meja lama, bisa ke meja baru) ---
        ReturnToMeja();

        canvasGroup.blocksRaycasts = true;
    }

    void ReturnToMeja()
    {
        transform.SetParent(parentAwal, true);
        rectTransform.anchoredPosition = posisiAwal;
    }

    public void SetReturnPosition(Transform parent, Vector2 pos)
    {
        parentAwal = parent;
        posisiAwal = pos;
    }

    void Update()
    {
        if (sedangDitarik && scrollDapur != null)
        {
            if (posisiMouseSaatIni.x > Screen.width - areaBatasGeser)
            {
                scrollDapur.horizontalNormalizedPosition += kecepatanGeser * Time.deltaTime;
            }
            else if (posisiMouseSaatIni.x < areaBatasGeser)
            {
                scrollDapur.horizontalNormalizedPosition -= kecepatanGeser * Time.deltaTime;
            }

            scrollDapur.horizontalNormalizedPosition = Mathf.Clamp(scrollDapur.horizontalNormalizedPosition, 0f, 1f);
        }
    }

    private void PindahkanMangkukKeMouse(Vector2 posisiMouse, Camera kamera)
    {
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasUtama.transform as RectTransform, posisiMouse, kamera, out Vector2 posisiLokal))
        {
            rectTransform.localPosition = posisiLokal;
        }
    }
}