using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Oyun bitince acilan panel: kazandin mi kaybettin mi, sure, skor, Restart ve Main Menu.
public class GameOverPanel : MonoBehaviour
{
    [SerializeField] private float showDuration = 0.45f;

    private GameManager gameManager;
    private GameObject overlay;
    private RectTransform panel;
    private CanvasGroup panelGroup;
    private TextMeshProUGUI titleText;
    private TextMeshProUGUI timeText;
    private TextMeshProUGUI scoreText;

    public void Init(GameManager manager)
    {
        gameManager = manager;
        Sprite sprite = gameManager.RoundedSprite;

        Image dim = UIFactory.CreateImage("GameOverOverlay", transform, UIFactory.Center, Vector2.zero, Vector2.zero,
            UIFactory.Hex("#120A24", 0.75f));
        UIFactory.Stretch(dim.rectTransform);
        dim.raycastTarget = true;
        overlay = dim.gameObject;

        Image panelImage = UIFactory.CreateImage("ResultPanel", dim.transform, UIFactory.Center, Vector2.zero,
            new Vector2(720f, 620f), UIFactory.Hex("#4F168A"), sprite, true);
        Outline outline = panelImage.gameObject.AddComponent<Outline>();
        outline.effectColor = UIFactory.Hex("#120A24");
        outline.effectDistance = new Vector2(5f, -5f);
        panel = panelImage.rectTransform;
        panelGroup = panelImage.gameObject.AddComponent<CanvasGroup>();

        titleText = UIFactory.CreateText("ResultTitleText", panel, UIFactory.Center, new Vector2(0f, 210f),
            new Vector2(680f, 90f), "SWARM SURVIVED", 60f, Color.white);
        timeText = UIFactory.CreateText("TimeSurvivedText", panel, UIFactory.Center, new Vector2(0f, 100f),
            new Vector2(680f, 60f), "TIME SURVIVED  00:00", 36f, Color.white);
        scoreText = UIFactory.CreateText("FinalScoreText", panel, UIFactory.Center, new Vector2(0f, 40f),
            new Vector2(680f, 60f), "SCORE  0", 36f, Color.white);

        Button restartButton = UIFactory.CreatePrimaryButton("RestartButton", panel, new Vector2(0f, -95f), new Vector2(360f, 110f), "RESTART", sprite);
        restartButton.onClick.AddListener(gameManager.Restart);
        Button menuButton = UIFactory.CreateSecondaryButton("MainMenuButton", panel, new Vector2(0f, -230f), new Vector2(360f, 100f), "MAIN MENU", sprite);
        menuButton.onClick.AddListener(gameManager.GoToMainMenu);

        overlay.SetActive(false);
    }

    public void Show(bool won, float timeSurvived, int score)
    {
        overlay.SetActive(true);

        titleText.text = won ? "SWARM SURVIVED" : "OVERRUN";
        titleText.color = won ? UIFactory.Hex("#BBFF50") : UIFactory.Hex("#FF6B9A");
        int seconds = Mathf.FloorToInt(timeSurvived);
        timeText.text = $"TIME SURVIVED  {seconds / 60:00}:{seconds % 60:00}";
        scoreText.text = "SCORE  " + score;

        // Kuculmus ve gorunmez halden buyuyerek ve belirerek gelsin
        panel.localScale = Vector3.one * 0.6f;
        panelGroup.alpha = 0f;
        DOTween.Sequence()
            .Append(panel.DOScale(1f, showDuration).SetEase(Ease.OutBack))
            .Join(panelGroup.DOFade(1f, showDuration * 0.7f))
            .SetUpdate(true)
            .SetLink(gameObject);
    }
}
