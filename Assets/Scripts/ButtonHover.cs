using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

// Mouse butonun üstüne gelince butonu biraz yukarı kaldırır, çıkınca yerine indirir.
// Kullanımı: bu scripti herhangi bir butona ekle.
public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float liftAmount = 16f;   // kaç piksel yükselsin
    [SerializeField] private float duration = 0.15f;   // yükselme kaç saniye sürsün

    private RectTransform rectTransform;
    private float startY;     // butonun normal yüksekliği
    private Tween moveTween;  // sadece bu scriptin hareketini durdurabilmek için

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        startY = rectTransform.anchoredPosition.y;
    }

    // Mouse butonun üstüne geldiğinde Unity bunu kendisi çağırır
    public void OnPointerEnter(PointerEventData eventData)
    {
        MoveTo(startY + liftAmount);
    }

    // Mouse butonun üstünden çıktığında Unity bunu kendisi çağırır
    public void OnPointerExit(PointerEventData eventData)
    {
        MoveTo(startY);
    }

    private void MoveTo(float targetY)
    {
        moveTween?.Kill(); // önceki hareket bitmeden yenisi başlarsa eskisini durdur
        moveTween = rectTransform.DOAnchorPosY(targetY, duration)
            .SetEase(Ease.OutBack) // hafif zıplayarak yerine otursun
            .SetUpdate(true)
            .SetLink(gameObject);
    }
}
