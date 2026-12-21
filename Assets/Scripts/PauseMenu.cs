using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// ESC ya da pause butonuyla acilan menu. Panel yukaridan kayarak gelir.
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private float slideDuration = 0.4f;

    private const float HiddenY = 1100f; // panelin ekran disinda bekledigi yukseklik

    private GameManager gameManager;
    private GameObject overlay;
    private RectTransform panel;
    private Tween slideTween;

    public bool IsOpen { get; private set; }

    public void Init(GameManager manager)
    {
        gameManager = manager;
        Sprite sprite = gameManager.RoundedSprite;

        Image dim = UIFactory.CreateImage("PauseOverlay", transform, UIFactory.Center, Vector2.zero, Vector2.zero,
            UIFactory.Hex("#120A24", 0.7f));
        UIFactory.Stretch(dim.rectTransform);
        dim.raycastTarget = true; // arkadaki oyuna tiklanmasin
        overlay = dim.gameObject;

        Image panelImage = UIFactory.CreateImage("PausePanel", dim.transform, UIFactory.Center, new Vector2(0f, HiddenY),
            new Vector2(560f, 480f), UIFactory.Hex("#4F168A"), sprite, true);
        Outline outline = panelImage.gameObject.AddComponent<Outline>();
        outline.effectColor = UIFactory.Hex("#120A24");
        outline.effectDistance = new Vector2(5f, -5f);
        panel = panelImage.rectTransform;

        UIFactory.CreateText("PausedTitleText", panel, UIFactory.Center, new Vector2(0f, 150f),
            new Vector2(500f, 90f), "PAUSED", 72f, Color.white);

        Button resumeButton = UIFactory.CreatePrimaryButton("ResumeButton", panel, new Vector2(0f, 10f), new Vector2(340f, 110f), "RESUME", sprite);
        resumeButton.onClick.AddListener(Resume);
        Button menuButton = UIFactory.CreateSecondaryButton("MainMenuButton", panel, new Vector2(0f, -130f), new Vector2(340f, 100f), "MAIN MENU", sprite);
        menuButton.onClick.AddListener(gameManager.GoToMainMenu);

        overlay.SetActive(false);
    }

    private void Update()
    {
        if (gameManager == null || !gameManager.IsPlaying) return;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Toggle();
        }
    }

    public void Toggle()
    {
        if (IsOpen) Resume();
        else Pause();
    }

    public void Pause()
    {
        if (IsOpen || !gameManager.IsPlaying || gameManager.IsChoosingSkill) return;

        IsOpen = true;
        Time.timeScale = 0f;
        overlay.SetActive(true);

        slideTween?.Kill();
        panel.anchoredPosition = new Vector2(0f, HiddenY);
        slideTween = panel.DOAnchorPosY(0f, slideDuration).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
    }

    public void Resume()
    {
        if (!IsOpen) return;

        slideTween?.Kill();
        slideTween = panel.DOAnchorPosY(HiddenY, slideDuration * 0.6f).SetEase(Ease.InBack).SetUpdate(true).SetLink(gameObject)
            .OnComplete(() =>
            {
                overlay.SetActive(false);
                IsOpen = false;
                Time.timeScale = 1f;
            });
    }
}
