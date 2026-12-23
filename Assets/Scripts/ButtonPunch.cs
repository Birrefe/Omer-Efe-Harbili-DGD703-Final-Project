using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(UnityEngine.UI.Button))]

public class ButtonPunch : MonoBehaviour
{

    [SerializeField] private float punchAmount = 0.15f;
    [SerializeField] private float duration = 0.3f;
    [SerializeField] private int vibrato = 8;
    [SerializeField] private float elasticity = 0.6f;
    [SerializeField] private AudioClip clickSound;    // tiklama sesi (bos birakilabilir)
    [SerializeField] private float clickVolume = 0.7f;

    private Tween punchTween; // sadece bu scriptin efektini durdurmak icin

    private void Awake()
    {
        UnityEngine.UI.Button button = GetComponent<UnityEngine.UI.Button>();
        button.onClick.AddListener(Punch);
    }

    // Koddan olusturulan butonlar icin tiklama sesini ayarlar
    public void SetClickSound(AudioClip clip)
    {
        clickSound = clip;
    }

    private void Punch()
    {
        if (clickSound != null)
        {
            Vector3 listenerPosition = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
            AudioSource.PlayClipAtPoint(clickSound, listenerPosition, clickVolume);
        }

        punchTween?.Kill(true);

        punchTween = transform.DOPunchScale(Vector3.one * punchAmount, duration, vibrato, elasticity)
            .SetUpdate(true)
            .SetLink(gameObject);
    }
}