using DG.Tweening;
using UnityEngine;

public class TitleBreathe : MonoBehaviour
{
    [SerializeField] private float scaleAmount = 1.05f;
    [SerializeField] private float breathDuration = 1.5f;

    private void Start()
    {

        Vector3 targetScale = transform.localScale * scaleAmount;

        transform.DOScale(targetScale, breathDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true)
            .SetLink(gameObject);
    }
}