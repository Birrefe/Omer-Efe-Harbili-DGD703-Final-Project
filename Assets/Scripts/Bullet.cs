using System.Collections.Generic;
using UnityEngine;

// Taretin attigi mermi: duz gider, bir hayalete degerse onu vurur ve yok olur.
public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 1600f;

    private GameManager gameManager;
    private RectTransform rect;
    private Vector2 direction;
    private int pierceLeft;   // kac hayaletin icinden daha gecebilir
    private float hitRadius;
    private readonly HashSet<Ghost> hitGhosts = new HashSet<Ghost>();

    public void Init(GameManager manager, Vector2 moveDirection, int pierce, float radius)
    {
        gameManager = manager;
        rect = GetComponent<RectTransform>();
        direction = moveDirection.normalized;
        pierceLeft = pierce;
        hitRadius = radius;
    }

    private void Update()
    {
        if (gameManager == null) return;

        rect.anchoredPosition += direction * speed * Time.deltaTime;
        Vector2 position = rect.anchoredPosition;

        // Bir hayalete degdi mi?
        var ghosts = gameManager.Ghosts;
        for (int i = ghosts.Count - 1; i >= 0; i--)
        {
            Ghost ghost = ghosts[i];
            float reach = ghost.Radius + hitRadius;
            if (ghost.IsAlive && !hitGhosts.Contains(ghost) && (ghost.Position - position).sqrMagnitude <= reach * reach)
            {
                hitGhosts.Add(ghost);
                ghost.Hit();
                if (pierceLeft <= 0)
                {
                    Destroy(gameObject);
                    return;
                }
                pierceLeft--;
            }
        }

        // Ekrandan ciktiysa sil
        if (!gameManager.PlayArea.rect.Contains(position))
        {
            Destroy(gameObject);
        }
    }
}
