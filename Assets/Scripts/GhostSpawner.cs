using UnityEngine;
using UnityEngine.UI;

// Hayaletleri dalgalar (wave) halinde gonderir.
// Her dalga bir oncekinden daha kalabalik, daha hizli ve daha cok buyuk hayaletli olur.
// Dalgalar arasinda kisa bir mola var; ekran erken temizlenirse sonraki dalga hemen gelir.
public class GhostSpawner : MonoBehaviour
{
    [SerializeField] private int firstWaveSize = 8;      // ilk dalgadaki hayalet sayisi
    [SerializeField] private int waveSizeGrowth = 5;     // her dalgada eklenen hayalet sayisi
    [SerializeField] private float breakDuration = 2.5f;   // dalgalar arasi mola (saniye)
    [SerializeField] private float firstWaveDelay = 0.8f;

    private static readonly string[] Tints = { "#FFFFFF", "#BBFF50", "#C9A3FF", "#7CF3FF", "#FF9AD5" };

    private GameManager gameManager;
    private int wave;
    private int ghostsLeftToSpawn;
    private float spawnTimer;
    private float breakTimer;
    private bool inBreak = true;

    public int CurrentWave => wave;

    // Dalga ilerledikce hayaletler daha sik gelir
    private float SpawnInterval => Mathf.Max(0.12f, 0.45f - 0.03f * wave);

    public void Init(GameManager manager)
    {
        gameManager = manager;
        breakTimer = firstWaveDelay;
    }

    private void Update()
    {
        if (gameManager == null || !gameManager.IsPlaying) return;

        if (inBreak)
        {
            breakTimer -= Time.deltaTime;
            bool fieldCleared = wave > 0 && gameManager.Ghosts.Count == 0 && breakTimer < breakDuration - 1f;
            if (breakTimer <= 0f || fieldCleared)
            {
                StartWave();
            }
            return;
        }

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f && ghostsLeftToSpawn > 0)
        {
            Spawn();
            ghostsLeftToSpawn--;
            spawnTimer = SpawnInterval;
        }

        if (ghostsLeftToSpawn <= 0)
        {
            inBreak = true;
            breakTimer = breakDuration;
        }
    }

    private void StartWave()
    {
        wave++;
        ghostsLeftToSpawn = firstWaveSize + waveSizeGrowth * (wave - 1);
        spawnTimer = 0f;
        inBreak = false;
        gameManager.AnnounceWave(wave);
    }

    private void Spawn()
    {
        bool big = Random.value < Mathf.Min(0.4f, 0.06f * (wave - 1));
        float size = big ? 120f : 76f;

        Rect area = gameManager.PlayArea.rect;
        float x = Random.Range(area.xMin + 100f, area.xMax - 100f);
        float y = area.yMax - 170f;

        Sprite sprite = gameManager.GhostSprite != null ? gameManager.GhostSprite : gameManager.RoundedSprite;
        Image image = UIFactory.CreateImage(big ? "BigGhost" : "Ghost", gameManager.PlayArea, UIFactory.Center,
            new Vector2(x, y), new Vector2(size, size), Color.white, sprite);
        image.preserveAspect = true;

        Color tint = UIFactory.Hex(Tints[Random.Range(0, Tints.Length)]);
        float speed = Mathf.Min(260f, 95f + 14f * wave) * (big ? 0.7f : 1f);

        // Ileriki dalgalarda hayaletler daha dayanikli: normal hayalet 5. dalgada 2, 10. dalgada 3 vurusta olur
        int health = big ? 3 + wave / 3 : 1 + wave / 5;
        int points = big ? 30 : 10;
        image.gameObject.AddComponent<Ghost>().Init(gameManager, size, health, points, speed, tint);
    }
}
