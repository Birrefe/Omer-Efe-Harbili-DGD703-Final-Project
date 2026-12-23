using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// Ekranda suzulen hayalet: kenarlardan seker, vurulunca can kaybeder, olunce skor verir.
public class Ghost : MonoBehaviour
{
    [SerializeField] private float bobAmount = 30f; // asagi yukari salinma miktari

    private GameManager gameManager;
    private RectTransform rect;
    private Image image;
    private Vector2 velocity;
    private int health;
    private int points;
    private float radius;
    private float bobSeed;
    private bool alive = true;

    public bool IsAlive => alive;
    public Vector2 Position => rect.anchoredPosition;
    public float Radius => radius;

    public void Init(GameManager manager, float size, int hitPoints, int pointValue, float speed, Color tint)
    {
        gameManager = manager;
        rect = GetComponent<RectTransform>();
        image = GetComponent<Image>();
        health = hitPoints;
        points = pointValue;
        radius = size * 0.45f;
        image.color = tint;
        bobSeed = Random.value * 10f;

        Vector2 direction = Random.insideUnitCircle.normalized;
        if (direction == Vector2.zero) direction = Vector2.down;
        velocity = direction * speed;

        // Belirirken kucukten buyusun
        rect.localScale = Vector3.zero;
        rect.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetLink(gameObject);

        gameManager.RegisterGhost(this);
    }

    private void Update()
    {
        if (!alive || gameManager == null) return;

        Vector2 position = rect.anchoredPosition;
        float bob = Mathf.Sin(Time.time * 2f + bobSeed) * bobAmount;
        position += (velocity * gameManager.Skills.GhostSpeedMultiplier + new Vector2(0f, bob)) * Time.deltaTime;

        // Oyun alaninin icinde kalsin (ustte HUD, altta taret icin bosluk birak)
        Rect area = gameManager.PlayArea.rect;
        float minX = area.xMin + radius;
        float maxX = area.xMax - radius;
        float minY = area.yMin + 220f;
        float maxY = area.yMax - 170f;

        if (position.x < minX) { position.x = minX; velocity.x = Mathf.Abs(velocity.x); }
        if (position.x > maxX) { position.x = maxX; velocity.x = -Mathf.Abs(velocity.x); }
        if (position.y < minY) { position.y = minY; velocity.y = Mathf.Abs(velocity.y); }
        if (position.y > maxY) { position.y = maxY; velocity.y = -Mathf.Abs(velocity.y); }

        rect.anchoredPosition = position;
    }

    public void Hit()
    {
        if (!alive) return;

        health--;
        if (health > 0)
        {
            // Buyuk hayalet henuz olmedi: sadece sarsilsin
            gameManager.Audio.PlayGhostHit();
            rect.DOComplete();
            rect.DOPunchScale(Vector3.one * 0.25f, 0.2f, 6, 0.5f).SetLink(gameObject);
            return;
        }

        Kill(true);
    }

    // Hayaleti yok eder. giveScore false ise skor vermez (ornegin PURGE becerisinde)
    public void Kill(bool giveScore)
    {
        if (!alive) return;

        alive = false;
        gameManager.UnregisterGhost(this);
        if (giveScore) gameManager.AddScore(points);
        gameManager.Audio.PlayGhostPop();

        // Buyuyerek ve kaybolarak yok olsun
        rect.DOKill();
        rect.DOScale(1.5f, 0.25f).SetLink(gameObject);
        image.DOFade(0f, 0.25f).SetLink(gameObject).OnComplete(() => Destroy(gameObject));
    }
}
