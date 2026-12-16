using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private string gameSceneName = "Game";
    [SerializeField] private float clickDelay = 0.25f;

    [Header("Settings panel animation")]
    [SerializeField] private float openDuration = 0.35f;
    [SerializeField] private float closeDuration = 0.18f; // closing is faster than opening
    [SerializeField] private float closedScale = 0.8f;

    private CanvasGroup settingsGroup;
    private Sequence panelSequence;

    private void Start()
    {
        settingsGroup = settingsPanel.GetComponent<CanvasGroup>();
        settingsPanel.SetActive(false);
    }

    public void PlayGame()
    {
        DOVirtual.DelayedCall(clickDelay, () => SceneManager.LoadScene(gameSceneName)).SetUpdate(true);
    }

    // Pop + fade in
    public void OpenSettings()
    {
        panelSequence?.Kill();
        settingsPanel.SetActive(true);
        settingsPanel.transform.localScale = Vector3.one * closedScale;
        settingsGroup.alpha = 0f;
        settingsGroup.interactable = true;

        panelSequence = DOTween.Sequence()
            .Append(settingsPanel.transform.DOScale(1f, openDuration).SetEase(Ease.OutBack))
            .Join(settingsGroup.DOFade(1f, openDuration * 0.7f))
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    // Shrink + fade out, then hide the panel
    public void CloseSettings()
    {
        panelSequence?.Kill();
        settingsGroup.interactable = false; // no clicks while it is closing

        panelSequence = DOTween.Sequence()
            .Append(settingsPanel.transform.DOScale(closedScale, closeDuration).SetEase(Ease.InQuad))
            .Join(settingsGroup.DOFade(0f, closeDuration))
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnComplete(() => settingsPanel.SetActive(false));
    }

    public void QuitGame()
    {

#if UNITY_EDITOR

        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
