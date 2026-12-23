using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Oyunun beyni: sureyi, skoru ve hayalet listesini tutar,
// oyun basladiginda ekrandaki her seyi (HUD, taret, menuler) olusturur.
public class GameManager : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] private Sprite ghostSprite;
    [SerializeField] private Sprite backgroundSprite;
    [SerializeField] private Sprite roundedSprite;

    [Header("Audio")]
    [SerializeField] private AudioClip gameMusic;
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip ghostHitSound;
    [SerializeField] private AudioClip ghostPopSound;
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private AudioClip levelUpSound;
    [SerializeField] private AudioClip waveSound;
    [SerializeField] private AudioClip winSound;
    [SerializeField] private AudioClip loseSound;

    [Header("Rules")]
    [SerializeField] private float roundDuration = 1200f; // saniye (20 dakika)
    [SerializeField] private int maxGhosts = 35;          // bu sayiya ulasinca Swarm Meter %100 olur
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private readonly List<Ghost> ghosts = new List<Ghost>();
    private SkillSystem skills;
    private RectTransform playArea;
    private PauseMenu pauseMenu;
    private SkillPanel skillPanel;
    private GameHUD hud;
    private GhostSpawner spawner;
    private GameAudio gameAudio;
    private GameOverPanel gameOverPanel;
    private float timeLeft;
    private int score;
    private int previousSkillScore = 0;
    private int nextSkillScore = 200;   // ilk beceri bu skorda gelir
    private int skillStep = 250;        // her beceriden sonra aradaki fark buyur

    public bool IsPlaying { get; private set; }
    public bool IsChoosingSkill => skillPanel != null && skillPanel.IsOpen;
    public bool IsPaused => (pauseMenu != null && pauseMenu.IsOpen) || IsChoosingSkill;
    public SkillSystem Skills => skills;
    public GameAudio Audio => gameAudio;
    public int CurrentWave => spawner != null ? spawner.CurrentWave : 0;
    public float SkillProgress => Mathf.Clamp01((float)(score - previousSkillScore) / (nextSkillScore - previousSkillScore));
    public float TimeLeft => timeLeft;
    public int Score => score;
    public float Progress => Mathf.Clamp01(1f - timeLeft / roundDuration);
    public float SwarmFill => Mathf.Clamp01((float)ghosts.Count / maxGhosts);
    public IReadOnlyList<Ghost> Ghosts => ghosts;
    public RectTransform PlayArea => playArea;
    public Sprite GhostSprite => ghostSprite;
    public Sprite RoundedSprite => roundedSprite;

    private void Start()
    {
        Time.timeScale = 1f;
        timeLeft = roundDuration;
        skills = new SkillSystem();
        BuildScene();
        IsPlaying = true;
    }

    private void Update()
    {
        if (!IsPlaying || IsPaused) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndGame(true);
            return;
        }

        if (SwarmFill >= 1f)
        {
            EndGame(false);
            return;
        }

        if (score >= nextSkillScore)
        {
            OpenSkillChoice();
        }
    }

    private void OpenSkillChoice()
    {
        Time.timeScale = 0f;
        gameAudio.PlayLevelUp();
        skillPanel.Show(skills.GetRandomChoices(3));
    }

    // SkillPanel'deki bir karta tiklaninca cagrilir
    public void ApplySkill(SkillData skill)
    {
        skills.Choose(skill);
        if (skill.Type == SkillType.Purge) PurgeGhosts(4);

        previousSkillScore = nextSkillScore;
        skillStep += 150;
        nextSkillScore += skillStep;
        Time.timeScale = 1f;
    }

    // GhostSpawner yeni dalga baslatinca cagirir
    public void AnnounceWave(int wave)
    {
        if (hud != null) hud.ShowWaveBanner(wave);
        if (gameAudio != null) gameAudio.PlayWave();
    }

    private void PurgeGhosts(int count)
    {
        for (int i = 0; i < count && ghosts.Count > 0; i++)
        {
            ghosts[Random.Range(0, ghosts.Count)].Kill(false);
        }
    }

    public void RegisterGhost(Ghost ghost)
    {
        if (!ghosts.Contains(ghost)) ghosts.Add(ghost);
    }

    public void UnregisterGhost(Ghost ghost)
    {
        ghosts.Remove(ghost);
    }

    public void AddScore(int amount)
    {
        if (IsPlaying) score += amount;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void EndGame(bool won)
    {
        IsPlaying = false;
        Time.timeScale = 0f;
        gameAudio.PlayGameOver(won);
        gameOverPanel.Show(won, roundDuration - timeLeft, score);
    }

    private void BuildScene()
    {
        // Butonlara tiklanabilmesi icin sahnede bir EventSystem olmali
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        // Sesler (butonlar olusturulmadan once tiklama sesi ayarlanmali)
        gameAudio = new GameObject("GameAudio").AddComponent<GameAudio>();
        gameAudio.Init(gameMusic, shootSound, ghostHitSound, ghostPopSound, levelUpSound, waveSound, winSound, loseSound);
        UIFactory.ClickSound = clickSound;

        // Canvas
        GameObject canvasObject = new GameObject("GameCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.layer = 5;
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        Transform root = canvasObject.transform;

        // Arka plan: ana menudeki gorsel + okunabilirlik icin koyu bir katman
        Image background = UIFactory.CreateImage("Background", root, UIFactory.Center, Vector2.zero, Vector2.zero,
            backgroundSprite != null ? Color.white : UIFactory.Hex("#291A44"), backgroundSprite);
        UIFactory.Stretch(background.rectTransform);
        Image dim = UIFactory.CreateImage("BackgroundDim", root, UIFactory.Center, Vector2.zero, Vector2.zero, UIFactory.Hex("#291A44", 0.55f));
        UIFactory.Stretch(dim.rectTransform);

        // Oyun alani: taret, mermiler ve hayaletler bunun icinde
        playArea = UIFactory.CreateRect("PlayArea", root, UIFactory.Center, Vector2.zero, Vector2.zero);
        UIFactory.Stretch(playArea);

        RectTransform turretRect = UIFactory.CreateRect("Turret", playArea, UIFactory.Center, Vector2.zero, new Vector2(170f, 120f));
        turretRect.gameObject.AddComponent<Turret>().Init(this);

        // HUD, Pause ve Game Over katmanlari (sirasi onemli: en sondaki en ustte gorunur)
        RectTransform hudRect = UIFactory.CreateRect("HUD", root, UIFactory.Center, Vector2.zero, Vector2.zero);
        UIFactory.Stretch(hudRect);
        RectTransform pauseRect = UIFactory.CreateRect("PauseMenu", root, UIFactory.Center, Vector2.zero, Vector2.zero);
        UIFactory.Stretch(pauseRect);
        RectTransform skillRect = UIFactory.CreateRect("SkillPanel", root, UIFactory.Center, Vector2.zero, Vector2.zero);
        UIFactory.Stretch(skillRect);
        RectTransform gameOverRect = UIFactory.CreateRect("GameOverPanel", root, UIFactory.Center, Vector2.zero, Vector2.zero);
        UIFactory.Stretch(gameOverRect);

        pauseMenu = pauseRect.gameObject.AddComponent<PauseMenu>();
        pauseMenu.Init(this);
        skillPanel = skillRect.gameObject.AddComponent<SkillPanel>();
        skillPanel.Init(this);
        gameOverPanel = gameOverRect.gameObject.AddComponent<GameOverPanel>();
        gameOverPanel.Init(this);
        hud = hudRect.gameObject.AddComponent<GameHUD>();
        hud.Init(this, pauseMenu);

        spawner = gameObject.AddComponent<GhostSpawner>();
        spawner.Init(this);

        Canvas.ForceUpdateCanvases();
    }
}
