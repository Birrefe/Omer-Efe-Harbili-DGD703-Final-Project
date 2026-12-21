using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Oyun sirasinda ekranda duran bilgiler: skor, sure, Swarm Meter ve pause butonu.
public class GameHUD : MonoBehaviour
{
    [SerializeField] private float dangerLevel = 0.75f; // bu seviyeden sonra meter titrer ve yanip soner
    [SerializeField] private float meterWidth = 420f;

    private GameManager gameManager;
    private TextMeshProUGUI scoreText;
    private TextMeshProUGUI timerText;
    private TextMeshProUGUI skillsText;
    private RectTransform skillBarFill;
    private int shownSkillVersion = -1;
    private TextMeshProUGUI waveText;
    private TextMeshProUGUI waveBannerText;
    private CanvasGroup waveBannerGroup;
    private Sequence waveBannerSequence;
    private int shownWave = -1;
    private RectTransform meterGroup;
    private RectTransform meterFill;
    private Image meterFillImage;
    private Color fillColor;
    private Tween flashTween;
    private int shownScore = -1;
    private bool inDanger;
    private float shakeTimer;

    public void Init(GameManager manager, PauseMenu pauseMenu)
    {
        gameManager = manager;
        Sprite sprite = gameManager.RoundedSprite;
        fillColor = UIFactory.Hex("#BBFF50");

        Vector2 topLeft = new Vector2(0f, 1f);
        Vector2 top = new Vector2(0.5f, 1f);
        Vector2 topRight = new Vector2(1f, 1f);

        scoreText = UIFactory.CreateText("ScoreText", transform, topLeft, new Vector2(240f, -60f),
            new Vector2(420f, 70f), "SCORE 0", 40f, Color.white, TextAlignmentOptions.Left);
        timerText = UIFactory.CreateText("TimerText", transform, top, new Vector2(0f, -60f),
            new Vector2(400f, 90f), "00:00", 72f, Color.white);

        // Bir sonraki beceriye ne kadar kaldi
        UIFactory.CreateText("NextSkillLabel", transform, topLeft, new Vector2(110f, -112f),
            new Vector2(160f, 30f), "NEXT SKILL", 20f, fillColor, TextAlignmentOptions.Left);
        Image skillBarBackground = UIFactory.CreateImage("NextSkillBarBackground", transform, topLeft,
            new Vector2(340f, -112f), new Vector2(300f, 16f), UIFactory.Hex("#4F168A"), sprite, true);
        Image skillBarImage = UIFactory.CreateImage("NextSkillBarFill", skillBarBackground.transform, new Vector2(0f, 0.5f),
            Vector2.zero, new Vector2(0f, 16f), UIFactory.Hex("#B5D02B"), sprite, true);
        skillBarFill = skillBarImage.rectTransform;
        skillBarFill.pivot = new Vector2(0f, 0.5f);
        skillBarFill.anchoredPosition = Vector2.zero;
        skillsText = UIFactory.CreateText("SkillsText", transform, topLeft, new Vector2(280f, -150f),
            new Vector2(500f, 36f), "", 20f, Color.white, TextAlignmentOptions.Left);

        // Dalga bilgisi: Swarm Meter'in altinda kucuk yazi + ekranin ortasinda buyuk duyuru
        waveText = UIFactory.CreateText("WaveText", transform, top, new Vector2(0f, -180f),
            new Vector2(300f, 40f), "WAVE 1", 28f, fillColor);
        RectTransform banner = UIFactory.CreateRect("WaveBanner", transform, UIFactory.Center, new Vector2(0f, 120f), new Vector2(900f, 160f));
        waveBannerGroup = banner.gameObject.AddComponent<CanvasGroup>();
        waveBannerGroup.alpha = 0f;
        waveBannerGroup.blocksRaycasts = false;
        waveBannerText = UIFactory.CreateText("WaveBannerText", banner, UIFactory.Center, Vector2.zero,
            new Vector2(900f, 160f), "WAVE 1", 130f, fillColor);

        // Kontrol bilgisi (sol alt)
        UIFactory.CreateText("ControlsHintText", transform, Vector2.zero, new Vector2(280f, 80f),
            new Vector2(500f, 100f), "<color=#BBFF50>MOUSE 1</color>  HOLD TO SHOOT\n<color=#BBFF50>ESC</color>  PAUSE",
            26f, Color.white, TextAlignmentOptions.Left);

        // Swarm Meter: etiket + arka plan + dolan kisim
        meterGroup = UIFactory.CreateRect("SwarmMeter", transform, top, new Vector2(0f, -130f), new Vector2(meterWidth + 140f, 40f));
        UIFactory.CreateText("SwarmMeterLabel", meterGroup, new Vector2(0f, 0.5f), new Vector2(60f, 0f),
            new Vector2(120f, 40f), "SWARM", 24f, fillColor, TextAlignmentOptions.Left);
        Image meterBackground = UIFactory.CreateImage("SwarmMeterBackground", meterGroup, new Vector2(1f, 0.5f),
            new Vector2(-meterWidth / 2f, 0f), new Vector2(meterWidth, 24f), UIFactory.Hex("#4F168A"), sprite, true);
        meterFillImage = UIFactory.CreateImage("SwarmMeterFill", meterBackground.transform, new Vector2(0f, 0.5f),
            Vector2.zero, new Vector2(0f, 24f), fillColor, sprite, true);
        meterFill = meterFillImage.rectTransform;
        meterFill.pivot = new Vector2(0f, 0.5f);
        meterFill.anchoredPosition = Vector2.zero;

        Button pauseButton = UIFactory.CreateButton("PauseButton", transform, topRight, new Vector2(-80f, -70f),
            new Vector2(90f, 90f), "II", UIFactory.Hex("#8800B6"), UIFactory.Hex("#4A0063"), Color.white, sprite);
        pauseButton.onClick.AddListener(pauseMenu.Toggle);
    }

