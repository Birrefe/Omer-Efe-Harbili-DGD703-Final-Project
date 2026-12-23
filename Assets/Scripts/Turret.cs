using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Ekranin altindaki taret: mouse'a dogru doner, sol tik basili tutulunca ates eder.
public class Turret : MonoBehaviour
{
    [SerializeField] private float fireRate = 5f;        // saniyede kac mermi
    [SerializeField] private float maxAngle = 80f;       // namlu en fazla kac derece yana donebilir
    [SerializeField] private float barrelLength = 90f;
    [SerializeField] private float bottomOffset = 80f;   // ekranin altindan uzaklik
    [SerializeField] private float spreadAngle = 9f;     // MULTI SHOT'ta mermiler arasi aci

    private GameManager gameManager;
    private RectTransform rect;
    private RectTransform barrel;
    private float nextFireTime;
    private float angle;

    public void Init(GameManager manager)
    {
        gameManager = manager;
        rect = GetComponent<RectTransform>();
        Sprite sprite = gameManager.RoundedSprite;
        Color lime = UIFactory.Hex("#B5D02B");

        // Once namlu, sonra govde: govde namlunun ustunde gorunur
        Image barrelImage = UIFactory.CreateImage("TurretBarrel", transform, UIFactory.Center, Vector2.zero,
            new Vector2(30f, barrelLength), lime, sprite, true);
        barrel = barrelImage.rectTransform;
        barrel.pivot = new Vector2(0.5f, 0f);
        barrel.anchoredPosition = new Vector2(0f, 10f);

        UIFactory.CreateImage("TurretBase", transform, UIFactory.Center, new Vector2(0f, -20f),
            new Vector2(170f, 70f), UIFactory.Hex("#8800B6"), sprite, true);
        UIFactory.CreateImage("TurretCore", transform, UIFactory.Center, new Vector2(0f, 10f),
            new Vector2(64f, 64f), lime, sprite, true);
    }

    private void Update()
    {
        if (gameManager == null) return;

        // Ekran boyutu degisirse taret yine en altta kalsin
        Rect area = gameManager.PlayArea.rect;
        rect.anchoredPosition = new Vector2(0f, area.yMin + bottomOffset);

        if (!gameManager.IsPlaying || gameManager.IsPaused || Mouse.current == null) return;

        // Mouse'un oyun alanindaki konumu
        Vector2 mouse;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(gameManager.PlayArea,
            Mouse.current.position.ReadValue(), null, out mouse);

        Vector2 barrelBase = rect.anchoredPosition + barrel.anchoredPosition;
        Vector2 toMouse = mouse - barrelBase;
        if (toMouse.sqrMagnitude > 1f)
        {
            angle = Mathf.Atan2(toMouse.y, toMouse.x) * Mathf.Rad2Deg - 90f;
            angle = Mathf.Clamp(Mathf.DeltaAngle(0f, angle), -maxAngle, maxAngle);
            barrel.localEulerAngles = new Vector3(0f, 0f, angle);
        }

        // Pause butonuna tiklarken ates etmesin
        bool pointerOverButton = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        if (Mouse.current.leftButton.isPressed && !pointerOverButton && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + 1f / (fireRate * gameManager.Skills.FireRateMultiplier);
            Shoot(barrelBase);
            gameManager.Audio.PlayShoot();
        }
    }

    private void Shoot(Vector2 barrelBase)
    {
        SkillSystem skills = gameManager.Skills;
        Vector2 aim = Quaternion.Euler(0f, 0f, angle) * Vector2.up;
        Vector2 tip = barrelBase + aim * barrelLength;
        int shots = skills.ShotCount;
        float scale = skills.BulletScale;

        // MULTI SHOT varsa mermiler yelpaze gibi acilir
        for (int i = 0; i < shots; i++)
        {
            float shotAngle = angle + (i - (shots - 1) * 0.5f) * spreadAngle;
            Vector2 direction = Quaternion.Euler(0f, 0f, shotAngle) * Vector2.up;

            Image bulletImage = UIFactory.CreateImage("Bullet", gameManager.PlayArea, UIFactory.Center, tip,
                new Vector2(12f, 30f) * scale, UIFactory.Hex("#BBFF50"), gameManager.RoundedSprite, true);
            bulletImage.rectTransform.localEulerAngles = new Vector3(0f, 0f, shotAngle);
            bulletImage.gameObject.AddComponent<Bullet>().Init(gameManager, direction, skills.Pierce, 8f * scale);
        }

        // Kucuk bir geri tepme efekti
        barrel.DOComplete();
        barrel.DOPunchScale(new Vector3(0.2f, -0.12f, 0f), 0.12f, 1, 0.5f).SetLink(gameObject);
    }
}
