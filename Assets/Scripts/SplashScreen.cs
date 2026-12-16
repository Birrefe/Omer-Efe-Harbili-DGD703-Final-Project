using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Splash ekranı: logo gelir, bar dolar, bar "bitti" diye zıplar, ekran kararır ve ana menü açılır.
public class SplashScreen : MonoBehaviour
{
    [Header("Objeler")]
    [SerializeField] private CanvasGroup screenGroup;   // bütün ekran (en sonda kararır)
    [SerializeField] private CanvasGroup logoGroup;     // logo + başlık
    [SerializeField] private RectTransform loadingBar;  // barın arka planı (zıplayan kısım)
    [SerializeField] private Image loadingBarFill;      // Image Type: Filled, Horizontal

    [Header("Süreler (saniye)")]
    [SerializeField] private float logoDuration = 0.8f;
    [SerializeField] private float fillDuration = 2.5f;
    [SerializeField] private float punchDuration = 0.4f;
    [SerializeField] private float fadeOutDuration = 0.5f;

    [SerializeField] private string nextSceneName = "MainMenu";

    private void Start()
    {
        // Başlangıç hali: logo küçük ve görünmez, bar boş
        logoGroup.alpha = 0f;
        logoGroup.transform.localScale = Vector3.one * 0.5f;
        loadingBarFill.fillAmount = 0f;

        DOTween.Sequence()
            // 1) Logo büyüyerek ve belirerek gelir
            .Append(logoGroup.transform.DOScale(1f, logoDuration).SetEase(Ease.OutBack))
            .Join(logoGroup.DOFade(1f, logoDuration))
            // 2) Bar dolar
            .Append(loadingBarFill.DOFillAmount(1f, fillDuration).SetEase(Ease.InOutQuad))
            // 3) Bar dolunca bar ve logo zıplar
            .Append(loadingBar.DOPunchScale(Vector3.one * 0.12f, punchDuration, 6, 0.5f))
            .Join(logoGroup.transform.DOPunchScale(Vector3.one * 0.1f, punchDuration, 6, 0.5f))
            .AppendInterval(0.2f)
            // 4) Ekran kararır, ana menü açılır
            .Append(screenGroup.DOFade(0f, fadeOutDuration))
            .OnComplete(() => SceneManager.LoadScene(nextSceneName))
            .SetLink(gameObject);
    }
}