    private void Update()
    {
        if (gameManager == null) return;

        // Sure
        int seconds = Mathf.CeilToInt(gameManager.TimeLeft);
        timerText.text = $"{seconds / 60:00}:{seconds % 60:00}";

        // Skor degisince yazi "pop" yapsin
        if (gameManager.Score != shownScore)
        {
            bool firstTime = shownScore < 0;
            shownScore = gameManager.Score;
            scoreText.text = "SCORE " + shownScore;
            if (!firstTime)
            {
                scoreText.rectTransform.DOComplete();
                scoreText.rectTransform.DOPunchScale(Vector3.one * 0.25f, 0.25f, 6, 0.5f).SetUpdate(true).SetLink(gameObject);
            }
        }

        // Dalga
        if (gameManager.CurrentWave != shownWave)
        {
            shownWave = gameManager.CurrentWave;
            waveText.text = "WAVE " + Mathf.Max(1, shownWave);
        }

        // Beceri bari ve secilen beceriler
        skillBarFill.sizeDelta = new Vector2(300f * gameManager.SkillProgress, skillBarFill.sizeDelta.y);
        if (gameManager.Skills.Version != shownSkillVersion)
        {
            shownSkillVersion = gameManager.Skills.Version;
            skillsText.text = gameManager.Skills.Summary();
        }

        // Swarm Meter
        float fill = gameManager.SwarmFill;
        meterFill.sizeDelta = new Vector2(meterWidth * fill, meterFill.sizeDelta.y);

        bool danger = fill >= dangerLevel && gameManager.IsPlaying;
        if (danger && !inDanger)
        {
            inDanger = true;
            shakeTimer = 0f;
            flashTween = meterFillImage.DOColor(Color.white, 0.25f).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
        }
        else if (!danger && inDanger)
        {
            inDanger = false;
            flashTween?.Kill();
            meterFillImage.color = fillColor;
        }

        if (inDanger)
        {
            shakeTimer -= Time.deltaTime;
            if (shakeTimer <= 0f)
            {
                shakeTimer = 1f;
                meterGroup.DOComplete();
                meterGroup.DOShakeAnchorPos(0.4f, 8f, 20).SetLink(gameObject);
            }
        }
    }

    // Yeni dalga basladiginda ekranin ortasinda "WAVE 3" yazisi buyuyerek gelir ve kaybolur
    public void ShowWaveBanner(int wave)
    {
        waveBannerText.text = "WAVE " + wave;
        RectTransform banner = (RectTransform)waveBannerGroup.transform;

        waveBannerSequence?.Kill();
        banner.localScale = Vector3.one * 0.5f;
        waveBannerGroup.alpha = 0f;
        waveBannerSequence = DOTween.Sequence()
            .Append(banner.DOScale(1f, 0.35f).SetEase(Ease.OutBack))
            .Join(waveBannerGroup.DOFade(1f, 0.2f))
            .AppendInterval(0.7f)
            .Append(waveBannerGroup.DOFade(0f, 0.4f))
            .SetLink(gameObject);
    }
}
