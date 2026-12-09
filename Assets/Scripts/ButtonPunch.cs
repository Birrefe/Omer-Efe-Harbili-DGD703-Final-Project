using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(UnityEngine.UI.Button))]

public class ButtonPunch : MonoBehaviour
{

    [SerializeField] private float punchAmount = 0.15f;
    [SerializeField] private float duration = 0.3f;
    [SerializeField] private int vibrato = 8;
    [SerializeField] private float elasticity = 0.6f;

    private Tween punchTween; // sadece bu scriptin efektini durdurmak icin

    private void Awake()
    {
        UnityEngine.UI.Button button = GetComponent<UnityEngine.UI.Button>();
        button.onClick.AddListener(Punch);
    }

    private void Punch()
    {
        punchTween?.Kill(true);

        punchTween = transform.DOPunchScale(Vector3.one * punchAmount, duration, vibrato, elasticity)
            .SetUpdate(true)
            .SetLink(gameObject);
    }
}